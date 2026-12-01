using ApsRT.Core.Props;
using ApsRT.Core.Rechanges.RechangesEngine;
using ApsRT.Core.Stages;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace ApsRT.Core.Rechanges
{
    public static class CustomRechangeCriteriaMethods
    {

        public static int GetMethodIndexByName(string name)
        {
            switch (name)
            {
                case nameof(GetOperVid): return 0;
                case nameof(GetPlacesCount): return 1;
                case nameof(GetProstoi): return 2;
                case nameof(GetOtdTara): return 3;
                case nameof(GetVspomTaraCount): return 4;
                case nameof(GetNormTaraCount): return 5;
                case nameof(GetAllOtdTaraCount): return 6;
                case nameof(GetMaterial0): return 7;
                default: return -1;
            }
        }

        public static
        Func<int, Stage, RechangesEngineData, Type, int, PropsLinkerClass, object>[] MethodsArray = new Func<int, Stage, RechangesEngineData, Type, int, PropsLinkerClass, object>[8]
        {
            GetOperVid,
            GetPlacesCount,
            GetProstoi,
            GetOtdTara,
            GetVspomTaraCount,
            GetNormTaraCount,
            GetAllOtdTaraCount,
            GetMaterial0
        };

        public static bool[] ThisMethodIsDynamic = new bool[8]
        {
            false,
            false,
            true,
            true,
            false,
            false,
            false,
            false
        };

        public static
        Func<Stage, int>[] MethodsValuesCountArray = new Func<Stage, int>[8]
        {
            (x) => 1,
            (x) => 1,
            (x) => 1,
            (x) => 1,
            (x) => 1,
            (x) => 1,
            (x) => 1,
            (x) => 1
        };

        // 0 - переналадки, 1 - материалы для них
        public static int[] MethodsTableTypesArray = new int[]
        {
            0,
            0,
            0,
            0,
            0,
            0,
            0,
            0
        };

        /*
         Как получать данные таким образом? Ну например во: 
         */

        // Получит вид операции
        static object GetOperVid(int criteriaIndex, Stage link, RechangesEngineData engineData, Type type, int valueIndex, PropsLinkerClass propLink)
        {
            if (type == typeof(float?)) return null;
            if (type == typeof(string)) return link.OperationVid.Label;
            return link.OperationVid.Code;
        }

        // Получит количество мест
        static object GetPlacesCount(int criteriaIndex, Stage which, RechangesEngineData engineData, Type type, int valueIndex, PropsLinkerClass propLink)
        {
            if (type == typeof(Guid?)) return null;
            if (type == typeof(string)) return which.PlacesCount.ToString();
            return (float)which.PlacesCount;
        }


        private static object GetNormTaraCount(int criteriaIndex, Stage operation, RechangesEngineData data, Type type, int arg4, PropsLinkerClass propLink)
        {
            var ALL = operation.SessionLink.MasterDataLinks.StagesMasterData.AllStages;
            if (type == typeof(Guid?)) return null;
            if (operation.PrevsNormCount == 0)
            {
                if (type == typeof(string))
                    return operation.GhostNormPrevsPlacesCount.ToString();
                return (float?)operation.GhostNormPrevsPlacesCount;
            }
            var list = operation.Prevs.Where(x => !ALL[x].IsVspom && !ALL[x].UsesVspomTara);
            var sum = (float?)(operation.GhostNormPrevsPlacesCount + list.Sum(x => ALL[x].PlacesCount));
            if (type == typeof(string)) return sum.ToString();
            return sum;
        }

        private static object GetAllOtdTaraCount(int criteriaIndex, Stage operation, RechangesEngineData data, Type type, int arg4, PropsLinkerClass propLink)
        {
            var ALL = operation.SessionLink.MasterDataLinks.StagesMasterData.AllStages;
            if (type == typeof(Guid?)) return null;
            var result = operation.GhostVspomPrevsPlacesCount + operation.GhostNormPrevsPlacesCount; // суммирует от предков-призраков места
            if (operation.PrevsNormCount == 0)
            {
                if (type == typeof(string))
                    return result.ToString();
                return (float?)result;
            }
            var list = operation.Prevs.Where(x => !ALL[x].IsVspom);
            var sum = (float?)(result + list.Sum(x => ALL[x].PlacesCount)); // Сумма от призраков + сумма от существующих

            if (type == typeof(string)) return sum.ToString();
            return sum;
        }

        private static object GetVspomTaraCount(int criteriaIndex, Stage operation, RechangesEngineData data, Type type, int arg4, PropsLinkerClass propLink)
        {
            var ALL = operation.SessionLink.MasterDataLinks.StagesMasterData.AllStages;
            if (type == typeof(Guid?)) return null;
            if (operation.PrevsNormCount == 0)
            {
                if (type == typeof(string))
                    return operation.GhostVspomPrevsPlacesCount.ToString();
                return (float?)operation.GhostVspomPrevsPlacesCount;
            }
            var list = operation.Prevs.Where(x => !ALL[x].IsVspom && ALL[x].UsesVspomTara);
            var sum = (float?)(operation.GhostVspomPrevsPlacesCount + list.Sum(x => ALL[x].PlacesCount));
            if (type == typeof(string)) return sum.ToString();
            return sum;
        }

        private static object GetOtdTara(int criteriaIndex, Stage operation, RechangesEngineData data, Type type, int arg4, PropsLinkerClass propLink)
        {
            var ALL = operation.SessionLink.MasterDataLinks.StagesMasterData.AllStages;
            if (type == typeof(float?)) return null;
            if (operation.PrevsNormCount == 0) return (Guid?)null;
            var first = operation.Prevs.FirstOrDefault(x => !ALL[x].IsVspom && !ALL[x].UsesVspomTara, -1);
            if (first == -1)
            {
                if (type == typeof(string)) return null;
                return (Guid?)null;
            }
            var tara = ALL[first].CurrentTara;
            if (tara.IsEmpty)
            {
                if (type == typeof(string)) return null;
                return (Guid?)null;
            }
            if (type == typeof(string)) return tara.Label;
            return tara.Code;
        }


        // Получит часы простоя
        static object GetProstoi(int criteriaIndex, Stage which, RechangesEngineData engineData, Type type, int valueIndex, PropsLinkerClass propLink)
        {
            if (type == typeof(Guid?)) return null;
            if (engineData == null)
            {
                if (type == typeof(string)) return "0";
                return .0f;
            }
            float value = (float)(engineData.ProstoiData.MinValue - engineData.CenterData.LastDate).TotalHours;
            value = MathF.Max(0, value);
            if (type == typeof(string)) return value.ToString();
            return value;
        }

        static object GetMaterial0(int criteriaIndex, Stage which, RechangesEngineData engineData, Type type, int valueIndex, PropsLinkerClass propLink)
        {
            if (/*engineData == null ||*/ which.StageMaterialsInfo == null || which.StageMaterialsInfo.UsedMaterials == null || which.StageMaterialsInfo.UsedMaterials.Count == 0)
            {
                if (type == typeof(string)) return "0";
                if (type == typeof(Guid?)) return null;
                return .0f;
            }

            if (type == typeof(Guid?))
            {
                var BakedMaterials = which.SessionLink.MasterDataLinks.RechangesMasterData.BakedMaterials;
                if (which.StageMaterialsInfo.UsedMaterials.FindIndex(mat => mat.AsMaterialUcoData().Nomenklature == BakedMaterials[0]) > -1) return BakedMaterials[0].Code;

                return null;

            }

            if (type == typeof(string)) return "0";
            return .0f;
        }

    }
}
