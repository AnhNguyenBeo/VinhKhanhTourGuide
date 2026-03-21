using Microsoft.EntityFrameworkCore;
using VinhKhanh.Shared.Models;

namespace VinhKhanh.API.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<PointOfInterest> PointsOfInterest { get; set; }
        public DbSet<POIDetail> POIDetails { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // 1. Cấu hình độ chính xác cho tọa độ
            modelBuilder.Entity<PointOfInterest>(entity => {
                entity.Property(e => e.Latitude).HasPrecision(12, 9);
                entity.Property(e => e.Longitude).HasPrecision(12, 9);
            });

            // 2. Nạp dữ liệu mẫu cho 10 địa điểm (Chỉ dùng 1 lệnh HasData duy nhất ở đây)
            modelBuilder.Entity<PointOfInterest>().HasData(
                new PointOfInterest { Id = 1, Name = "Ốc Oanh", Latitude = 10.759530m, Longitude = 106.705780m, Radius = 30, Priority = 1, ImageUrl = "https://vcdn1-dulich.vnecdn.net/2022/06/03/Pho-am-thuc-Vinh-Khanh-4-1654247545.jpg" },
                new PointOfInterest { Id = 2, Name = "Ốc Vũ", Latitude = 10.759200m, Longitude = 106.705900m, Radius = 30, Priority = 2, ImageUrl = "https://statics.vinpearl.com/quan-oc-quan-4-4_1631526431.jpg" },
                new PointOfInterest { Id = 3, Name = "Sủi Cảo Đại Nương", Latitude = 10.758800m, Longitude = 106.706300m, Radius = 30, Priority = 3, ImageUrl = "https://Riviu.vn/images/300/600/159255744883901.jpg" },
                new PointOfInterest { Id = 4, Name = "Lẩu Bò Khu Nhà Cháy", Latitude = 10.758400m, Longitude = 106.706700m, Radius = 40, Priority = 4, ImageUrl = "https://images.foody.vn/res/g1/4214/prof/s640x400/foody-mobile-lau-bo-khu-nha-chay-q-962-635836262451006509.jpg" },
                new PointOfInterest { Id = 5, Name = "Bánh Tráng Kẹp Dì Hoa", Latitude = 10.758000m, Longitude = 106.707100m, Radius = 25, Priority = 5, ImageUrl = "https://danangtourist.vn/wp-content/uploads/2020/07/banh-trang-kep-di-hoa.jpg" },
                new PointOfInterest { Id = 6, Name = "Sushi Ko", Latitude = 10.757600m, Longitude = 106.707500m, Radius = 30, Priority = 6, ImageUrl = "https://images.foody.vn/res/g21/200679/prof/s640x400/foody-mobile-sushi-ko-jpg-291-636236209589718428.jpg" },
                new PointOfInterest { Id = 7, Name = "Phá Lấu Cô Thảo", Latitude = 10.757200m, Longitude = 106.707900m, Radius = 25, Priority = 7, ImageUrl = "https://vcdn-dulich.vnecdn.net/2020/07/28/Phalaucothao2-1595908864-1627-1595909241.jpg" },
                new PointOfInterest { Id = 8, Name = "Ốc Thảo", Latitude = 10.756800m, Longitude = 106.708300m, Radius = 30, Priority = 8, ImageUrl = "https://images.foody.vn/res/g1/167/prof/s640x400/foody-mobile-oc-thao-quan-4-jpg-514-635824982635904944.jpg" },
                new PointOfInterest { Id = 9, Name = "Mì Vịt Tiềm Huê Ký", Latitude = 10.756400m, Longitude = 106.708700m, Radius = 35, Priority = 9, ImageUrl = "https://images.foody.vn/res/g1/1400/prof/s640x400/foody-mobile-mi-vit-tiem-hue-ky-q--627-635749767856555543.jpg" },
                new PointOfInterest { Id = 10, Name = "Kem Bơ Đà Lạt", Latitude = 10.756000m, Longitude = 106.709100m, Radius = 20, Priority = 10, ImageUrl = "https://anh.24h.com.vn/upload/2-2020/images/2020-05-18/1589772844-97217215_3030230210356972_1502476901804146688_n-1589771694-width1080height1080.jpg" }
            );

            // 3. Nạp thuyết minh chi tiết cho cả 10 địa điểm (20 bản ghi: 10 Việt, 10 Anh)
            modelBuilder.Entity<POIDetail>().HasData(
                // 1. Ốc Oanh
                new POIDetail { Id = 1, PointOfInterestId = 1, LanguageCode = "vi", Title = "Ốc Oanh", Description = "Quán ốc nổi tiếng nhất phố Vĩnh Khánh với món ốc hương trứng muối huyền thoại." },
                new POIDetail { Id = 2, PointOfInterestId = 1, LanguageCode = "en", Title = "Oc Oanh", Description = "The most famous snail restaurant on Vinh Khanh street, known for salted egg snails." },
                // 2. Ốc Vũ
                new POIDetail { Id = 3, PointOfInterestId = 2, LanguageCode = "vi", Title = "Ốc Vũ", Description = "Ốc Vũ nổi tiếng với các món ốc xào me và nướng mỡ hành đậm đà hương vị." },
                new POIDetail { Id = 4, PointOfInterestId = 2, LanguageCode = "en", Title = "Oc Vu", Description = "Oc Vu is famous for its rich tamarind stir-fry and grilled snails with scallion oil." },
                // 3. Sủi Cảo Đại Nương
                new POIDetail { Id = 5, PointOfInterestId = 3, LanguageCode = "vi", Title = "Sủi Cảo Đại Nương", Description = "Sủi cảo mang hương vị Trung Hoa truyền thống với lớp vỏ mỏng và nhân đầy đặn." },
                new POIDetail { Id = 6, PointOfInterestId = 3, LanguageCode = "en", Title = "Dai Nuong Dumplings", Description = "Traditional Chinese dumplings with thin skin and juicy filling." },
                // 4. Lẩu Bò Khu Nhà Cháy
                new POIDetail { Id = 7, PointOfInterestId = 4, LanguageCode = "vi", Title = "Lẩu Bò Khu Nhà Cháy", Description = "Điểm đến lý tưởng cho nhóm đông với nước lẩu thanh ngọt đặc trưng từ xương bò." },
                new POIDetail { Id = 8, PointOfInterestId = 4, LanguageCode = "en", Title = "Beef Hotpot Area", Description = "An ideal spot for large groups with its sweet and savory beef bone broth." },
                // 5. Bánh Tráng Kẹp Dì Hoa
                new POIDetail { Id = 9, PointOfInterestId = 5, LanguageCode = "vi", Title = "Bánh Tráng Kẹp Dì Hoa", Description = "Món ăn vặt phong cách Đà Nẵng cực kỳ giòn rụm và thơm nức mùi bơ hành." },
                new POIDetail { Id = 10, PointOfInterestId = 5, LanguageCode = "en", Title = "Di Hoa Grilled Rice Paper", Description = "Crispy Da Nang-style snack, fragrant with butter and green onions." },
                // 6. Sushi Ko
                new POIDetail { Id = 11, PointOfInterestId = 6, LanguageCode = "vi", Title = "Sushi Ko", Description = "Thưởng thức các món Nhật tươi ngon với giá cả bình dân ngay tại vỉa hè Quận 4." },
                new POIDetail { Id = 12, PointOfInterestId = 6, LanguageCode = "en", Title = "Sushi Ko", Description = "Enjoy fresh Japanese dishes at affordable prices on the sidewalk of District 4." },
                // 7. Phá Lấu Cô Thảo
                new POIDetail { Id = 13, PointOfInterestId = 7, LanguageCode = "vi", Title = "Phá Lấu Cô Thảo", Description = "Món phá lấu bò đặc sản Quận 4, ăn kèm bánh mì nóng hổi cực kỳ bắt miệng." },
                new POIDetail { Id = 14, PointOfInterestId = 7, LanguageCode = "en", Title = "Co Thao Pha Lau", Description = "District 4's specialty beef offal stew, served with hot and crispy bread." },
                // 8. Ốc Thảo
                new POIDetail { Id = 15, PointOfInterestId = 8, LanguageCode = "vi", Title = "Ốc Thảo", Description = "Không gian rộng rãi với thực đơn hải sản phong phú, tươi sống chế biến tại chỗ." },
                new POIDetail { Id = 16, PointOfInterestId = 8, LanguageCode = "en", Title = "Oc Thao", Description = "Spacious venue with a rich seafood menu, prepared fresh on the spot." },
                // 9. Mì Vịt Tiềm Huê Ký
                new POIDetail { Id = 17, PointOfInterestId = 9, LanguageCode = "vi", Title = "Mì Vịt Tiềm Huê Ký", Description = "Sợi mì dai cùng đùi vịt chiên giòn rụm trong nước dùng thảo mộc thơm lừng." },
                new POIDetail { Id = 18, PointOfInterestId = 9, LanguageCode = "en", Title = "Hue Ky Duck Noodle", Description = "Chewy noodles and crispy fried duck leg in a fragrant herbal broth." },
                // 10. Kem Bơ Đà Lạt
                new POIDetail { Id = 19, PointOfInterestId = 10, LanguageCode = "vi", Title = "Kem Bơ Đà Lạt", Description = "Sự kết hợp hoàn hảo giữa bơ sáp béo ngậy và kem dừa mát lạnh cho món tráng miệng." },
                new POIDetail { Id = 20, PointOfInterestId = 10, LanguageCode = "en", Title = "Avocado Ice Cream", Description = "A perfect mix of creamy avocado and chilled coconut ice cream for dessert." }
            );
        }
    }
}