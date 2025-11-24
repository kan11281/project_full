using Dapper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MISAQuanLyTaiSan.Infrastructure.TypeHandlers
{
    /// <summary>
    /// Type Handler tùy chỉnh để chuyển đổi giữa Guid và kiểu dữ liệu cơ sở dữ liệu
    /// </summary>
    /// <summary>
    /// CreatedBy: NXBac (19/11/2025)
    /// </summary>
    public class GuidTypeHandler : SqlMapper.TypeHandler<Guid>
    {
        /// <summary>
        /// Chuyển đổi giá trị từ cơ sở dữ liệu sang kiểu Guid
        /// </summary>
        /// <param name="value">Giá trị từ cơ sở dữ liệu (thường là string)</param>
        /// <returns>Giá trị Guid</returns>
        /// <summary>
        /// CreatedBy: NXBac (19/11/2025)
        /// </summary>
        public override Guid Parse(object value)
        {
           
            if (value is string stringValue && Guid.TryParse(stringValue, out var result))
            {
                return result;
            }
            
            if (value == null || value == DBNull.Value)
            {
                return Guid.Empty;
            }

            
            return (Guid)value;
        }

        /// <summary>
        /// Thiết lập giá trị Guid cho tham số truy vấn cơ sở dữ liệu
        /// </summary>
        /// <param name="parameter">Tham số truy vấn</param>
        /// <param name="value">Giá trị Guid</param>
        /// <summary>
        /// CreatedBy: NXBac (19/11/2025)
        /// </summary>
        public override void SetValue(IDbDataParameter parameter, Guid value)
        {
            parameter.Value = value.ToString();
        }
    }
}
