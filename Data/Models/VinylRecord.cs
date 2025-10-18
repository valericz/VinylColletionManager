using System.ComponentModel.DataAnnotations;

namespace VinylCollectionManager.Data.Models
{
    /// <summary>
    /// Vinyl Record entity - inherits from MediaItem (Polymorphism)
    /// 黑胶唱片实体 - 继承MediaItem展示多态
    /// </summary>
    public class VinylRecord : MediaItem
    {
        [Required]
        [StringLength(100)]
        public string Genre { get; set; } = string.Empty;

        [Range(1900, 2100)]
        public int ReleaseYear { get; set; }

        [StringLength(50)]
        public string Format { get; set; } = "LP"; // LP, EP, Single

        [StringLength(100)]
        public string Label { get; set; } = string.Empty;

        public bool IsWishlist { get; set; } = false;

        public string? CoverImageUrl { get; set; }

        [Range(1, 10)]
        public int? Condition { get; set; } // 1-10 rating

        // Override abstract method from MediaItem
        // 实现基类的抽象方法
        public override string GetMediaType()
        {
            return "Vinyl Record";
        }

        // Override virtual method with custom implementation
        // 重写基类的虚方法
        public override string GetDisplayInfo()
        {
            return $"{Title} ({ReleaseYear}) - {Artist} [{Genre}] - ${Price:F2}";
        }
    }
}