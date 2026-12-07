using API1.DTOs;
using API1.Repositories;
using AutoMapper;

namespace API1.Services
{
    public abstract class CrudService<TEntity, TDto, TCreate, TUpdate, TPatch> : ICrudService<TDto, TCreate, TUpdate, TPatch>
        where TEntity : class
    {
        protected readonly IRepository<TEntity> Repository;
        protected readonly IMapper Mapper;

        protected CrudService(IRepository<TEntity> repository, IMapper mapper)
        {
            Repository = repository;
            Mapper = mapper;
        }

        protected abstract string EntityName { get; }

        protected abstract int GetId(TEntity entity);

        protected virtual Task<ServiceResult?> ValidateAsync(TEntity entity) => Task.FromResult<ServiceResult?>(null);

        protected virtual Task<ServiceResult?> ValidateDeleteAsync(TEntity entity) => Task.FromResult<ServiceResult?>(null);

        protected virtual void BeforeSave(TEntity entity, object dto)
        {
        }

        protected virtual void BeforeDelete(TEntity entity)
        {
        }

        protected ServiceResult NotFoundResult(int id) => ServiceResult.NotFound($"{EntityName} с id {id} не найден(а)");

        public async Task<PagedResult<TDto>> GetPageAsync(int page, int pageSize)
        {
            var (items, totalCount) = await Repository.GetPageAsync(page, pageSize);
            return new PagedResult<TDto> { Items = Mapper.Map<List<TDto>>(items), TotalCount = totalCount };
        }

        public async Task<TDto?> GetByIdAsync(int id)
        {
            var entity = await Repository.GetByIdAsync(id);
            return entity is null ? default : Mapper.Map<TDto>(entity);
        }

        public async Task<ServiceResult<TDto>> CreateAsync(TCreate dto)
        {
            var entity = Mapper.Map<TEntity>(dto);
            var error = await ValidateAsync(entity);
            if (error is not null) return ServiceResult<TDto>.From(error);

            BeforeSave(entity, dto!);
            Repository.Add(entity);
            await Repository.SaveChangesAsync();

            var created = await Repository.GetByIdAsync(GetId(entity));
            return ServiceResult<TDto>.Success(Mapper.Map<TDto>(created));
        }

        public Task<ServiceResult> UpdateAsync(int id, TUpdate dto) => ApplyAsync(id, dto!);

        public Task<ServiceResult> PatchAsync(int id, TPatch dto) => ApplyAsync(id, dto!);

        private async Task<ServiceResult> ApplyAsync(int id, object dto)
        {
            var entity = await Repository.GetByIdAsync(id);
            if (entity is null) return NotFoundResult(id);

            Mapper.Map(dto, entity, dto.GetType(), typeof(TEntity));
            var error = await ValidateAsync(entity);
            if (error is not null) return error;

            BeforeSave(entity, dto);
            await Repository.SaveChangesAsync();
            return ServiceResult.Success();
        }

        public async Task<ServiceResult> DeleteAsync(int id)
        {
            var entity = await Repository.GetByIdAsync(id);
            if (entity is null) return NotFoundResult(id);

            var error = await ValidateDeleteAsync(entity);
            if (error is not null) return error;

            BeforeDelete(entity);
            Repository.Remove(entity);
            await Repository.SaveChangesAsync();
            return ServiceResult.Success();
        }
    }
}
