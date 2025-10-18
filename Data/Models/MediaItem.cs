using System.ComponentModel.DataAnnotations;

namespace VinylCollectionManager.Data.Models
{
    /// <summary>
    /// Abstract base class for all media items (demonstrates Polymorphism)
    /// 抽象基类 - 展示多态性
    /// </summary>
    public abstract class MediaItem
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Artist { get; set; } = string.Empty;

        public DateTime DateAdded { get; set; } = DateTime.Now;

        [Range(0, 100000)]
        public decimal Price { get; set; }

        public string? Notes { get; set; }

        // Abstract method - must be implemented by derived classes
        // 抽象方法 - 子类必须实现
        public abstract string GetMediaType();

        // Virtual method - can be overridden by derived classes
        // 虚方法 - 子类可选择重写
        public virtual string GetDisplayInfo()
        {
            return $"{Title} by {Artist} - ${Price:F2}";
        }
    }
}