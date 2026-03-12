using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using omar_engine.Models;
using omar_engine.ViewModels;

namespace omar_engine.Controllers
{
    [Authorize]
    public class JeuxController : Controller
    {
        private readonly AppDbContext _context;

        public JeuxController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Jeux
        public async Task<IActionResult> Index(string? genre, int? studioId, int? minMetacritic, int? maxMetacritic, 
            DateTime? dateFrom, DateTime? dateTo, string? searchTerm)
        {
            var query = _context.Jeux.Include(j => j.Studio).AsQueryable();

            // Apply filters
            if (!string.IsNullOrEmpty(genre))
            {
                query = query.Where(j => j.Genre.Contains(genre));
            }

            if (studioId.HasValue)
            {
                query = query.Where(j => j.StudioId == studioId.Value);
            }

            if (minMetacritic.HasValue)
            {
                query = query.Where(j => j.NoteMetacritic >= minMetacritic.Value);
            }

            if (maxMetacritic.HasValue)
            {
                query = query.Where(j => j.NoteMetacritic <= maxMetacritic.Value);
            }

            if (dateFrom.HasValue)
            {
                query = query.Where(j => j.DateSortie >= dateFrom.Value);
            }

            if (dateTo.HasValue)
            {
                query = query.Where(j => j.DateSortie <= dateTo.Value);
            }

            if (!string.IsNullOrEmpty(searchTerm))
            {
                query = query.Where(j => j.Titre.Contains(searchTerm) || 
                                         j.Genre.Contains(searchTerm) ||
                                         j.Studio.Nom.Contains(searchTerm));
            }

            var jeux = await query.OrderBy(j => j.Titre).ToListAsync();
            var studios = await _context.Studios.OrderBy(s => s.Nom).ToListAsync();
            var genres = await _context.Jeux.Select(j => j.Genre).Distinct().OrderBy(g => g).ToListAsync();

            var viewModel = new JeuFilterViewModel
            {
                Genre = genre,
                StudioId = studioId,
                MinMetacritic = minMetacritic,
                MaxMetacritic = maxMetacritic,
                DateFrom = dateFrom,
                DateTo = dateTo,
                SearchTerm = searchTerm,
                Jeux = jeux,
                Studios = studios
            };

            ViewBag.Genres = genres;
            return View(viewModel);
        }

        // GET: Jeux/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var jeu = await _context.Jeux
                .Include(j => j.Studio)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (jeu == null) return NotFound();

            return View(jeu);
        }

        // GET: Jeux/Create
        public async Task<IActionResult> Create()
        {
            var studios = await _context.Studios.ToListAsync();
            var viewModel = new JeuFormViewModel
            {
                Studios = studios.Select(s => new SelectListItem
                {
                    Value = s.Id.ToString(),
                    Text = s.Nom
                })
            };
            return View(viewModel);
        }

        // POST: Jeux/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(JeuFormViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                var jeu = viewModel.ToEntity();
                _context.Add(jeu);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            // Reload studios if validation fails
            var studios = await _context.Studios.ToListAsync();
            viewModel.Studios = studios.Select(s => new SelectListItem
            {
                Value = s.Id.ToString(),
                Text = s.Nom,
                Selected = s.Id == viewModel.StudioId
            });
            return View(viewModel);
        }

        // GET: Jeux/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var jeu = await _context.Jeux.FindAsync(id);
            if (jeu == null) return NotFound();

            var studios = await _context.Studios.ToListAsync();
            var viewModel = JeuFormViewModel.FromEntity(jeu, studios);
            return View(viewModel);
        }

        // POST: Jeux/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, JeuFormViewModel viewModel)
        {
            if (id != viewModel.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    var jeu = await _context.Jeux.FindAsync(id);
                    if (jeu == null) return NotFound();

                    // Update properties
                    jeu.Titre = viewModel.Titre;
                    jeu.Genre = viewModel.Genre;
                    jeu.NoteMetacritic = viewModel.NoteMetacritic;
                    jeu.DateSortie = viewModel.DateSortie;
                    jeu.StudioId = viewModel.StudioId;

                    _context.Update(jeu);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!JeuExists(viewModel.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }

            // Reload studios if validation fails
            var studios = await _context.Studios.ToListAsync();
            viewModel.Studios = studios.Select(s => new SelectListItem
            {
                Value = s.Id.ToString(),
                Text = s.Nom,
                Selected = s.Id == viewModel.StudioId
            });
            return View(viewModel);
        }

        // GET: Jeux/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var jeu = await _context.Jeux
                .Include(j => j.Studio)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (jeu == null) return NotFound();

            return View(jeu);
        }

        // POST: Jeux/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var jeu = await _context.Jeux.FindAsync(id);
            if (jeu != null)
            {
                _context.Jeux.Remove(jeu);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool JeuExists(int id)
        {
            return _context.Jeux.Any(e => e.Id == id);
        }
    }
}