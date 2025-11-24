using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MISAQuanLyTaiSan.Core.Dtos
{
    public class AssetDto
    {
        public Guid AssetId { get; set; }
        public string AssetCode { get; set; }
        public string AssetName { get; set; }
        public DateTime AssetPurchaseDate { get; set; }

        public DateTime? AssetStartDate { get; set; }

        public int AssetUsageYear { get; set; }
        public int AssetTrackingStartYear { get; set; }
        public decimal AssetQuantity { get; set; }
        public decimal AssetOriginalCost { get; set; }
        public decimal AssetAnnualDepreciation { get; set; }

        // Khóa ngoại
        public Guid DepartmentId { get; set; }
        public Guid AssetTypeId { get; set; }

        // Thông tin liên quan (Tên của các khóa ngoại)
        public string DepartmentName { get; set; }
        public string AssetTypeName { get; set; }
    }
}
