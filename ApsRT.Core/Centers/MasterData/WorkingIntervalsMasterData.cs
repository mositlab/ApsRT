using ApsRT.Core.Centers.Hoppers;
using ApsRT.Core.Planning;
using ApsRT.Core.Session;
using System;
using System.Collections.Concurrent;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static ApsRT.Core.Centers.MasterData.WorkingIntervalsMasterData;
using Uco = UniversalPack.Common.CodedObject<System.Guid, string>;

namespace ApsRT.Core.Centers.MasterData
{
    public class WorkingIntervalsMasterData
    {
        public Session.Session SessionLink { get; }

        public WorkingIntervalsMasterData(Session.Session session)
        {
            SessionLink = session;
        }

        #region Смены
        public void ClearSmenas()
        {
            SavedSmenasList.Clear();
            PreparedSmenas = null;
        }

        Dictionary<(Uco RC, DateTime Date, Uco Smena, TimeSpan Start), Smena> SavedSmenasList = new();

        public class Smena
        {
            public Uco Id;
            public DateTime Date;
            public TimeSpan From, To;
            public List<Worker> Workers;
        }

        public struct Worker
        {
            public string Name, Post;

            public Worker(string name, string post)
            {
                Name = name;
                Post = post;
            }
        }

        public void AddSmena(SmenaDataLoaderModel model)
        {
            AddSmena(model.CenterName, model.Date, model.Smena, model.Start, model.End, model.Name, model.Post);
        }

        public void AddSmena(Uco center, DateTime date, Uco smena, TimeSpan? from, TimeSpan? to, string who, string post)
        {
            //if (!from.HasValue)
            //{
            //    ;
            //}
            //if (!to.HasValue)
            //{
            //    ;
            //}
            //if (from == TimeSpan.Zero && from == to)
            if (!from.HasValue || !to.HasValue)
            {
                //to = TimeSpan.FromHours(24);
                return;
            }
            var key = (center, date, smena, from.Value);
            if (SavedSmenasList.TryGetValue(key, out var smenaClass))
            {
                smenaClass.Workers.Add(new Worker(who, post));
            }
            else
            {
                SavedSmenasList.Add(key, new Smena()
                {
                    Id = smena,
                    Date = date,
                    From = from.Value,
                    To = to.Value,
                    Workers = new List<Worker>()
                    {
                        new Worker(who, post)
                    }
                });
            }
        }

        FrozenDictionary<Uco, List<Smena>> PreparedSmenas;

        public void PostProcessSmenas()
        {
            var groupsByRC = SavedSmenasList.GroupBy(x => x.Key.RC);

            //Dictionary<Uco, List<Smena>> final = new();

            //foreach (var group in groupsByRC)
            //{
            //    final.Add(group.Key, group
            //    .OrderBy(x => x.Value.Date)
            //    .ThenBy(x => x.Value.From)
            //    .Select(x => x.Value).ToList());
            //}

            //PreparedSmenas = final.ToFrozenDictionary();

            PreparedSmenas = groupsByRC.ToFrozenDictionary(group => group.Key, group => group
                .OrderBy(x => x.Value.Date)
                .ThenBy(x => x.Value.From)
                .Select(x => x.Value).ToList());
        }

        #endregion


        Dictionary<Uco, List<(DateTime from, DateTime to)>> WorkingIntervalsTemp = new();
        Dictionary<Uco, List<(DateTime from, DateTime to)>> NonWorkingIntervalsTemp = new();

        internal void LoadWorkingTime(Uco Center, DateTime from, DateTime to)
        {
            if (WorkingIntervalsTemp.ContainsKey(Center))
            {
                WorkingIntervalsTemp[Center].Add((from, to));
            }
            else
            {
                WorkingIntervalsTemp.Add(Center, new() { (from, to) });
            }
        }

