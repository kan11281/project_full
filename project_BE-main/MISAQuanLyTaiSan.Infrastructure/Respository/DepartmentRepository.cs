using MISAQuanLyTaiSan.Core.Entities;
using MISAQuanLyTaiSan.Core.Interface.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MISAQuanLyTaiSan.Infrastructure.Respository
{
    /// <summary>
    /// Triển khai Repository cho Bộ phận (Department)
    /// </summary>
    /// <summary>
    /// CreatedBy: NXBac (19/11/2025)
    /// </summary>
    public class DepartmentRepository : BaseRepository<Department>, IDepartmentRepository
    {
        public DepartmentRepository() : base()
        {
            
        }
    }
}
