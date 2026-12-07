using ApsRT.Core.Centers.MasterData;
using ApsRT.Core.Hoppers;
using ApsRT.Core.Stages.Hoppers;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UniversalPack.Common.DataLoader;

namespace ApsRT.Core.Centers.Hoppers
{
    [Hopper(Label = "Рабочие смены", IsDirectory = false, IsMultiple = false, UsesGuid = false,/* LoadWhenOnlyZadel = false,*/
        NeededHoppers = new[] { nameof(StagesHopper) })]
    internal class SmenasHopper : IHopperInterface
    {
        WorkingIntervalsMasterData WorkingIntervalsMasterData;

        void IHopperInterface.ActionFile(string filename)
        {

        }

        void IHopperInterface.AfterLoading()
        {
            WorkingIntervalsMasterData.PostProcessSmenas();
        }

        void IHopperInterface.BeforeAllLoading(Session.Session session, string[] filenames)
        {
            WorkingIntervalsMasterData = session.MasterDataLinks.WorkingIntervalsMasterData;
            WorkingIntervalsMasterData.ClearSmenas();
        }

        void IHopperInterface.BeforeLoading(string filename, DataLoaderOptions options)
        {

        }

        void IHopperInterface.OnLoading(int rowIndex, IDataReader data, DataLoaderOptions options)
        {
            var model = new SmenaDataLoaderModel();
            model.LoadFromDataRecord(data, options);
            WorkingIntervalsMasterData.AddSmena(model);
        }
    }
}
