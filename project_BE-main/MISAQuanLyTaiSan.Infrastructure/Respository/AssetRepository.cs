using Dapper;
using MISAQuanLyTaiSan.Core.Dtos;
using MISAQuanLyTaiSan.Core.Entities;
using MISAQuanLyTaiSan.Core.Interface.Repository;
using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace MISAQuanLyTaiSan.Infrastructure.Respository
{
    /// <summary>
    /// Repository xử lý truy xuất dữ liệu cho bảng Asset.
    /// </summary>
    /// <remarks>
    /// Kế thừa BaseRepository để dùng các hàm CRUD cơ bản,
    /// đồng thời bổ sung hàm lấy dữ liệu mở rộng cho Grid.
    /// </remarks>
    /// CreatedBy: NXBac (19/11/2025)
    public class AssetRepository : BaseRepository<Asset>, IAssetRepository
    {
       
        public AssetRepository() : base()
        {
        }
        /// <summary>
        /// Lấy danh sách tài sản (Asset) kèm tên bộ phận
        /// và tên loại tài sản để hiển thị lên Grid.
        /// </summary>
        /// <returns>Danh sách AssetDto đã join dữ liệu.</returns>
        /// <remarks>
        /// Thực hiện LEFT JOIN giữa:
        /// - asset
        /// - department
        /// - asset_type
        /// </remarks>
        /// CreatedBy: NXBac (19/11/2025)
        public List<AssetDto> GetAssetsForGrid()
        {
            using var connection = new MySqlConnection(_connectionString);

            var sql = @"
                SELECT 
                    a.*, 
                    d.department_name AS DepartmentName, 
                    at.asset_type_name AS AssetTypeName
                FROM 
                    asset a
                LEFT JOIN 
                    department d ON a.department_id = d.department_id
                LEFT JOIN 
                    asset_type at ON a.asset_type_id = at.asset_type_id
                ORDER BY a.asset_code DESC; 
            ";

            return connection.Query<AssetDto>(sql).ToList();
        }
    
    }

}
