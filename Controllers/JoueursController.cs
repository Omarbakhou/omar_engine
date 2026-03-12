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
    public class JoueursController : Controller
    {
        private readonly AppDbContext _context;

        public JoueursController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Joueurs
        public async Task<IActionResult> Index(int? minLevel, int? maxLevel, string? searchTerm, bool? hasGames)
        {
            var query = _context.Joueurs.AsQueryable();

            // Apply filters
            if (minLevel.HasValue)
            {
                query = query.Where(j => j.Niveau >= minLevel.Value);
            }

            if (maxLevel.HasValue)
            {
                query = query.Where(j => j.Niveau <= maxLevel.Value);
            }

            if (!string.IsNullOrEmpty(searchTerm))
            {
                query = query.Where(j => j.Pseudo.Contains(searchTerm));
            }

            if (hasGames.HasValue)
            {
                if (hasGames.Value)
                {
                    query = query.Where(j => j.JoueurJeux.Any());
                }
                else
                {
                    query = query.Where(j => !j.JoueurJeux.Any());
                }
            }

            var joueurs = await query
                .Include(j => j.JoueurJeux)
                .OrderBy(j => j.Pseudo)
                .ToListAsync();

            var viewModel = new JoueurFilterViewModel
            {
                MinLevel = minLevel,
                MaxLevel = maxLevel,
                SearchTerm = searchTerm,
                HasGames = hasGames,
                Joueurs = joueurs
            };

            return View(viewModel);
        }

        // GET: Joueurs/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var joueur = await _context.Joueurs
                .Include(j => j.JoueurJeux)
                    .ThenInclude(jj => jj.Jeu)
                        .ThenInclude(j => j.Studio)
                .FirstOrDefaultAsync(m => m.Id == id);
            
            if (joueur == null)
            {
                return NotFound();
            }

            // Get all available games that the player doesn't own
            var ownedGameIds = joueur.JoueurJeux.Select(jj => jj.JeuId).ToList();
            var availableGames = await _context.Jeux
                .Include(j => j.Studio)
                .Where(j => !ownedGameIds.Contains(j.Id))
                .OrderBy(j => j.Titre)
                .ToListAsync();

            ViewBag.AvailableGames = availableGames;
            return View(joueur);
        }

        // GET: Joueurs/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Joueurs/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Pseudo,Niveau")] Joueurs joueurs)
        {
            if (ModelState.IsValid)
            {
                _context.Add(joueurs);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(joueurs);
        }

        // GET: Joueurs/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var joueurs = await _context.Joueurs.FindAsync(id);
            if (joueurs == null)
            {
                return NotFound();
            }
            return View(joueurs);
        }

        // POST: Joueurs/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Pseudo,Niveau")] Joueurs joueurs)
        {
            if (id != joueurs.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(joueurs);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!JoueursExists(joueurs.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(joueurs);
        }

        // GET: Joueurs/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var joueurs = await _context.Joueurs
                .FirstOrDefaultAsync(m => m.Id == id);
            if (joueurs == null)
            {
                return NotFound();
            }

            return View(joueurs);
        }

        // POST: Joueurs/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var joueurs = await _context.Joueurs.FindAsync(id);
            if (joueurs != null)
            {
                _context.Joueurs.Remove(joueurs);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // POST: Joueurs/AddGame
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddGame(int joueurId, int jeuId)
        {
            // Check if association already exists
            var existingAssociation = await _context.JoueurJeux
                .FirstOrDefaultAsync(jj => jj.JoueurId == joueurId && jj.JeuId == jeuId);

            if (existingAssociation == null)
            {
                var joueurJeu = new JoueurJeu
                {
                    JoueurId = joueurId,
                    JeuId = jeuId,
                    DateAchat = DateTime.Now
                };

                _context.JoueurJeux.Add(joueurJeu);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Details), new { id = joueurId });
        }

        // POST: Joueurs/RemoveGame
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RemoveGame(int joueurId, int jeuId)
        {
            var association = await _context.JoueurJeux
                .FirstOrDefaultAsync(jj => jj.JoueurId == joueurId && jj.JeuId == jeuId);

            if (association != null)
            {
                _context.JoueurJeux.Remove(association);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Details), new { id = joueurId });
        }

        private bool JoueursExists(int id)
        {
            return _context.Joueurs.Any(e => e.Id == id);
        }
    }
}
