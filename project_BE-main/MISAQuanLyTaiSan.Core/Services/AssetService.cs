using MISAQuanLyTaiSan.Core.Dtos;
using MISAQuanLyTaiSan.Core.Entities;
using MISAQuanLyTaiSan.Core.Interface.Repository;
using MISAQuanLyTaiSan.Core.Interface.Services;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MISA.Core.Services
{
    /// <summary>
    /// Service xử lý nghiệp vụ cho tài sản (Asset).
    /// </summary>
    /// <remarks>
    /// Ngoài CRUD cơ bản từ BaseService, AssetService bổ sung:
    /// - Kiểm tra sự tồn tại của Department trước khi Insert
    /// - Kiểm tra sự tồn tại của AssetType trước khi Insert
    /// - Lấy danh sách Asset có join dữ liệu hiển thị Grid
    /// </remarks>
    /// CreatedBy: NXBac (19/11/2025)
    public class AssetService : BaseService<Asset, AssetDto, IAssetRepository>, IAssetService
    {

        private readonly IAssetRepository _assetRepository; 
        private readonly IAssetTypeRepository _assetTypeRepository;
        private readonly IDepartmentRepository _departmentRepository;
        /// <summary>
        /// Khởi tạo AssetService.
        /// </summary>
        /// <param name="repository">Repository Asset.</param>
        /// <param name="assetTypeRepository">Repository loại tài sản.</param>
        /// <param name="departmentRepository">Repository phòng ban.</param>
        /// CreatedBy: NXBac (19/11/2025)
        public AssetService(IAssetRepository repository, IAssetTypeRepository assetTypeRepository, IDepartmentRepository departmentRepository) : base(repository)
        {
            _assetRepository = repository; 
            _assetTypeRepository = assetTypeRepository;
            _departmentRepository = departmentRepository;
        }
        /// <summary>
        /// Lấy dữ liệu Asset đã join loại tài sản & bộ phận.
        /// </summary>
        /// <returns>Danh sách AssetDto.</returns>
        /// CreatedBy: NXBac (19/11/2025)
        public List<AssetDto> GetAssetsForGrid()
        {
            var assets = _assetRepository.GetAssetsForGrid();
            return assets;
        }
        /// <summary>
        /// Thêm mới tài sản sau khi kiểm tra hợp lệ:
        /// - DepartmentId phải tồn tại
        /// - AssetTypeId phải tồn tại
        /// </summary>
        /// <param name="dto">Thông tin tài sản.</param>
        /// <returns>Số bản ghi bị ảnh hưởng.</returns>
        /// <exception cref="Exception">Nếu dữ liệu không hợp lệ.</exception>
        /// CreatedBy: NXBac (19/11/2025)
        public override int Insert(AssetDto dto)
        {
            if (dto.DepartmentId == Guid.Empty)
            {
                throw new Exception("DepartmentId không được phép để trống."); 
            }
            var dept = _departmentRepository.GetById(dto.DepartmentId);
            if (dept == null)
            {
                throw new Exception($"DepartmentId '{dto.DepartmentId}' không tồn tại trong hệ thống.");
            }

            if (dto.AssetTypeId == Guid.Empty)
            {
                throw new Exception("AssetTypeId không được phép để trống."); 
            }
            var assetType = _assetTypeRepository.GetById(dto.AssetTypeId);
            if (assetType == null)
            {
                throw new Exception($"AssetTypeId '{dto.AssetTypeId}' không tồn tại trong hệ thống.");
            }
            return base.Insert(dto);
        }
    }
}
     
    

