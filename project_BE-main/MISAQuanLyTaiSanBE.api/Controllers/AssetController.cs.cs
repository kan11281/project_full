using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MISAQuanLyTaiSan.Core.Dtos;
using MISAQuanLyTaiSan.Core.Entities;
using MISAQuanLyTaiSan.Core.Interface.Services;


namespace MISAQuanLyTaiSanBE.api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AssetController : BaseController<Asset, AssetDto, IAssetService>
    {
        
        public AssetController(IAssetService service) : base(service)
        {
        }
        /// <summary>
        /// API Thêm mới một Tài sản
        /// </summary>
        /// <param name="assetDto">Thông tin tài sản cần thêm</param>
        /// <returns>201 Created nếu thành công</returns>
        [HttpPost]
        public IActionResult InsertAsset([FromBody] AssetDto assetDto)
        {
            try
            {
                var rowAffects = _service.Insert(assetDto);
                if (rowAffects > 0)
                {
                    return StatusCode(201, "Thêm mới tài sản thành công.");
                }
                return StatusCode(500, new { devMsg = "Insert failed", userMsg = "Thêm mới tài sản thất bại." });
            }
            catch (Exception ex)
            {
                // Ghi log lỗi chi tiết hơn nếu cần
                return StatusCode(500, new { devMsg = ex.Message, userMsg = "Có lỗi xảy ra khi thêm mới tài sản." });
            }
        }
    }
}
