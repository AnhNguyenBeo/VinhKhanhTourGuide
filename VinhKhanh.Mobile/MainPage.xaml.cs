using System.Globalization;
using VinhKhanh.Mobile.Services;
using VinhKhanh.Shared.Models;

namespace VinhKhanh.Mobile;

public partial class MainPage : ContentPage
{
    private readonly ApiService _apiService = new();
    private List<PointOfInterest> _pois = new();
    private List<int> _readPoiIds = new();
    private bool _isTracking = false;

    public MainPage()
    {
        InitializeComponent();
    }

    private async void OnStartTrackingClicked(object sender, EventArgs e)
    {
        if (_isTracking)
        {
            _isTracking = false;
            StartBtn.Text = "BẮT ĐẦU THUYẾT MINH";
            StatusLabel.Text = "Trạng thái: Đã dừng.";
            return;
        }

        PermissionStatus status = await Permissions.RequestAsync<Permissions.LocationWhenInUse>();
        if (status != PermissionStatus.Granted)
        {
            await DisplayAlert("Lỗi", "Cần cấp quyền vị trí để hoạt động.", "OK");
            return;
        }

        StatusLabel.Text = "Đang tải dữ liệu...";
        _pois = await _apiService.GetPOIsAsync();

        if (_pois == null || _pois.Count == 0)
        {
            await DisplayAlert("Lỗi", "Không thể kết nối API.", "Đóng");
            return;
        }

        POIListView.ItemsSource = _pois;
        _isTracking = true;
        _readPoiIds.Clear();
        StartBtn.Text = "ĐANG THEO DÕI...";
        StatusLabel.Text = $"Đã tìm thấy {_pois.Count} địa điểm.";

        while (_isTracking)
        {
            await CheckLocationAndSpeak();
            await Task.Delay(5000);
        }
    }

    private async Task CheckLocationAndSpeak()
    {
        try
        {
            var location = await Geolocation.Default.GetLocationAsync(new GeolocationRequest(GeolocationAccuracy.Medium, TimeSpan.FromSeconds(10)));
            if (location != null)
            {
                foreach (var poi in _pois)
                {
                    double distance = location.CalculateDistance((double)poi.Latitude, (double)poi.Longitude, DistanceUnits.Kilometers) * 1000;

                    if (distance <= poi.Radius && !_readPoiIds.Contains(poi.Id))
                    {
                        await PlayAutoDescription(poi);
                    }
                }
            }
        }
        catch (Exception ex) { System.Diagnostics.Debug.WriteLine(ex.Message); }
    }

    private async Task PlayAutoDescription(PointOfInterest poi)
    {
        // 1. Lấy mã ngôn ngữ máy khách (ví dụ: en, fr, jp...)
        string systemLang = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;

        // 2. Gọi API để lấy bài thuyết minh (API sẽ tự dịch nếu máy chưa có)
        var detail = await _apiService.GetPOIDetailAsync(poi.Id, systemLang);

        if (detail != null)
        {
            // 3. Tìm giọng đọc phù hợp
            var locales = await TextToSpeech.Default.GetLocalesAsync();
            var matchedLocale = locales.FirstOrDefault(l => l.Language.StartsWith(systemLang, StringComparison.OrdinalIgnoreCase));

            await TextToSpeech.Default.SpeakAsync(detail.Description, new SpeechOptions { Locale = matchedLocale });

            _readPoiIds.Add(poi.Id);
        }
    }

    // Sự kiện khi nhấn vào một quán trong danh sách để xem chi tiết
    private async void OnPOISelected(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is PointOfInterest selectedPOI)
        {
            // Mở trang chi tiết (Nhớ tạo file DetailPage.xaml trước nhé)
            // await Navigation.PushAsync(new DetailPage(selectedPOI));

            ((CollectionView)sender).SelectedItem = null;
        }
    }
}