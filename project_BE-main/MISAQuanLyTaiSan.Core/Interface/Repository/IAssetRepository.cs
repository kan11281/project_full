using MISAQuanLyTaiSan.Core.Dtos;
using MISAQuanLyTaiSan.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MISAQuanLyTaiSan.Core.Interface.Repository
{
    /// <summary>
    /// Repository xử lý truy vấn dữ liệu cho bảng Asset.
    /// </summary>
    /// CreatedBy: NXBac (19/11/2025)
    public interface IAssetRepository : IBaseRepository<Asset>
    {
        List<AssetDto> GetAssetsForGrid();
    }
}