        internal void LoadNonWorkingTime(Uco Center, DateTime from, DateTime to)
        {
            if (NonWorkingIntervalsTemp.ContainsKey(Center))
            {
                NonWorkingIntervalsTemp[Center].Add((from, to));
            }
            else
            {
                NonWorkingIntervalsTemp.Add(Center, new() { (from, to) });
            }
        }

        // Просто инвертируем рабочие интервалы
        void PostProcess_1()
        {

            Dictionary<Uco, List<(DateTime When, TimeSpan Time, Smena Smena)>> WorkingIntervalsTemp2 = new();
            foreach (var unSortedCenter in WorkingIntervalsTemp)
            {
                var center = unSortedCenter.Value.OrderBy(x => x.from).ToArray();
                for (var i = 0; i < center.Length - 1; i++)
                {
                    var start = center[i].to;
                    var end = center[i + 1].from;
                    var span = end - start;
                    if (WorkingIntervalsTemp2.TryGetValue(unSortedCenter.Key, out var list))
                    {
                        list.Add((start, span, null));
                    }
                    else
                    {
                        WorkingIntervalsTemp2.Add(unSortedCenter.Key, new() { (start, span, null) });
                    }
                }
            }
            CentersFixingTime = WorkingIntervalsTemp2.ToFrozenDictionary();
            //WorkingIntervalsTemp = null;
        }

