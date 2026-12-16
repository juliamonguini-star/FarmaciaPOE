using FarmaciaDomain.Base;
using FarmaciaRepository.Base;
using FluentValidation;

namespace FarmaciaService.Base
{
    public class BaseService<T> : IBaseService<T>
        where T : BaseEntity
    {
        private readonly IBaseRepository<T> _repository;
        private readonly IValidator<T> _validator;

        public BaseService(
            IBaseRepository<T> repository,
            IValidator<T> validator)
        {
            _repository = repository;
            _validator = validator;
        }

        public void Create(T entity)
        {
            _validator.ValidateAndThrow(entity);
            _repository.Create(entity);
        }

        public T? ReadById(int id)
        {
            return _repository.ReadById(id);
        }

        public IList<T> ReadAll()
        {
            return _repository.ReadAll();
        }

        public void Update(T entity)
        {
            _validator.ValidateAndThrow(entity);
            _repository.Update(entity);
        }

        public void Delete(int id)
        {
            _repository.Delete(id);
        }
    }
}