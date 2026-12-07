using ApsRT.Core.Centers.MasterData;
using ApsRT.Core.Hoppers;
using ApsRT.Core.Stages.Hoppers;
using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UniversalPack.Common.DataLoader;
using Uco = UniversalPack.Common.CodedObject<System.Guid, string>;

namespace ApsRT.Core.Centers.Hoppers
{
    [Hopper(Label = "График НЕдоступности РЦ", IsDirectory = false, IsMultiple = false, UsesGuid = false,/* LoadWhenOnlyZadel = false,*/
        NeededHoppers = new[] { nameof(StagesHopper) })]
    public class NonWorkingIntervalsHopper : IHopperInterface
    {

        WorkingIntervalsMasterData WorkingIntervalsMasterData;

        void IHopperInterface.ActionFile(string filename)
        {

        }

        void IHopperInterface.AfterLoading()
        {

        }

        void IHopperInterface.BeforeAllLoading(Session.Session session, string[] filenames)
        {
            WorkingIntervalsMasterData = session.MasterDataLinks.WorkingIntervalsMasterData;
            //WorkingIntervalsMasterData.ClearNonWorkingIntervals();
        }

        void IHopperInterface.BeforeLoading(string filename, DataLoaderOptions options)
        {

        }

        void IHopperInterface.OnLoading(int rowIndex, IDataReader data, DataLoaderOptions options)
        {
            var model = new WorkingIntervalDataLoaderModel();
            model.LoadFromDataRecord(data, options);
            WorkingIntervalsMasterData.LoadNonWorkingTime(model.CenterName, model.Start, model.End);
        }
    }
}