        public void MergeCentersFixingTime(Dictionary<Uco, List<(DateTime from, DateTime to)>> additional)
        {
            var result = new Dictionary<Uco,
                List<(DateTime When, TimeSpan Time, Smena Smena)>>();

            var allCenters = CentersFixingTime.Keys
                .Union(additional.Keys)
                .Distinct();

            foreach (var center in allCenters)
            {
                var intervals = new List<(DateTime From, DateTime To)>();

                // Первый источник: уже подготовленные простои
                if (CentersFixingTime.TryGetValue(center, out var first))
                {
                    intervals.AddRange(first
                        .Where(x => x.Time > TimeSpan.Zero)
                        .Select(x => (x.When, x.When + x.Time)));
                }

                // Второй источник: готовые нерабочие интервалы
                if (additional.TryGetValue(center, out var second))
                {
                    intervals.AddRange(second
                        .Where(x => x.to > x.from)
                        .Select(x => (x.from, x.to)));
                }

                // Сортируем по началу интервала
                var sorted = intervals
                    .OrderBy(x => x.From)
                    .ToArray();

                var merged = new List<(
                    DateTime When,
                    TimeSpan Time,
                    Smena Smena
                )>();

                foreach (var interval in sorted)
                {
                    if (merged.Count == 0)
                    {
                        merged.Add((
                            interval.From,
                            interval.To - interval.From,
                            null
                        ));

                        continue;
                    }

                    var last = merged[^1];
                    var lastTo = last.When + last.Time;

                    // Пересекаются или соприкасаются
                    if (interval.From <= lastTo)
                    {
                        var newTo = interval.To > lastTo
                            ? interval.To
                            : lastTo;

                        merged[^1] = (
                            last.When,
                            newTo - last.When,
                            null
                        );
                    }
                    else
                    {
                        merged.Add((
                            interval.From,
                            interval.To - interval.From,
                            null
                        ));
                    }
                }

                result.Add(center, merged);
            }

            CentersFixingTime = result.ToFrozenDictionary();
        }
        public void PrepareCentersFixingTime(DateTime until)
        {
            PostProcess_1();

            MergeCentersFixingTime(NonWorkingIntervalsTemp);

            if (PreparedSmenas == null) return;

            var result = new Dictionary<Uco,
                List<(DateTime When, TimeSpan Time, Smena Smena)>>();

            var allCenters = CentersFixingTime.Keys
                .Union(PreparedSmenas.Keys)
                .Distinct();

            foreach (var center in allCenters)
            {
                var fixing = CentersFixingTime.TryGetValue(center, out var fixingList)
                    ? fixingList
                    : new List<(DateTime When, TimeSpan Time, Smena Smena)>();

                var smenas = PreparedSmenas.TryGetValue(center, out var smenaList)
                    ? smenaList
                    : new List<Smena>();

                // 1. Нормализуем существующие интервалы недоступности

                var fixingRanges = fixing
                    .Where(x => x.Time > TimeSpan.Zero)
                    .Select(x => (
                        From: x.When,
                        To: x.When + x.Time
                    ))
                    .ToList();

                // 2. Нормализуем смены с учётом даты и ночных смен

                var orderedSmenas = smenas
                    .Select(s =>
                    {
                        var from = s.Date.Date + s.From;
                        var to = s.Date.Date + s.To;

                        if (to <= from)
                            to = to.AddDays(1);

                        return (
                            From: from,
                            To: to,
                            Smena: s
                        );
                    })
                    .OrderBy(x => x.From)
                    .ToArray();

                // Если смен нет, оставляем обычную обработку
                if (orderedSmenas.Length > 0)
                {
                    var last = orderedSmenas[^1];

                    // Последняя смена закончилась раньше даты ограничения
                    if (last.To < until)
                    {
                        result.Add(center, new()
                        {
                            (
                                last.To,
                                until - last.To,
                                last.Smena
                            )
                        });

                        continue;
                    }
                }

                // 3. Формируем промежутки между сменами

                var gaps = new List<(
                    DateTime From,
                    DateTime To,
                    Smena Smena
                )>();

                for (int i = 0; i < orderedSmenas.Length - 1; i++)
                {
                    var current = orderedSmenas[i];
                    var next = orderedSmenas[i + 1];

                    if (next.From > current.To)
                    {
                        gaps.Add((
                            current.To,
                            next.From,
                            current.Smena
                        ));
                    }
                }

                // 4. Собираем все временные границы

                var points = fixingRanges
                    .SelectMany(x => new[] { x.From, x.To })
                    .Concat(gaps.SelectMany(x => new[] { x.From, x.To }))
                    .Distinct()
                    .OrderBy(x => x)
                    .ToArray();

                // 5. Формируем итоговые интервалы

                var final = new List<(
                    DateTime When,
                    TimeSpan Time,
                    Smena Smena
                )>();

                for (int i = 0; i < points.Length - 1; i++)
                {
                    var from = points[i];
                    var to = points[i + 1];

                    // Есть ли на этом участке исходный простой оборудования?
                    bool isFixing = fixingRanges.Any(x =>
                        x.From <= from && x.To >= to);

                    //Smena smena = null;

                    //if (!isFixing)
                    //{
                    //}

                    // Ищем промежуток между сменами
                    var smena = gaps
                        .Where(x => x.From <= from && x.To >= to)
                        .Select(x => x.Smena)
                        .FirstOrDefault();

                    // Участок не относится ни к одному нерабочему интервалу
                    if (!isFixing && smena == null)
                        continue;

                    // 6. Объединяем соседние интервалы с одинаковой сменой

                    if (final.Count > 0)
                    {
                        var last = final[^1];

                        if (last.When + last.Time == from && last.Smena == smena)
                        {
                            final[^1] = (last.When, last.Time + (to - from), smena);
                            continue;
                        }
                    }

                    //if (center.Label == "EEL-40" && from.Date.Year == 2026 && from.Date.Month == 12 && from.Date.Day == 15)
                    //{
                    //    ;
                    //}

                    final.Add((from, to - from, smena));
                }

                result.Add(center, final);
            }

            // 7. Сохраняем результат

            CentersFixingTime = result.ToFrozenDictionary();
        }

        //public void ClearNonWorkingIntervals()
        //{
        //    //PreparedRCFixingData.Clear();
        //    //CentersFixingTime.Clear();
        //    CachedModellingsFullDurations.Clear();
        //}

        internal FrozenDictionary<Uco, CachedInterval> PreparedRCFixingData;// = new(); // начало. Позволяет узнать, какой РЦ в какой интервал попал (либо какой будет следующий).

