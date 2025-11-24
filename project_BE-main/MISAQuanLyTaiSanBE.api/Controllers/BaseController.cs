using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MISAQuanLyTaiSan.Core.Interface.Services;

namespace MISAQuanLyTaiSanBE.api.Controllers
{

    /// <summary>
    /// Lớp Base Controller triển khai các API cơ bản (CRUD)
    /// </summary>
    /// <typeparam name="TEntity">Entity (Model)</typeparam>
    /// <typeparam name="TDto">Data Transfer Object</typeparam>
    /// <typeparam name="TService">Interface Service tương ứng</typeparam>
    /// <summary>
    /// CreatedBy: NXBac (19/11/2025)
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public abstract class BaseController<TEntity, TDto, TService> : ControllerBase
        where TEntity : class
        where TDto : class
        where TService : IBaseService<TEntity, TDto>
    {
        protected readonly TService _service;
        /// <summary>
        /// Hàm khởi tạo Base Controller
        /// </summary>
        /// <param name="service">Service được Inject</param>
        /// <summary>
        /// CreatedBy: NXBac (19/11/2025)
        /// </summary>
        public BaseController(TService service)
        {
            _service = service;
        }

        /// <summary>
        /// API lấy tất cả dữ liệu
        /// </summary>
        /// <returns>Danh sách các DTO</returns>
        /// <summary>
        /// CreatedBy: NXBac (19/11/2025)
        /// </summary>
        [HttpGet]
        public IActionResult GetAll()
        {
            try
            {
                var data = _service.GetAll();
                return Ok(data);
            }
            catch (Exception ex)
            {

                return StatusCode(500, new { devMsg = ex.Message, userMsg = "Có lỗi xảy ra get all." });
            }
        }
        /// <summary>
        /// API lấy dữ liệu tài sản kèm theo tên Bộ phận và Loại tài sản cho màn hình danh sách.
        /// Sử dụng thay thế hoặc bổ sung cho BaseController.GetAll()
        /// CreatedBy: NXBac (19/11/2025)
        /// </summary>
        [HttpGet("grid")]
        public IActionResult GetAssetsForGrid()
        {
            try
            {
                var assetService = _service as IAssetService;
                var data = assetService.GetAssetsForGrid();
                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { devMsg = ex.Message, userMsg = "Có lỗi xảy ra khi lấy danh sách tài sản cho Grid." });
            }
        }

    }
}
