using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using VinhKhanh.API.Data;
using VinhKhanh.Shared.Models;

namespace VinhKhanh.API.Pages
{
    public class EditModel : PageModel
    {
        private readonly AppDbContext _context;
        public EditModel(AppDbContext context) => _context = context;

        [BindProperty] public PointOfInterest POI { get; set; } = new();
        [BindProperty] public string DescVi { get; set; } = "";
        [BindProperty] public string DescEn { get; set; } = "";

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id.HasValue)
            {
                POI = await _context.PointsOfInterest.Include(p => p.Details).FirstOrDefaultAsync(m => m.Id == id) ?? new();
                DescVi = POI.Details.FirstOrDefault(d => d.LanguageCode == "vi")?.Description ?? "";
                DescEn = POI.Details.FirstOrDefault(d => d.LanguageCode == "en")?.Description ?? "";
            }
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (POI.Id == 0) _context.PointsOfInterest.Add(POI);
            else _context.Attach(POI).State = EntityState.Modified;

            await _context.SaveChangesAsync();

            // Cập nhật thuyết minh
            await UpdateLang(POI.Id, "vi", DescVi);
            await UpdateLang(POI.Id, "en", DescEn);

            return RedirectToPage("./Index"); // Quay về trang danh sách
        }

        private async Task UpdateLang(int poiId, string code, string desc)
        {
            var detail = await _context.POIDetails.FirstOrDefaultAsync(d => d.PointOfInterestId == poiId && d.LanguageCode == code);
            if (detail == null) _context.POIDetails.Add(new POIDetail { PointOfInterestId = poiId, LanguageCode = code, Description = desc, Title = POI.Name });
            else detail.Description = desc;
            await _context.SaveChangesAsync();
        }
    }
}