        // 0 - ремонт (черный тогда), 1 - нерабочее время (белый)
        public FrozenDictionary<Uco, List<(DateTime When, TimeSpan Time, Smena Smena)>> CentersFixingTime;// = new(/*new CodedObjectEqualityComparer()*/); // Список ремонтов для каждого из РЦ.

        #region Калькулятор полной длительности любого интервала, с учетом обедов и ремонтов

        /// <summary>
        /// Кэшированные длительности, с учётом нерабочих интервалов. Зависят от РЦ, даты начала и длительности
        /// </summary>
        //ConcurrentDictionary<Uco,
        //    ConcurrentDictionary<DateTime, // начало
        //        ConcurrentDictionary<int, CachedInterval> // и интервал в зависимости от длительности моделирования
        //        >
        //    > CachedModellingsFullDurations = new();

        //object lockerCachedModellingsFullDurations = new();
        /// <summary>
        /// Получить интервал с полным временем (с учетом обедов и ремонтов), плюс следующий интервал, плюс все попавшие в меня интервалы
        /// </summary>
        /// <param name="RC">На каком рц</param>
        /// <param name="start">начало интервала</param>
        /// <param name="duration">сколько длится</param>
        /// <returns>Интервал с информацией о попавших в него обедах и ремонтах (они включаются в длительность)</returns>
        public (CachedInterval interval, DateTime newStart) GetDurationWithNonWorkingIntervals(Uco RC, DateTime start, int duration, int startSearchFrom, bool CanBeMoved)
        {
            if (startSearchFrom == -1 || CentersFixingTime == null || !CentersFixingTime.TryGetValue(RC, out var list) || startSearchFrom >= list.Count) return (new CachedInterval(TimeSpan.FromSeconds(duration), null, -1/*, -1*/), start);

            //var newStart = start;
            List<int> catchedIntervals = new List<int>();

            bool NeedToCalc = true;
            int next = list.Count; // Пока начинаем с этого

            DateTime currentEnd;

            do
            {

                NeedToCalc = false;
                currentEnd = start.AddSeconds(duration); // В любом цикле начинаем отсюда
                for (int i = startSearchFrom; i < list.Count; i++)
                {
                    //if (i >= list.Count) break; // Уже не попаду никуда
                    var interval = list[i];
                    var intervalEnd = interval.When + interval.Time;
                    if (start >= intervalEnd) continue; // Если этот интервал закончился раньше меня, то очевидно он не сможет попасть ко мне

                    if (currentEnd < interval.When)
                    {
                        next = i;
                        break; // Уже не надо.
                    }

                    if (currentEnd > interval.When) // было >=
                    {
                        catchedIntervals.Add(i);
                        var N = i;
                        next = N + 1; // Сохраняем следующий интервал
                        if (CanBeMoved && interval.Smena != null)
                            // Надо ещё проверить, если есть след промежуток, и он тоже смена, у них время должно не совпадать
                            //&& (i == list.Count - 1 // Вариант первый - след смены просто НЕТ
                            //||
                            //(list[i + 1].Smena != null && Math.Abs(interval.))))
                        {
                            // Это целая нерабочая смена, нужно двигать всё
                            start = interval.When + interval.Time;
                            startSearchFrom = N + 1; // Мы начнём со следующего 
                            NeedToCalc = true;
                            break; // Сбрасываем цикл
                        }
                        else
                        {
                            currentEnd = currentEnd.Add(interval.Time);
                        }
                        //if (next == list.Count) NeedToCalc = false;
                    }

                }



            }
            while (NeedToCalc);


            var finalInterval = new CachedInterval(currentEnd - start, catchedIntervals, next);

            return (finalInterval, start);
        }

        #endregion

