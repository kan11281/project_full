using Microsoft.AspNetCore.Mvc;
using MISAQuanLyTaiSan.Core.Dtos;
using MISAQuanLyTaiSan.Core.Entities;
using MISAQuanLyTaiSan.Core.Interface.Services;

namespace MISAQuanLyTaiSanBE.api.Controllers
{
    /// <summary>
    /// Controller xử lý các yêu cầu liên quan đến Bộ phận (Department)
    /// </summary>
    /// CreatedBy: NXBac (19/11/2025)
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentController : BaseController<Department, DepartmentDto, IDepartmentService>
    {
        public DepartmentController(IDepartmentService service) : base(service)
        {
        }
    }
}
