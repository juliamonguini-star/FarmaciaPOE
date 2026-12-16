using System.Collections.Generic;
using System.Linq;
using FarmaciaDomain.Base;
using FarmaciaRepository.Context;
using Microsoft.EntityFrameworkCore;

namespace FarmaciaRepository.Base
{
    public class BaseRepository<T> : IBaseRepository<T>
        where T : BaseEntity
    {
        protected readonly MyDBContext _context;

        public BaseRepository(MyDBContext context)
        {
            _context = context;
        }

        // CADASTRAR

        public void Create(T entity)
        {
            _context.Set<T>().Add(entity);

            _context.SaveChanges();
        }

        // CONSULTAR POR ID

        public T? ReadById(int id)
        {
            return _context.Set<T>().Find(id);
        }

        // CONSULTAR TODOS

        public IList<T> ReadAll()
        {
            return _context.Set<T>()
                .AsNoTracking()
                .ToList();
        }

        // ATUALIZAR

        public void Update(T entity)
        {
            var registro = ReadById(entity.Id);

            if (registro != null)
            {
                _context.Entry(registro)
                    .CurrentValues.SetValues(entity);

                _context.SaveChanges();
            }
        }

        // EXCLUIR

        public void Delete(int id)
        {
            var entity = ReadById(id);

            if (entity != null)
            {
                _context.Set<T>().Remove(entity);

                _context.SaveChanges();
            }
        }
    }
}