        /// <summary>
        /// Фиксер, который нужен на случай, если дата начала моделирования попала в нерабочий интервал. Этот кэш позволит её подвинуть.
        /// </summary>
        //static Dictionary<Uco,
        //    Dictionary<DateTime, // конец предыдущей
        //        Dictionary<DateTime, // начало следующеей
        //        Dictionary<int, // длительность переналадки
        //        (CachedInterval Prostoi, CachedInterval Rechanges)
        //        >
        //        >
        //        >
        //    > RechangesNonWorkingIntervalsCorrelationCache;

        internal (CachedInterval Prostoi, CachedInterval Rechanges) RechangesNonWorkingIntervalsCorrelation(Uco RC, DateTime endLast, DateTime startNext, int Duration, int startSearchFrom, int lastInterval)
        {
            var durRech = TimeSpan.FromSeconds(Duration);
            if (/*true || */CentersFixingTime == null || !CentersFixingTime.TryGetValue(RC, out var list) || startSearchFrom >= list.Count || lastInterval >= list.Count || startSearchFrom == -1 || lastInterval == -1)
            {
                var prostoiAll = startNext - endLast - durRech;
                if (prostoiAll.Ticks < 0) prostoiAll = TimeSpan.Zero;
                return (new CachedInterval(prostoiAll, null, lastInterval), new CachedInterval(durRech, null, lastInterval));
            }
            else
            {
                // startNext используем, как конец переналадки.
                // lastInterval - это последний индекс интервала, который можно юзать.

                DateTime RechStartDate = startNext - durRech; // Получаем дату начала идеальной переналадки

                List<int> catchedIntervals = new();

                // А вот тут всё есть. Сначала справа налево

                // Если начать с lastInterval, то он считает даже тот интервал, который дальше. Это не совсем правильно.

                for (int i = lastInterval - 1; i >= startSearchFrom; i--)
                {
                    if (i >= list.Count) continue; // Это на всякий случай, если я начал с даты, где уже нет интервалов, но они в теории могли бы быть между нами
                    var interval = list[i];

                    if (interval.When > startNext)
                    {
                        // Слишком далеко, не надо
                        continue;
                    }

                    var intervalEnd = interval.When + interval.Time;
                    if (RechStartDate > intervalEnd) break; // Уже не попадает
                    RechStartDate -= interval.Time; // Попал. Вычитаю.
                    catchedIntervals.Add(i); // Добавляю.

                    if (RechStartDate <= endLast)
                    {
                        // Если я своей переналадок разожрался и убил простои, то выходим
                        // Предварительно отрезок этот двигаем в конец.
                        var delta = endLast - RechStartDate;
                        startNext += delta;
                        RechStartDate -= delta; // А из начала убираем.
                    }
                }

                TimeSpan prostoiSpan = RechStartDate - endLast; // Просто из переналадки (начала её) отнимаем конец пред. моделирования
                if (prostoiSpan.Ticks < 0) prostoiSpan = TimeSpan.Zero;

                var next = lastInterval;
                // А вот теперь - слева направо. Следующие интервалы посмотрим
                for (int i = lastInterval; i < list.Count; i++)
                {
                    //if (i >= list.Count) break; // Уже бессмысленно смотреть дальше, потому что на этом кончился список
                    var interval = list[i];
                    if (startNext <= interval.When) break; // Уже не попадает
                    startNext = startNext.Add(interval.Time);
                    catchedIntervals.Add(i); // Добавляем в список пойманных
                    next = i + 1; // Задаём следующий получается. Потому что текущий оказался внутри интервала переналадки
                    //next = i;
                }


                CachedInterval prostoiInterval = new CachedInterval(prostoiSpan, null, -1);

                CachedInterval rechInterval = new CachedInterval(startNext - RechStartDate, catchedIntervals, next);

                return (prostoiInterval, rechInterval);
            }
        }

