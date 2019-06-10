using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GenericSQLEncryptor
{
    public class GenericRepository<TEntity>
        where TEntity : class
    {
        private readonly GenericDBContext _context;

        public GenericRepository(GenericDBContext context)
        {
            _context = context;
        }

        IQueryable<TEntity> GetAllEntities()
        {
            return _context.Set<TEntity>().AsNoTracking();
        }

        public async Task<TEntity> GetEntityByIDAsync(int id)
        {
            return await _context.Set<TEntity>().FirstOrDefaultAsync(e => e.Id == id);
        }

        public async Task CreateEntity(TEntity entity)
        {
            await _context.Set<TEntity>().AddAsync(entity);

        }
        public async Task UpdateEntity(int id, TEntity entity)
        {

        }
        public async Task DeleteEntity(int id)
        {

        }
    }
}
