using Microsoft.AspNetCore.Mvc;
using MISAQuanLyTaiSan.Core.Dtos;
using MISAQuanLyTaiSan.Core.Entities;
using MISAQuanLyTaiSan.Core.Interface.Services;

namespace MISAQuanLyTaiSanBE.api.Controllers
{
    /// <summary>
    /// Controller xử lý các yêu cầu liên quan đến Loại Tài sản (AssetType)
    /// CreatedBy: NXBac (19/11/2025)
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class AssetTypeController : BaseController<AssetType, AssetTypeDto, IBaseService<AssetType, AssetTypeDto>>
    {
        public AssetTypeController(IBaseService<AssetType, AssetTypeDto> service) : base(service)
        {
        }

        /// <summary>
        /// API lấy chi tiết Loại tài sản theo ID (dùng để lấy Tỷ lệ hao mòn và Số năm sử dụng)
        /// </summary>
        /// <param name="id">ID của Loại tài sản</param>
        /// <returns>AssetTypeDto</returns>
        /// CreatedBy: NXBac (19/11/2025)
        [HttpGet("{id}")]
        public IActionResult GetById(Guid id)
        {
            try
            {
                var data = _service.GetById(id);
                if (data != null)
                {
                    return Ok(data);
                }
                return NotFound("Không tìm thấy Loại tài sản.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { devMsg = ex.Message, userMsg = "Có lỗi xảy ra khi lấy chi tiết Loại tài sản." });
            }
        }
    }
}
