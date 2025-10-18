using VinylCollectionManager.Data.Interfaces;
using VinylCollectionManager.Data.Models;

namespace VinylCollectionManager.Services
{
    /// <summary>
    /// Statistics Service Implementation
    /// 统计服务实现 - 展示LINQ Lambda、委托事件、泛型集合
    /// </summary>
    public class StatisticsService : IStatisticsService
    {
        private readonly IRepository<VinylRecord> _repository;

        // Delegate and Event (Assignment Requirement)
        // 委托和事件 - 满足作业要求
        public event EventHandler<CollectionChangedEventArgs>? CollectionChanged;

        public StatisticsService(IRepository<VinylRecord> repository)
        {
            _repository = repository;
        }

        // Method to trigger event
        // 触发事件的方法
        public void OnCollectionChanged(string action, int id, string title)
        {
            CollectionChanged?.Invoke(this, new CollectionChangedEventArgs
            {
                Action = action,
                RecordId = id,
                RecordTitle = title
            });
        }

        // LINQ Lambda: Sum aggregation
        // LINQ Lambda: Sum聚合
        public async Task<decimal> GetTotalCollectionValueAsync()
        {
            var records = await _repository.GetAllAsync();
            return records.Where(r => !r.IsWishlist)
                         .Sum(r => r.Price); // Lambda expression
        }

        // LINQ Lambda: Count with filter
        public async Task<int> GetTotalRecordsCountAsync()
        {
            var records = await _repository.GetAllAsync();
            return records.Count(r => !r.IsWishlist); // Lambda expression
        }

        // LINQ Lambda: GroupBy and ToDictionary
        // 复杂LINQ: 分组并转换为字典（泛型集合）
        public async Task<Dictionary<string, int>> GetRecordsByGenreAsync()
        {
            var records = await _repository.GetAllAsync();
            return records.Where(r => !r.IsWishlist)
                         .GroupBy(r => r.Genre)  // Lambda: grouping
                         .ToDictionary(
                             g => g.Key,         // Lambda: key selector
                             g => g.Count()      // Lambda: value selector
                         );
        }

        // LINQ Lambda: Complex grouping by decade
        // 复杂LINQ: 按年代分组
        public async Task<Dictionary<int, int>> GetRecordsByDecadeAsync()
        {
            var records = await _repository.GetAllAsync();
            return records.Where(r => !r.IsWishlist)
                         .GroupBy(r => (r.ReleaseYear / 10) * 10) // Lambda: decade calculation
                         .OrderBy(g => g.Key)  // Lambda: ordering
                         .ToDictionary(
                             g => g.Key,
                             g => g.Count()
                         );
        }

        // LINQ Lambda: OrderByDescending and Take
        // LINQ Lambda: 降序排序并获取前N条
        public async Task<IEnumerable<VinylRecord>> GetTopExpensiveRecordsAsync(int count)
        {
            var records = await _repository.GetAllAsync();
            return records.Where(r => !r.IsWishlist)
                         .OrderByDescending(r => r.Price)  // Lambda: ordering
                         .Take(count)                      // Lambda: limiting
                         .ToList();
        }

        // LINQ Lambda: OrderByDescending with DateTime
        public async Task<IEnumerable<VinylRecord>> GetRecentlyAddedAsync(int count)
        {
            var records = await _repository.GetAllAsync();
            return records.Where(r => !r.IsWishlist)
                         .OrderByDescending(r => r.DateAdded) // Lambda: date ordering
                         .Take(count)
                         .ToList();
        }

        // LINQ Lambda: Average aggregation
        public async Task<decimal> GetAveragePriceAsync()
        {
            var records = await _repository.GetAllAsync();
            var collection = records.Where(r => !r.IsWishlist).ToList();
            return collection.Any() ? collection.Average(r => r.Price) : 0; // Lambda: average
        }

        // LINQ Lambda: OrderByDescending and FirstOrDefault
        public async Task<VinylRecord?> GetMostExpensiveRecordAsync()
        {
            var records = await _repository.GetAllAsync();
            return records.Where(r => !r.IsWishlist)
                         .OrderByDescending(r => r.Price)
                         .FirstOrDefault(); // Lambda: first or default
        }
    }
}