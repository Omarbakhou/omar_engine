using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using omar_engine.Models;

namespace omar_engine.Controllers
{
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly AppDbContext _context;

        public DashboardController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Dashboard
        public IActionResult Index()
        {
            return View();
        }

        // GET: Dashboard/GetGamesPerStudio
        // Returns JSON data for Chart.js
        [HttpGet]
        public async Task<IActionResult> GetGamesPerStudio()
        {
            var data = await _context.Studios
                .Select(s => new
                {
                    Studio = s.Nom,
                    NombreJeux = s.Jeux.Count()
                })
                .OrderByDescending(x => x.NombreJeux)
                .ToListAsync();

            return Json(data);
        }
    }
}

