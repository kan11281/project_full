using Dapper;
using MISAQuanLyTaiSan.Core.Interface.Repository;
using MySqlConnector;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Xml.Linq;
namespace MISAQuanLyTaiSan.Infrastructure.Respository
{
    public class BaseRepository<T> : IBaseRepository<T> where T : class
    {
       
        protected readonly string _connectionString = "Host=localhost;Port=3306;Database=asset_management;User Id=root;Password=112811;;";
        protected readonly string _tableName;
        protected readonly string _keyProperty;

        /// <summary>
        /// Chuyển đổi từ định dạng PascalCase (C#) sang snake_case (MySQL).
        /// </summary>
        /// <param name="pascalCase">Chuỗi PascalCase</param>
        /// <returns>Chuỗi snake_case</returns>
        /// CreatedBy: NXBac (19/11/2025)
        private string ToSnakeCase(string pascalCase)
        {
            if (string.IsNullOrEmpty(pascalCase)) return pascalCase;
            return Regex.Replace(pascalCase, @"([A-Z])", "_$1").ToLower().TrimStart('_');
        }
        /// <summary>
        /// Hàm khởi tạo, lấy tên bảng từ tên Entity
        /// </summary>
        /// <summary>
        /// CreatedBy: NXBac (19/11/2025)
        /// </summary>
        public BaseRepository()
        {

            var tableAttr = typeof(T).GetCustomAttribute<TableAttribute>();
            _tableName = tableAttr?.Name ?? typeof(T).Name.ToLower();

            var keyProp = typeof(T).GetProperties()
                .FirstOrDefault(p => p.GetCustomAttribute<KeyAttribute>() != null);

            if (keyProp != null)
                _keyProperty = keyProp.Name;
            else
                throw new Exception($"Entity {typeof(T).Name} không có thuộc tính [Key].");
        }

          
        
        /// <summary>
        /// Lấy tất cả bản ghi (records) của Entity
        /// </summary>
        /// <returns>Danh sách các Entity</returns>
        /// <summary>
        /// CreatedBy: NXBac (19/11/2025)
        /// </summary>
        public List<T> GetAll()
        {
            using var connection = new MySqlConnection(_connectionString);
            var sql = $"SELECT * FROM {_tableName}";
            return connection.Query<T>(sql).ToList();
        }

        /// <summary>
        /// Lấy Entity theo ID
        /// </summary>
        /// <param name="entityId">ID của Entity</param>
        /// <returns>Entity</returns>
        ///  /// <summary>
        /// CreatedBy: NXBac (19/11/2025)
        /// </summary>
        public T GetById(Guid entityId)
        {
            using var connection = new MySqlConnection(_connectionString);
            var keyColumnName = ToSnakeCase(_keyProperty);
            var sql = $"SELECT * FROM {_tableName} WHERE {keyColumnName} = @Id";
            var parameters = new DynamicParameters();
            parameters.Add("@Id", entityId);

            return connection.QueryFirstOrDefault<T>(sql, parameters);
        }

        /// <summary>
        /// Thêm mới một bản ghi vào DB
        /// </summary>
        /// <param name="entity">Entity cần thêm</param>
        /// <returns>Số bản ghi bị ảnh hưởng</returns>
        ///  /// <summary>
        /// CreatedBy: NXBac (19/11/2025)
        /// </summary>
        public int Insert(T entity)
        {
            using var connection = new MySqlConnection(_connectionString);

            var properties = typeof(T).GetProperties().Where(p =>
                p.Name != _keyProperty && 
                !p.IsDefined(typeof(NotMappedAttribute), false) && 
                p.CanWrite 
            );

            var columnNames = string.Join(", ", properties.Select(p => ToSnakeCase(p.Name)));
            var parameterNames = string.Join(", ", properties.Select(p => $"@{p.Name}"));

            columnNames = $"{ToSnakeCase(_keyProperty)}, {columnNames}";
            parameterNames = $"@{_keyProperty}, {parameterNames}";

            var keyPropInfo = typeof(T).GetProperty(_keyProperty);
            if (keyPropInfo != null && keyPropInfo.PropertyType == typeof(Guid))
            {
                var currentValue = (Guid)keyPropInfo.GetValue(entity);
                if (currentValue == Guid.Empty)
                {
                    keyPropInfo.SetValue(entity, Guid.NewGuid());
                }
            }

            var sql = $"INSERT INTO {_tableName} ({columnNames}) VALUES ({parameterNames})";

            return connection.Execute(sql, entity);
        }

    }
}
