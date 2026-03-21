using System.Net.Http.Json;
using VinhKhanh.Shared.Models;

namespace VinhKhanh.Mobile.Services;

public class ApiService
{
    private readonly HttpClient _httpClient;

    // LƯU Ý: Nếu chạy trên trình giả lập Android, bạn phải thay "localhost" thành "10.0.2.2"
    // Nếu chạy trên máy thật (Windows/iOS/Android vật lý), hãy dùng IP của máy tính hoặc localhost.
    private const string BaseUrl = "https://localhost:7111/api/POI";

    public ApiService()
    {
        // Cấu hình bỏ qua kiểm tra chứng chỉ SSL (Rất quan trọng khi chạy localhost/dev)
        var handler = new HttpClientHandler();
        handler.ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true;

        _httpClient = new HttpClient(handler);
    }

    /// <summary>
    /// Lấy danh sách 10 quán ăn để hiện lên CollectionView
    /// </summary>
    public async Task<List<PointOfInterest>> GetPOIsAsync()
    {
        try
        {
            var response = await _httpClient.GetFromJsonAsync<List<PointOfInterest>>(BaseUrl);
            return response ?? new List<PointOfInterest>();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"---> Lỗi lấy danh sách API: {ex.Message}");
            return new List<PointOfInterest>();
        }
    }

    /// <summary>
    /// Lấy bài thuyết minh chi tiết theo ngôn ngữ (Tính năng dịch tự động)
    /// </summary>
    /// <param name="id">ID của quán ốc</param>
    /// <param name="lang">Mã ngôn ngữ (vi, en, fr, jp...)</param>
    public async Task<POIDetail> GetPOIDetailAsync(int id, string lang)
    {
        try
        {
            // Đường dẫn gọi đến hàm GetPOI(id, lang) trong POIController
            string url = $"{BaseUrl}/{id}?lang={lang}";

            var response = await _httpClient.GetFromJsonAsync<POIDetail>(url);
            return response;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"---> Lỗi lấy thuyết minh ({lang}): {ex.Message}");
            return null;
        }
    }
}