        internal void PrepareCentersForMinDataTime(IEnumerable<Uco> centers_choosen, DateTime MinAcceptableDate)
        {


            PrepareCentersFixingTime(MinAcceptableDate.AddDays(SessionLink.SettingsController.CurrentSettings.MaxDaysToSmenasEnd)); // Обеды и смены запоминаем в первую очередь


            PreparedRCFixingData = centers_choosen.ToFrozenDictionary(x => x, x => CheckIfCatchedNonWorkingIntervalCached(x, MinAcceptableDate, 0));
            //PreparedRCFixingData.Clear();
            //var TM = /*SessionLink.MasterDataLinks.StagesMasterData.*/MinAcceptableDate;//FIXED_START_TIME.HasValue ? FIXED_START_TIME.Value : MIN_DATE_TIME_AFTER_FIX;
            //foreach (var center in centers_choosen)
            //{
            //    PreparedRCFixingData[center] = CheckIfCatchedNonWorkingIntervalCached(center, TM, 0);
            //}
        }


        #region Фиксер даты начала если дата попала в обед

        /// <summary>
        /// Фиксер, который нужен на случай, если дата начала моделирования попала в нерабочий интервал. Этот кэш позволит её подвинуть.
        /// </summary>
        //static Dictionary<Uco,
        //    Dictionary<DateTime, // начало
        //        CachedInterval
        //        >
        //    > ModellingsStartDateFixers = new();

        //static object lockerModellingsStartDateFixers = new();

        CachedInterval CheckIfCatchedNonWorkingInterval(Uco RC, DateTime start, int startSearchFrom)
        {
            if (CentersFixingTime == null || !CentersFixingTime.TryGetValue(RC, out var list))
            {
                return CachedInterval.Empty;
            }
            else
            {
                // Пройдёмся по всем
                var nextShouldBe = startSearchFrom;
                for (int i = startSearchFrom; i < list.Count; i++)
                {
                    var element = list[i];
                    var endDate = element.When + element.Time;
                    if (start >= element.When && start < endDate)
                    {
                        // О! попал!
                        CachedInterval res = new CachedInterval(endDate - start, // дата конца минус кусок, сколько пройти надо
                            null,
                            //(i == list.Count - 1) ? -1 : (i + 1) // Если это был последний диапазон, то дальше только -1, в противном случае следующий будет этот + 1 (буквально следующий).
                            i + 1 // Самое простое решение - тупо на следующий интервал показать.
                                  //i // Текущий является последним, ведь я в него попал же.
                            );
                        return res;
                    }
                    else
                    {
                        // Не попал. Почему?
                        if (start < element.When)
                        {
                            // Он оказался раньше, чем этот интервал. Значит этот интервал и будет следующим.
                            return new CachedInterval(TimeSpan.Zero, null, i/*, i - 1*/);
                        }
                        // В противном случае - если start >= endDate, просто продолжаем дальше смотреть по списку, другие интервалы.
                    }
                }

                CachedInterval newResult = new CachedInterval(TimeSpan.Zero, null, list.Count/*, list.Count - 1*/);
                return newResult;
            }
        }


        internal CachedInterval CheckIfCatchedNonWorkingIntervalCached(Uco RC, DateTime start, int startSearchFrom)
        {
            if (startSearchFrom == -1)
                return CachedInterval.Empty;
            //if (ModellingsStartDateFixers.TryGetValue(RC, out var dics) && dics.TryGetValue(start, out var res))
            //    return res;

            var newResult = CheckIfCatchedNonWorkingInterval(RC, start, startSearchFrom);

            //if (ModellingsStartDateFixers.TryGetValue(RC, out var dics) && dics.TryGetValue(start, out var res))
            //{
            //    if (res.NextInterval != newResult.NextInterval)
            //    {
            //        ;
            //    }
            //}

            //lock (lockerModellingsStartDateFixers)
            //{
            //    ModellingsStartDateFixers.TryAdd(RC, new());
            //    var dics2 = ModellingsStartDateFixers[RC];
            //    dics2.TryAdd(start, newResult);
            //}

            return newResult;
        }

        #endregion

    }
}
