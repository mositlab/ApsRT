using ApsRT.Core.Centers.Hoppers;
using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Uco = UniversalPack.Common.CodedObject<System.Guid, string>;

namespace ApsRT.Core.Centers.MasterData
{
    public class CentersSmenasMasterData
    {
        public Session.Session SessionLink { get; }

        public CentersSmenasMasterData(Session.Session session)
        {
            SessionLink = session;
        }

        public void ClearAll()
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

        public void PostProcess()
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
    }
}
