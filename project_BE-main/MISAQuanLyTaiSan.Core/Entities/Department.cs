using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MISAQuanLyTaiSan.Core.Entities
{
    [Table("department")]
    public class Department
    {

        [Key]
        public Guid DepartmentId { get; set; }


        [StringLength(20)]
        public string DepartmentCode { get; set; }

        [Required(ErrorMessage = "Tên bộ phận không được phép để trống.")]
        [StringLength(255)]
        public string DepartmentName { get; set; }
    }
}
