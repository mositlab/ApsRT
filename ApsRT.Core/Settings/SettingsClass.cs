using Newtonsoft.Json;
using ApsRT.Core.Orders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApsRT.Core.Settings
{

    /// <summary>
    /// Класс настроек. В настройках содержится масса информации, как АПС должна будет работать.
    /// </summary>
    public class SettingsClass
    {

        public static SettingsClass OriginalSettings = new SettingsClass()
        {
            OriginalDurationTime = 1,
            SaveOnSessionEnd = true,
            MaxDaysBetweenPartias = 30,
            PoolSize = 16,
            OrderCoeffs = new OrderFunctionData[3]
            {
                new OrderFunctionData()
                {
                    Level1 = new OrderFunctionLevelData(1, 1, 1),
                    Level2 = new OrderFunctionLevelData(2, 1, 1),
                    Level3 = new OrderFunctionLevelData(1, 1, 1),
                },
                new OrderFunctionData()
                {
                    Level1 = new OrderFunctionLevelData(1, 1, 1),
                    Level2 = new OrderFunctionLevelData(2, 1, 1),
                    Level3 = new OrderFunctionLevelData(1, 1, 1),
                },
                new OrderFunctionData()
                {
                    Level1 = new OrderFunctionLevelData(1, 1, 1),
                    Level2 = new OrderFunctionLevelData(2, 1, 1),
                    Level3 = new OrderFunctionLevelData(1, 1, 1),
                }
            },
            VKoeffs = new double[] { 0, 0, 0, 1000000, 1000000, 0, 0, 0, 1, 100, 0.1, 0.3, 10000, 1, 0, 0, 0, 0, 0, 0, 0, 500, 0, 0, -100000000, 0, 0, 10000 },
            CriteriasList = new int[] { 4, 6, 5, 3, 1, 2 },
            CriteriasPossibleWorse = new double[] {15, 15, 15, 15, 15, 15, 15 },
            CriteriasMinIterations = new int[] { 100, 100, 100, 100, 100, 100, 100 },
            CriteriasMaxIterations = new int[] { 200, 200, 200, 200, 200, 200, 200 },
            MaxOldSessionPathsDays = 3,
            UseR = false,
            TGamma = 0.05,
            Test_PercentOfStages = 0,
            UseMatrixMergeConditions = true,
            Demos_EnableNonMultPartiasMerge = true,
            PossibleDeadlineOffsetInHours = 12
        };


        #region Для алгоритмов планирования

        [JsonProperty]
        public bool UseR { get; set; }
        [JsonProperty]
        public bool RGlobalTimeDelta { get; set; }
        [JsonProperty]
        public bool RNewDeadlineCounter { get; set; }
        [JsonProperty]
        public bool UseRStar { get; set; }
        [JsonProperty]
        public bool UseT { get; set; }
        [JsonProperty]
        public bool UseG { get; set; }
        [JsonProperty]
        public double TGamma { get; set; }
        [JsonProperty]
        public double TMaxDays { get; set; }
        [JsonProperty]
        public double TMaxDaysPercent { get; set; }
        [JsonProperty]
        public double Test_PercentOfStages { get; set; }

        [JsonProperty]
        public int PoolSize { get; set; }

        [JsonProperty]
        public double[] VKoeffs { get; set; }

        [JsonProperty]
        public int[] CriteriasList { get; set; }

        [JsonProperty]
        public int IterationsCount { get; set; }

        [JsonProperty]
        public double MinutesCount { get; set; }

        [JsonProperty]
        public int CyclesCount { get; set; }

        [JsonProperty]
        public bool UseMinutes { get; set; }

        [JsonProperty]
        public bool UseCycles { get; set; }

        [JsonProperty]
        public OrderFunctionData[] OrderCoeffs { get; set; }

        [JsonProperty]
        public bool UseOnlyMaxCriteriasSettings { get; set; }

        [JsonProperty]
        public double[] CriteriasPossibleWorse { get; set; }

        [JsonProperty]
        public int[] CriteriasMinIterations { get; set; }

        [JsonProperty]
        public int[] CriteriasMaxIterations { get; set; }

        [JsonProperty]
        public int UsedCriteria { get; set; }

        #endregion

        [JsonProperty]
        public double MaxOldSessionPathsDays { get; set; }

        [JsonProperty]
        public Dictionary<string, string[]> HoppersPaths { get; set; }

        [JsonProperty]
        public bool SaveOnSessionEnd { get; set; }

        [JsonProperty]
        public int OriginalDurationTime { get; set; }

        [JsonProperty]
        public bool CreateKillMe { get; set; }

        [JsonProperty]
        public bool CreateStopMe { get; set; }

        [JsonProperty]
        public bool HideConsole { get; set; }

        [JsonProperty]
        public bool AutoDataLoad { get; set; }
        [JsonProperty]
        public bool UseMatrixMergeConditions { get; set; }

        [JsonProperty]
        public bool TransferToGamma { get; set; }

        [JsonProperty]
        public bool UsePseudoTara { get; set; }

        [JsonProperty]
        public bool LogErrors { get; set; }

        [JsonProperty]
        public double MaxDaysBetweenPartias { get; set; }

        [JsonProperty]
        public double PossibleDeadlineOffsetInHours { get; set; }

        [JsonProperty]
        public double MaxDaysToSmenasEnd { get; set; }

        [JsonProperty]
        public FormTheme CurrentTheme { get; set; }



        [JsonProperty]
        public bool Demos_AllDurationsAreOne { get; set; }
        [JsonProperty]
        public bool Demos_AllNaladLengthsAreClear { get; set; }
        [JsonProperty]
        public bool Demos_AllPrevDatesAreNull { get; set; }
        [JsonProperty]
        public bool Demos_AllPartiasAreFree { get; set; }
        [JsonProperty]
        public bool Demos_NoOneRC { get; set; }
        [JsonProperty]
        public bool Demos_BigNaladLengthsFile { get; set; }
        [JsonProperty]
        public bool Demos_CharacteristicsOnOutput { get; set; }
        [JsonProperty]
        public bool Demos_StagesVersionsOnOutput { get; set; }
        [JsonProperty]
        public bool Demos_UseOldPartiasRestrictions { get; set; }
        [JsonProperty]
        public bool Demos_IgnoreAnyTaraErrorsInPartias { get; set; }
        [JsonProperty]
        public bool Demos_EnableNonMultPartiasMerge { get; set; }
        [JsonProperty]
        public bool Demos_BigPartiasLog { get; set; }
        [JsonProperty]
        public bool Demos_BigPlanningLog { get; set; }
        [JsonProperty]
        public bool Demos_NO_WHITESPACES_OnOutput { get; set; }

        [JsonProperty]
        public bool Demos_OutputModsInNaladLengthsFile { get; set; }

        [JsonProperty]
        public bool Demos_CalculateOneOtdTaraRestriction { get; set; }

    }
}
