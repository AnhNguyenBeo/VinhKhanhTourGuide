using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VinhKhanh.API.Data;
using VinhKhanh.Shared.Models;

namespace VinhKhanh.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class POIController : ControllerBase
    {
        private readonly AppDbContext _context;

        public POIController(AppDbContext context)
        {
            _context = context;
        }

        // 1. Lấy danh sách 
        [HttpGet]
        public async Task<ActionResult<IEnumerable<PointOfInterest>>> GetPOIs()
        {
            // Thêm .Include(p => p.Details) để lấy cả bài thuyết minh
            return await _context.PointsOfInterest
                .Include(p => p.Details)
                .OrderBy(p => p.Priority)
                .ToListAsync();
        }

        // 2. Lấy chi tiết & Tự động dịch thuật
        [HttpGet("{id}")]
        public async Task<IActionResult> GetPOI(int id, [FromQuery] string lang = "vi")
        {
            var poi = await _context.PointsOfInterest
                .Include(p => p.Details)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (poi == null) return NotFound();

            var detail = poi.Details.FirstOrDefault(d => d.LanguageCode.ToLower() == lang.ToLower());

            if (detail == null)
            {
                var original = poi.Details.FirstOrDefault(d => d.LanguageCode == "vi")
                               ?? poi.Details.FirstOrDefault();

                if (original != null)
                {
                    // Chỗ này gọi hàm MockTranslateAI bên dưới
                    string translatedDesc = await MockTranslateAI(original.Description, lang);

                    detail = new POIDetail
                    {
                        PointOfInterestId = id,
                        LanguageCode = lang,
                        Title = poi.Name,
                        Description = translatedDesc
                    };

                    _context.POIDetails.Add(detail);
                    await _context.SaveChangesAsync();
                }
            }

            return Ok(detail);
        }

        // --- HÀM DỊCH THUẬT (Phải nằm trong Class) ---
        private async Task<string> MockTranslateAI(string text, string targetLang)
        {
            await Task.Delay(500);
            return $"[AI Translated to {targetLang.ToUpper()}]: " + text;
        }

        // 3. Các hàm quản lý cho Web Admin
        [HttpPost]
        public async Task<ActionResult<PointOfInterest>> PostPOI(PointOfInterest poi)
        {
            _context.PointsOfInterest.Add(poi);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetPOIs), new { id = poi.Id }, poi);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePOI(int id)
        {
            var poi = await _context.PointsOfInterest.FindAsync(id);
            if (poi == null) return NotFound();
            _context.PointsOfInterest.Remove(poi);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    } // Kết thúc Class
} // Kết thúc Namespace