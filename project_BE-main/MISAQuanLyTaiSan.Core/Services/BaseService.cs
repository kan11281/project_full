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
    /// Lớp service cơ sở cung cấp các chức năng CRUD chung cho mọi Entity.
    /// </summary>
    /// <typeparam name="TEntity">Entity trong tầng Core.</typeparam>
    /// <typeparam name="TDto">DTO dùng để giao tiếp với Controller.</typeparam>
    /// <typeparam name="TRepository">Repository tương ứng với Entity.</typeparam>
    /// CreatedBy: NXBac (19/11/2025)
    public abstract class BaseService<TEntity, TDto, TRepository> : IBaseService<TEntity, TDto>
        where TEntity : class
        where TDto : class
        where TRepository : IBaseRepository<TEntity>
    {
        protected readonly TRepository _repository;

        /// <summary>
        /// Khởi tạo BaseService.
        /// </summary>
        /// <param name="repository">Repository tương ứng để thao tác DB.</param>
        /// CreatedBy: NXBac (19/11/2025)
        public BaseService(TRepository repository)
        {
            _repository = repository;
        }
        /// <summary>
        /// Chuyển đổi Entity → DTO bằng cách copy các property có cùng tên.
        /// </summary>
        /// <param name="entity">Entity cần chuyển đổi.</param>
        /// <returns>Đối tượng TDto tương ứng.</returns>
        /// CreatedBy: NXBac (19/11/2025)

        protected virtual TDto MapEntityToDto(TEntity entity)
        {
            if (entity == null) return null;
   
            var dto = Activator.CreateInstance<TDto>();
            var dtoProps = typeof(TDto).GetProperties();
            var entityProps = typeof(TEntity).GetProperties();

            foreach (var dtoProp in dtoProps)
            {
                var entityProp = entityProps.FirstOrDefault(p => p.Name == dtoProp.Name);
                if (entityProp != null && dtoProp.CanWrite)
                {
                    dtoProp.SetValue(dto, entityProp.GetValue(entity));
                }
            }
            return dto;
        }
        /// <summary>
        /// Chuyển đổi DTO → Entity bằng cách copy các property có cùng tên.
        /// </summary>
        /// <param name="dto">DTO cần chuyển đổi.</param>
        /// <returns>Entity tương ứng.</returns>
        /// CreatedBy: NXBac (19/11/2025)
        protected virtual TEntity MapDtoToEntity(TDto dto)
        {
            if (dto == null) return null;
          
            var entity = Activator.CreateInstance<TEntity>();
            var entityProps = typeof(TEntity).GetProperties();
            var dtoProps = typeof(TDto).GetProperties();

            foreach (var entityProp in entityProps)
            {
                var dtoProp = dtoProps.FirstOrDefault(p => p.Name == entityProp.Name);
                if (dtoProp != null && entityProp.CanWrite)
                {
                    entityProp.SetValue(entity, dtoProp.GetValue(dto));
                }
            }
            return entity;
        }
        /// <summary>
        /// Lấy toàn bộ bản ghi trong bảng tương ứng.
        /// </summary>
        /// <returns>Danh sách DTO.</returns>
        /// CreatedBy: NXBac (19/11/2025)
        public virtual List<TDto> GetAll()
        {
            var entities = _repository.GetAll();
            return entities.Select(e => MapEntityToDto(e)).ToList();
        }
        /// <summary>
        /// Lấy một bản ghi theo Id.
        /// </summary>
        /// <param name="entityId">Id của bản ghi.</param>
        /// <returns>DTO tương ứng nếu tồn tại.</returns>
        /// CreatedBy: NXBac (19/11/2025)
        public TDto GetById(Guid entityId)
        {
            var entity = _repository.GetById(entityId);
            return MapEntityToDto(entity);
        }
        /// <summary>
        /// Thêm mới một bản ghi vào DB.
        /// </summary>
        /// <param name="dto">DTO cần thêm.</param>
        /// <returns>Số bản ghi bị ảnh hưởng.</returns>
        /// <remarks>BaseService không kiểm tra nghiệp vụ, các service con sẽ override nếu cần.</remarks>
        /// CreatedBy: NXBac (19/11/2025)
        public virtual int Insert(TDto dto)
        {
            var entity = MapDtoToEntity(dto);
            return _repository.Insert(entity);
        }


    }
}
