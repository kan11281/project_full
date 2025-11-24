using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MISAQuanLyTaiSan.Core.Entities
{
    [Table("asset")]
    public class Asset
    {

        [Key]
        public Guid AssetId { get; set; }

        [Required(ErrorMessage = "Mã tài sản không được phép để trống.")]
        [StringLength(20)]
        public string AssetCode { get; set; }

        [Required(ErrorMessage = "Tên tài sản không được phép để trống.")]
        [StringLength(255)]
        public string AssetName { get; set; }

        [Required]
        [Column(TypeName = "date")]
        public DateTime AssetPurchaseDate { get; set; }

        [Column(TypeName = "date")]
        public DateTime? AssetStartDate { get; set; }

        [Required]
        public int AssetUsageYear { get; set; }

        [Required]
        public int AssetTrackingStartYear { get; set; }

        [Required]
        [Column(TypeName = "decimal(18, 4)")]
        public decimal AssetQuantity { get; set; }

        [Required]
        [Column(TypeName = "decimal(22, 4)")]
        public decimal AssetOriginalCost { get; set; }

        [Required]
        [Column(TypeName = "decimal(22, 4)")]
        public decimal AssetAnnualDepreciation { get; set; }

        [Required]
        public Guid DepartmentId { get; set; }

        [Required]
        public Guid AssetTypeId { get; set; }

        
        [NotMapped]
        public Department Department { get; set; }
        [NotMapped]
        public AssetType AssetType { get; set; }
    }
}
