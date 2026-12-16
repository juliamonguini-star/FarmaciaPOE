using FarmaciaDomain.Base;

namespace FarmaciaService.Base
{
    public interface IBaseService<T> where T : BaseEntity
    {
        void Create(T entity);
        T? ReadById(int id);
        IList<T> ReadAll();
        void Update(T entity);
        void Delete(int id);
    }
}