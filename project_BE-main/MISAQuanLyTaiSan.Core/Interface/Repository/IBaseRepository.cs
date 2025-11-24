using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MISAQuanLyTaiSan.Core.Interface.Repository
{
    /// <summary>
    /// Interface định nghĩa các phương thức CRUD cơ bản cho Repository.
    /// </summary>
    /// <typeparam name="T">
    /// Kiểu Entity mà Repository sẽ làm việc.
    /// </typeparam>
    /// CreatedBy: NXBac (19/11/2025)
    public interface IBaseRepository<T>
    {
        List<T> GetAll();
        T GetById(Guid entityId);
        int Insert(T entity);
    }
}
