namespace VinhKhanh.Shared.Models;

public class PointOfInterest
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Latitude { get; set; }
    public decimal Longitude { get; set; }
    public double Radius { get; set; } // Bán kính kích hoạt (mét)
    public int Priority { get; set; }
    public string ImageUrl { get; set; }

    // Liên kết với danh sách nội dung đa ngôn ngữ
    public List<POIDetail> Details { get; set; } = new();
}

