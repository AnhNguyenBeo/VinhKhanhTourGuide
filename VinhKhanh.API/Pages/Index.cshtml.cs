using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using VinhKhanh.API.Data;
using VinhKhanh.Shared.Models;

namespace VinhKhanh.API.Pages
{
    public class IndexModel : PageModel
    {
        private readonly AppDbContext _context;
        public List<PointOfInterest> POIs { get; set; }

        public IndexModel(AppDbContext context) => _context = context;

        public async Task OnGetAsync()
        {
            POIs = await _context.PointsOfInterest.ToListAsync();
        }

        public async Task<IActionResult> OnPostDeleteAsync(int id)
        {
            var poi = await _context.PointsOfInterest.FindAsync(id);
            if (poi != null)
            {
                _context.PointsOfInterest.Remove(poi);
                await _context.SaveChangesAsync();
            }
            return RedirectToPage();
        }
    }
}