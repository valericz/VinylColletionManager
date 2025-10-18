using System.Linq.Expressions;

namespace VinylCollectionManager.Data.Interfaces
{
    /// <summary>
    /// Generic Repository Interface (Interface #1 - Assignment Requirement)
    /// 泛型仓储接口 - 满足作业要求的接口1
    /// Uses Generic Collections: IEnumerable<T>
    /// </summary>
    public interface IRepository<T> where T : class
    {
        // CRUD Operations
        Task<IEnumerable<T>> GetAllAsync();
        Task<T?> GetByIdAsync(int id);
        Task<T> AddAsync(T entity);
        Task<T> UpdateAsync(T entity);
        Task<bool> DeleteAsync(int id);

        // LINQ Lambda expressions for filtering
        // 使用LINQ Lambda表达式进行过滤
        Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate);
        Task<int> CountAsync(Expression<Func<T, bool>>? predicate = null);

        // Demonstrates use of IEnumerable (Generic Collection)
        Task<bool> ExistsAsync(Expression<Func<T, bool>> predicate);
    }
}