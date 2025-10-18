using VinylCollectionManager.Data.Models;

namespace VinylCollectionManager.Data.Interfaces
{
    /// <summary>
    /// Statistics Service Interface (Interface #2 - Assignment Requirement)
    /// 统计服务接口 - 满足作业要求的接口2
    /// </summary>
    public interface IStatisticsService
    {
        // Delegate and Event (Assignment Requirement)
        event EventHandler<CollectionChangedEventArgs>? CollectionChanged;

        // LINQ Lambda operations for statistics
        Task<decimal> GetTotalCollectionValueAsync();
        Task<int> GetTotalRecordsCountAsync();
        Task<Dictionary<string, int>> GetRecordsByGenreAsync();
        Task<Dictionary<int, int>> GetRecordsByDecadeAsync();
        Task<IEnumerable<VinylRecord>> GetTopExpensiveRecordsAsync(int count);
        Task<IEnumerable<VinylRecord>> GetRecentlyAddedAsync(int count);
        Task<decimal> GetAveragePriceAsync();
        Task<VinylRecord?> GetMostExpensiveRecordAsync();
    }

    /// <summary>
    /// Event arguments for collection changes
    /// 集合变化的事件参数
    /// </summary>
    public class CollectionChangedEventArgs : EventArgs
    {
        public string Action { get; set; } = string.Empty;
        public int RecordId { get; set; }
        public string RecordTitle { get; set; } = string.Empty;
    }
}