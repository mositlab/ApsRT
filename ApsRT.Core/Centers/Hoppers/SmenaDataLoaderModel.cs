using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UniversalPack.Attributes;
using UniversalPack.Common.DataLoader;
using Uco = UniversalPack.Common.CodedObject<System.Guid, string>;

namespace ApsRT.Core.Centers.Hoppers
{
    public class SmenaDataLoaderModel : BaseDataLoaderModel
    {
        private static readonly ICollection<FieldConverterInfo> _fieldConverters;

        static SmenaDataLoaderModel()
        {
            _fieldConverters = DefineFieldConverters<SmenaDataLoaderModel>();
        }

        protected override IEnumerable<FieldConverterInfo> FieldConverters => _fieldConverters;

        [DataRecordCodedObjectColumn("РабочийЦентр_GUID", "РабочийЦентр")]
        public Uco CenterName { get; set; }

        [DataRecordCodedObjectColumn("Смена_GUID", "Смена")]
        public Uco Smena { get; set; }

        [DataRecordColumn("Сотрудник")]
        public string Name { get; set; }

        [DataRecordColumn("Должность")]
        public string Post { get; set; }

        [DataRecordColumn("НомерСмены", defaultIfFail: true)]
        public int SmenaNumber { get; set; }

        [DataRecordColumn("Дата")]
        public DateTime Date { get; set; }

        [DataRecordColumn("ВремяНачала", defaultIfFail: true)]
        public TimeSpan? Start { get; set; }

        [DataRecordColumn("ВремяОкончания", defaultIfFail: true)]
        public TimeSpan? End { get; set; }

    }
}
