using Microsoft.EntityFrameworkCore;
using ProjetPoolHockey.Data;
using ProjetPoolHockey.Services.IServices;

namespace ProjetPoolHockey.Services
{
    public class ServiceBaseAsync<T> : IServiceBaseAsync<T> where T : class
    {
        protected readonly ProjetPoolHockeyContext _context;

        protected readonly DbSet<T> _dbSet;

        public ServiceBaseAsync(ProjetPoolHockeyContext context)
        {
            _context = context;
            _dbSet = _context.Set<T>();
        }

        public async Task<T> CreateAsync(T entity)
        {
            await _dbSet.AddAsync(entity);

            await _context.SaveChangesAsync();

            return entity;

        }

        public virtual async Task DeleteAsync(int id)
        {
            var entity = await this.GetByIdAsync(id);
            if(entity != null)
            {
                _dbSet.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }

        public async Task EditAsync(T entity)
        {
            if (_context.Entry(entity).State == EntityState.Detached)
                _context.Update<T>(entity);
            else _context.Entry(entity).State = EntityState.Modified;
            await _context.SaveChangesAsync();

        }

        public async Task<IReadOnlyList<T>> GetAllAsync()
        {
            return await _dbSet.ToListAsync();
        }

        public async Task<T?> GetByIdAsync(int id)
        {
            return await _dbSet.FindAsync(id);
        }
        
    }
}
