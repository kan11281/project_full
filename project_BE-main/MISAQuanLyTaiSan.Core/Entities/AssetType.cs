using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MISAQuanLyTaiSan.Core.Entities
{
    [Table("asset_type")]
    public class AssetType
    {
    
        [Key]
        public Guid AssetTypeId { get; set; }

   
        [StringLength(20)]
        public string AssetTypeCode { get; set; }


        [Required(ErrorMessage = "Tên loại tài sản không được phép để trống.")]
        [StringLength(255)]
        public string AssetTypeName { get; set; }


        [Required]
        [Column(TypeName = "decimal(18, 4)")]
        public decimal DepreciationRate { get; set; }


        public int? DepreciationYears { get; set; }
    }
}
