using System.Collections.Generic;
using FarmaciaDomain.Base;

namespace FarmaciaRepository.Base
{
    public interface IBaseRepository<T> where T : BaseEntity
    {
        void Create(T entity);
        T? ReadById(int id);
        IList<T> ReadAll();
        void Update(T entity);
        void Delete(int id);
    }
}