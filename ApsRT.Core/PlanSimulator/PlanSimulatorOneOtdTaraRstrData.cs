using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Uco = UniversalPack.Common.CodedObject<System.Guid, string>;

namespace ApsRT.Core.PlanSimulator
{
    public class PlanSimulatorOneOtdTaraRstrData
    {
        // Ещё какие-нибудь данные можно

        //public int[] CurrentModFlag;

        public List<PlanSimulatorMod> AllModsInGroup;

        public List<Uco> PossibleRCs;

        public PlanSimulatorOneOtdTaraRstrData(int PoolSize)
        {
            AllModsInGroup = new();
            //CurrentModFlag = new int[PoolSize];
        }
    }
}
