using MISAQuanLyTaiSan.Core.Dtos;
using MISAQuanLyTaiSan.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MISAQuanLyTaiSan.Core.Interface.Services
{
    /// <summary>
    /// Service xử lý nghiệp vụ liên quan đến tài sản (Asset).
    /// </summary>
    /// CreatedBy: NXBac (19/11/2025)
    public interface IAssetService : IBaseService<Asset, AssetDto>
    {
        List<AssetDto> GetAssetsForGrid();

    }
}
