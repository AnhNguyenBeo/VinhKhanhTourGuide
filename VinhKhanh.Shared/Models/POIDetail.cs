using System.Text.Json.Serialization;

namespace VinhKhanh.Shared.Models;

public class POIDetail
{
    public int Id { get; set; }

    // Khóa ngoại liên kết với PointOfInterest
    public int PointOfInterestId { get; set; }

    public string LanguageCode { get; set; } = "vi"; // "vi", "en"
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string? AudioUrl { get; set; }

    // Thuộc tính điều hướng (Navigation Property)
    // Dùng JsonIgnore để tránh lỗi vòng lặp vô tận khi chuyển sang JSON
    [JsonIgnore]
    public virtual PointOfInterest? PointOfInterest { get; set; }
}