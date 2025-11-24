using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MISAQuanLyTaiSan.Core.Dtos
{
    public class AssetTypeDto
    {
        public Guid AssetTypeId { get; set; }
        public string AssetTypeCode { get; set; }
        public string AssetTypeName { get; set; }
        public decimal DepreciationRate { get; set; }
        public int? DepreciationYears { get; set; }
    }
}
