using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MISAQuanLyTaiSan.Core.Interface.Services
{
    /// <summary>
    /// Interface định nghĩa các nghiệp vụ cơ bản cho Service,
    /// bao gồm các thao tác lấy dữ liệu, lấy theo Id và thêm mới.
    /// </summary>
    /// <typeparam name="TEntity">
    /// Kiểu Entity mà Service xử lý.
    /// </typeparam>
    /// <typeparam name="TDto">
    /// Kiểu Dto dùng để truyền dữ liệu ra bên ngoài.
    /// </typeparam>
    /// CreatedBy: NXBac (19/11/2025)
    public interface IBaseService<TEntity, TDto>
    {
        List<TDto> GetAll();
        TDto GetById(Guid entityId);
        int Insert(TDto dto);
    }
}
