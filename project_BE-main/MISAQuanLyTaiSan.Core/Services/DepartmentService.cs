using MISA.Core.Services;
using MISAQuanLyTaiSan.Core.Dtos;
using MISAQuanLyTaiSan.Core.Entities;
using MISAQuanLyTaiSan.Core.Interface.Repository;
using MISAQuanLyTaiSan.Core.Interface.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MISAQuanLyTaiSan.Core.Services
{
    /// <summary>
    /// Service xử lý nghiệp vụ cho Department.
    /// </summary>
    /// CreatedBy: NXBac (19/11/2025)
    public class DepartmentService : BaseService<Department, DepartmentDto, IDepartmentRepository>, IDepartmentService
    {
        public DepartmentService(IDepartmentRepository repository) : base(repository)
        {
        }
    }
}
