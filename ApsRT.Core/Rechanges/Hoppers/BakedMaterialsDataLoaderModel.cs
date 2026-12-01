using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UniversalPack.Attributes;
using UniversalPack.Common.DataLoader;
using Uco = UniversalPack.Common.CodedObject<System.Guid, string>;

namespace ApsRT.Core.Rechanges.Hoppers
{
    public class BakedMaterialsDataLoaderModel : BaseDataLoaderModel
    {
        private static readonly ICollection<FieldConverterInfo> _fieldConverters;

        static BakedMaterialsDataLoaderModel()
        {
            _fieldConverters = DefineFieldConverters<BakedMaterialsDataLoaderModel>();
        }

        protected override IEnumerable<FieldConverterInfo> FieldConverters => _fieldConverters;


        [DataRecordCodedObjectColumn("Материал_GUID", "Материал")]
        public Uco Name { get; set; }

        [DataRecordColumn("Индекс")]
        public int Index { get; set; }

    }
}
