using MISAQuanLyTaiSan.Core.Interface.Repository;
using MISAQuanLyTaiSan.Core.Interface.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MISA.Core.Services
{
   
    public abstract class BaseService<TEntity, TDto, TRepository> : IBaseService<TEntity, TDto>
        where TEntity : class
        where TDto : class
        where TRepository : IBaseRepository<TEntity>
    {
        protected readonly TRepository _repository;

        // Dependency Injection cho Repository
        public BaseService(TRepository repository)
        {
            _repository = repository;
        }

        // --- Các phương thức Mapping (Cần được cài đặt cụ thể hơn trong thực tế) ---
        protected virtual TDto MapEntityToDto(TEntity entity)
        {
            if (entity == null) return null;
            // Sử dụng Reflection để Map đơn giản (cần dùng AutoMapper trong dự án lớn)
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

        protected virtual TEntity MapDtoToEntity(TDto dto)
        {
            if (dto == null) return null;
            // Sử dụng Reflection để Map đơn giản (cần dùng AutoMapper trong dự án lớn)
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
        // -------------------------------------------------------------------------


        public virtual List<TDto> GetAll()
        {
            var entities = _repository.GetAll();
            return entities.Select(e => MapEntityToDto(e)).ToList();
        }

        public virtual TDto GetById(Guid entityId)
        {
            var entity = _repository.GetById(entityId);
            return MapEntityToDto(entity);
        }

        public virtual Guid Insert(TDto entityDto)
        {
            // 1. Validate DTO (nếu có logic chung)
            ValidateBeforeInsert(entityDto);

            // 2. Mapping DTO -> Entity
            var entity = MapDtoToEntity(entityDto);

            // Tìm và set ID nếu nó là Guid và chưa được set
            var idProperty = typeof(TEntity).GetProperties().FirstOrDefault(p => p.Name.EndsWith("Id") && p.PropertyType == typeof(Guid));
            if (idProperty != null && (Guid)idProperty.GetValue(entity) == Guid.Empty)
            {
                idProperty.SetValue(entity, Guid.NewGuid());
            }

            // 3. Gọi Repository
            return _repository.Insert(entity);
        }

        public virtual int Update(Guid entityId, TDto entityDto)
        {
            // 1. Validate DTO
            ValidateBeforeUpdate(entityDto);

            // 2. Mapping DTO -> Entity
            var entity = MapDtoToEntity(entityDto);

            // 3. Đảm bảo ID của Entity khớp với ID truyền vào
            var idProperty = typeof(TEntity).GetProperties().FirstOrDefault(p => p.Name.EndsWith("Id") && p.PropertyType == typeof(Guid));
            if (idProperty != null)
            {
                idProperty.SetValue(entity, entityId);
            }

            // 4. Gọi Repository
            return _repository.Update(entity);
        }

        public virtual int Delete(Guid entityId)
        {
            return _repository.Delete(entityId);
        }

        // Phương thức trừu tượng để triển khai logic Validate riêng biệt
        protected abstract void ValidateBeforeInsert(TDto dto);
        protected abstract void ValidateBeforeUpdate(TDto dto);
    }
}
