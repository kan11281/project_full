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
    /// Repository xử lý dữ liệu cho bảng AssetType.
    /// </summary>
    /// CreatedBy: NXBac (19/11/2025)
    public class AssetTypeRepository : BaseRepository<AssetType>, IAssetTypeRepository
    {
        public AssetTypeRepository() : base()
        {
        }
    }
}
