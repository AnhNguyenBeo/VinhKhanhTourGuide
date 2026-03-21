using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace VinhKhanh.API.Migrations
{
    /// <inheritdoc />
    public partial class InitialPro : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PointsOfInterest",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Latitude = table.Column<decimal>(type: "decimal(12,9)", precision: 12, scale: 9, nullable: false),
                    Longitude = table.Column<decimal>(type: "decimal(12,9)", precision: 12, scale: 9, nullable: false),
                    Radius = table.Column<double>(type: "float", nullable: false),
                    Priority = table.Column<int>(type: "int", nullable: false),
                    ImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PointsOfInterest", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "POIDetails",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PointOfInterestId = table.Column<int>(type: "int", nullable: false),
                    LanguageCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AudioUrl = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_POIDetails", x => x.Id);
                    table.ForeignKey(
                        name: "FK_POIDetails_PointsOfInterest_PointOfInterestId",
                        column: x => x.PointOfInterestId,
                        principalTable: "PointsOfInterest",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "PointsOfInterest",
                columns: new[] { "Id", "ImageUrl", "Latitude", "Longitude", "Name", "Priority", "Radius" },
                values: new object[,]
                {
                    { 1, "https://vcdn1-dulich.vnecdn.net/2022/06/03/Pho-am-thuc-Vinh-Khanh-4-1654247545.jpg", 10.759530m, 106.705780m, "Ốc Oanh", 1, 30.0 },
                    { 2, "https://statics.vinpearl.com/quan-oc-quan-4-4_1631526431.jpg", 10.759200m, 106.705900m, "Ốc Vũ", 2, 30.0 },
                    { 3, "https://Riviu.vn/images/300/600/159255744883901.jpg", 10.758800m, 106.706300m, "Sủi Cảo Đại Nương", 3, 30.0 },
                    { 4, "https://images.foody.vn/res/g1/4214/prof/s640x400/foody-mobile-lau-bo-khu-nha-chay-q-962-635836262451006509.jpg", 10.758400m, 106.706700m, "Lẩu Bò Khu Nhà Cháy", 4, 40.0 },
                    { 5, "https://danangtourist.vn/wp-content/uploads/2020/07/banh-trang-kep-di-hoa.jpg", 10.758000m, 106.707100m, "Bánh Tráng Kẹp Dì Hoa", 5, 25.0 },
                    { 6, "https://images.foody.vn/res/g21/200679/prof/s640x400/foody-mobile-sushi-ko-jpg-291-636236209589718428.jpg", 10.757600m, 106.707500m, "Sushi Ko", 6, 30.0 },
                    { 7, "https://vcdn-dulich.vnecdn.net/2020/07/28/Phalaucothao2-1595908864-1627-1595909241.jpg", 10.757200m, 106.707900m, "Phá Lấu Cô Thảo", 7, 25.0 },
                    { 8, "https://images.foody.vn/res/g1/167/prof/s640x400/foody-mobile-oc-thao-quan-4-jpg-514-635824982635904944.jpg", 10.756800m, 106.708300m, "Ốc Thảo", 8, 30.0 },
                    { 9, "https://images.foody.vn/res/g1/1400/prof/s640x400/foody-mobile-mi-vit-tiem-hue-ky-q--627-635749767856555543.jpg", 10.756400m, 106.708700m, "Mì Vịt Tiềm Huê Ký", 9, 35.0 },
                    { 10, "https://anh.24h.com.vn/upload/2-2020/images/2020-05-18/1589772844-97217215_3030230210356972_1502476901804146688_n-1589771694-width1080height1080.jpg", 10.756000m, 106.709100m, "Kem Bơ Đà Lạt", 10, 20.0 }
                });

            migrationBuilder.InsertData(
                table: "POIDetails",
                columns: new[] { "Id", "AudioUrl", "Description", "LanguageCode", "PointOfInterestId", "Title" },
                values: new object[,]
                {
                    { 1, null, "Quán ốc nổi tiếng nhất phố Vĩnh Khánh với món ốc hương trứng muối huyền thoại.", "vi", 1, "Ốc Oanh" },
                    { 2, null, "The most famous snail restaurant on Vinh Khanh street, known for salted egg snails.", "en", 1, "Oc Oanh" },
                    { 3, null, "Ốc Vũ nổi tiếng với các món ốc xào me và nướng mỡ hành đậm đà hương vị.", "vi", 2, "Ốc Vũ" },
                    { 4, null, "Oc Vu is famous for its rich tamarind stir-fry and grilled snails with scallion oil.", "en", 2, "Oc Vu" },
                    { 5, null, "Sủi cảo mang hương vị Trung Hoa truyền thống với lớp vỏ mỏng và nhân đầy đặn.", "vi", 3, "Sủi Cảo Đại Nương" },
                    { 6, null, "Traditional Chinese dumplings with thin skin and juicy filling.", "en", 3, "Dai Nuong Dumplings" },
                    { 7, null, "Điểm đến lý tưởng cho nhóm đông với nước lẩu thanh ngọt đặc trưng từ xương bò.", "vi", 4, "Lẩu Bò Khu Nhà Cháy" },
                    { 8, null, "An ideal spot for large groups with its sweet and savory beef bone broth.", "en", 4, "Beef Hotpot Area" },
                    { 9, null, "Món ăn vặt phong cách Đà Nẵng cực kỳ giòn rụm và thơm nức mùi bơ hành.", "vi", 5, "Bánh Tráng Kẹp Dì Hoa" },
                    { 10, null, "Crispy Da Nang-style snack, fragrant with butter and green onions.", "en", 5, "Di Hoa Grilled Rice Paper" },
                    { 11, null, "Thưởng thức các món Nhật tươi ngon với giá cả bình dân ngay tại vỉa hè Quận 4.", "vi", 6, "Sushi Ko" },
                    { 12, null, "Enjoy fresh Japanese dishes at affordable prices on the sidewalk of District 4.", "en", 6, "Sushi Ko" },
                    { 13, null, "Món phá lấu bò đặc sản Quận 4, ăn kèm bánh mì nóng hổi cực kỳ bắt miệng.", "vi", 7, "Phá Lấu Cô Thảo" },
                    { 14, null, "District 4's specialty beef offal stew, served with hot and crispy bread.", "en", 7, "Co Thao Pha Lau" },
                    { 15, null, "Không gian rộng rãi với thực đơn hải sản phong phú, tươi sống chế biến tại chỗ.", "vi", 8, "Ốc Thảo" },
                    { 16, null, "Spacious venue with a rich seafood menu, prepared fresh on the spot.", "en", 8, "Oc Thao" },
                    { 17, null, "Sợi mì dai cùng đùi vịt chiên giòn rụm trong nước dùng thảo mộc thơm lừng.", "vi", 9, "Mì Vịt Tiềm Huê Ký" },
                    { 18, null, "Chewy noodles and crispy fried duck leg in a fragrant herbal broth.", "en", 9, "Hue Ky Duck Noodle" },
                    { 19, null, "Sự kết hợp hoàn hảo giữa bơ sáp béo ngậy và kem dừa mát lạnh cho món tráng miệng.", "vi", 10, "Kem Bơ Đà Lạt" },
                    { 20, null, "A perfect mix of creamy avocado and chilled coconut ice cream for dessert.", "en", 10, "Avocado Ice Cream" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_POIDetails_PointOfInterestId",
                table: "POIDetails",
                column: "PointOfInterestId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "POIDetails");

            migrationBuilder.DropTable(
                name: "PointsOfInterest");
        }
    }
}
