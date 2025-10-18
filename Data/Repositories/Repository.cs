using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using VinylCollectionManager.Data.Interfaces;

namespace VinylCollectionManager.Data.Repositories
{
    /// <summary>
    /// Generic Repository Implementation
    /// 泛型仓储实现 - 展示泛型集合和LINQ Lambda
    /// </summary>
    public class Repository<T> : IRepository<T> where T : class
    {
        protected readonly VinylDbContext _context;
        protected readonly DbSet<T> _dbSet;

        public Repository(VinylDbContext context)
        {
            _context = context;
            _dbSet = context.Set<T>();
        }

        // LINQ Lambda: Simple query
        public async Task<IEnumerable<T>> GetAllAsync()
        {
            return await _dbSet.ToListAsync(); // Generic Collection: List<T>
        }

        // LINQ Lambda: FirstOrDefaultAsync with predicate
        public async Task<T?> GetByIdAsync(int id)
        {
            return await _dbSet.FindAsync(id);
        }

        public async Task<T> AddAsync(T entity)
        {
            await _dbSet.AddAsync(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<T> UpdateAsync(T entity)
        {
            _dbSet.Update(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await GetByIdAsync(id);
            if (entity == null) return false;

            _dbSet.Remove(entity);
            await _context.SaveChangesAsync();
            return true;
        }

        // LINQ Lambda: Complex query with Expression<Func<T, bool>>
        // 复杂LINQ查询 - 使用表达式树
        public async Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate)
        {
            return await _dbSet.Where(predicate).ToListAsync();
        }

        // LINQ Lambda: Count with optional predicate
        public async Task<int> CountAsync(Expression<Func<T, bool>>? predicate = null)
        {
            return predicate == null
                ? await _dbSet.CountAsync()
                : await _dbSet.CountAsync(predicate);
        }

        // LINQ Lambda: Any with predicate
        public async Task<bool> ExistsAsync(Expression<Func<T, bool>> predicate)
        {
            return await _dbSet.AnyAsync(predicate);
        }
    }
}