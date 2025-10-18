using VinylCollectionManager.Data.Models;

namespace VinylCollectionManager.Extensions
{
    /// <summary>
    /// Extension methods for VinylRecord
    /// 扩展方法 - 展示C#扩展方法特性
    /// </summary>
    public static class VinylExtensions
    {
        // Extension method to format price
        // 扩展方法: 格式化价格
        public static string GetFormattedPrice(this VinylRecord record)
        {
            return $"${record.Price:F2}";
        }

        // Extension method to get age of record
        // 扩展方法: 获取唱片年龄
        public static int GetAge(this VinylRecord record)
        {
            return DateTime.Now.Year - record.ReleaseYear;
        }

        // Extension method to check if vintage (>30 years)
        // 扩展方法: 检查是否为古董（超过30年）
        public static bool IsVintage(this VinylRecord record)
        {
            return record.GetAge() > 30;
        }

        // Extension method to get condition rating
        // 扩展方法: 获取状况评级
        public static string GetConditionRating(this VinylRecord record)
        {
            return record.Condition switch
            {
                >= 9 => "Mint",
                >= 7 => "Very Good",
                >= 5 => "Good",
                >= 3 => "Fair",
                _ => "Poor"
            };
        }

        // LINQ Extension: Filter by decade
        // LINQ扩展: 按年代过滤
        public static IEnumerable<VinylRecord> FilterByDecade(
            this IEnumerable<VinylRecord> records,
            int decade)
        {
            return records.Where(r =>
                r.ReleaseYear >= decade &&
                r.ReleaseYear < decade + 10
            );
        }

        // LINQ Extension: Search by keyword
        // LINQ扩展: 关键词搜索
        public static IEnumerable<VinylRecord> SearchByKeyword(
            this IEnumerable<VinylRecord> records,
            string keyword)
        {
            keyword = keyword.ToLower();
            return records.Where(r =>
                r.Title.ToLower().Contains(keyword) ||
                r.Artist.ToLower().Contains(keyword) ||
                r.Genre.ToLower().Contains(keyword)
            );
        }
    }
}