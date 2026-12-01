using ApsRT.Core.Centers.Hoppers;
using ApsRT.Core.Hoppers;
using ApsRT.Core.Rechanges;
using ApsRT.Core.Rechanges.Hoppers;
using ApsRT.Core.Rechanges.MasterData;
using ApsRT.Core.Session;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Data;
using System.Numerics;
using UniversalPack.Common;
using UniversalPack.Common.DataLoader;
using UniversalPack.Extensions;
using Uco = UniversalPack.Common.CodedObject<System.Guid, string>;

namespace ApsRT.Rechanges.Hoppers
{
    [Hopper(Label = "Запеченные материалы", LoadWhenOnZadel = false, LoadWhenOnPart = false, IsDirectory = false, IsMultiple = false, MustBeFilledWithData = false, UsesGuid = false)]
    internal class BakedMaterialsHopper : IHopperInterface
    {

        RechangesMasterData RechangesMasterData;

        public void ActionFile(string filename)
        {

        }

        public void AfterLoading()
        {

        }

        public void BeforeAllLoading(Session session, string[] filenames)
        {
            RechangesMasterData = session.MasterDataLinks.RechangesMasterData;
            RechangesMasterData.BakedMaterials.Clear();
        }

        public void BeforeLoading(string filename, DataLoaderOptions options)
        {

        }

        public void OnLoading(int rowIndex, IDataReader data, DataLoaderOptions options)
        {
            var model = new BakedMaterialsDataLoaderModel();
            model.LoadFromDataRecord(data, options);
            RechangesMasterData.BakedMaterials.Add(model.Index, model.Name);
        }
    }
}
