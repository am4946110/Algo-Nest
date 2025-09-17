using AlgoNest.Migrations.sitemapMigrations;
using AlgoNest.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AlgoNest.Controllers
{
    [ActivityLog]
    [Authorize(Roles = "Administrators")]
    public class ReactionsController : Controller
    {
        private readonly AlgoNestDB _context;
        private readonly Sitemap _sitemap;
        private readonly GeoLocationService _geoService;
        private readonly ICustomKeyManager _keyManager;

        public ReactionsController(ICustomKeyManager keyManager,Sitemap sitemap, GeoLocationService geoService, AlgoNestDB context)
        {
            _context = context;
            _geoService = geoService;
            _sitemap = sitemap;
            _keyManager = keyManager;
        }
      
        public async Task<IActionResult> VisitorsCount()
        {
            var total = await _sitemap.Visits.CountAsync();
            var today = await _sitemap.Visits.CountAsync(v => v.VisitTime.Date == DateTime.Now.Date);
            ViewBag.Total = total;
            ViewBag.Today = today;
            return View();
        }

        // GET: Reactions
        public async Task<IActionResult> Index()
        {
            var algoNestDB = await _context.Reaction.Include(r => r.Post).Include(r => r.User).ToArrayAsync();

            var key = algoNestDB.Select(r => 
            {
                r.Id = _keyManager.Protect(r.ReactionId.ToString());

                return r;
            }).ToList();

            return View(key);
        }

        // GET: Reactions/Details/5
        public async Task<IActionResult> Details(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return NotFound();
            }

            try
            {
                var key = Guid.Parse(_keyManager.Unprotect(id));

                var reaction = await _context.Reaction
                        .Include(r => r.Post)
                        .Include(r => r.User)
                        .FirstOrDefaultAsync(m => m.ReactionId == key);

                if (reaction == null)
                {
                    return NotFound();
                }

                ViewData["EncryptedId"] = _keyManager.Protect(reaction.ReactionId.ToString());

                return View(reaction);
            }
            catch (Exception)
            {
                return RedirectToAction("Error", "Home");

            }
        }

        // GET: Reactions/Create
        public IActionResult Create()
        {
            ViewData["PostId"] = new SelectList(_context.Post, "PostId", "Title");
            ViewData["UserId"] = new SelectList(_context.User, "UserId", "Username");
            return View();
        }

        // POST: Reactions/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ReactionId,PostId,UserId,Type,CreatedAt")] Reaction reaction)
        {
            if (ModelState.IsValid)
            {
                reaction.ReactionId = Guid.NewGuid();
                _context.Add(reaction);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["PostId"] = new SelectList(_context.Post, "PostId", "Title", reaction.PostId);
            ViewData["UserId"] = new SelectList(_context.User, "UserId", "Username", reaction.UserId);
            return View(reaction);
        }

        // GET: Reactions/Edit/5
        public async Task<IActionResult> Edit(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return BadRequest("Invalid request.");
            }


            try
            {
                var key = Guid.Parse(_keyManager.Unprotect(id));

                var reaction = await _context.Reaction.FindAsync(key);

                if (reaction == null)
                {
                    return NotFound();
                }

                ViewData["EncryptedId"] = id;

                ViewData["PostId"] = new SelectList(_context.Post, "PostId", "Title", reaction.PostId);

                ViewData["UserId"] = new SelectList(_context.User, "UserId", "Username", reaction.UserId);

                return View(reaction);
            }
            catch (Exception)
            {
                return RedirectToAction("Error", "Home");

            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, [Bind("ReactionId,PostId,UserId,Type,CreatedAt")] Reaction reaction)
        {
            if (string.IsNullOrEmpty(id))
            {
                return BadRequest("Invalid request.");

            }

            if (!ModelState.IsValid)
            {
                try
                {
                    _context.Update(reaction);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ReactionExists(reaction.ReactionId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
            }
            ViewData["PostId"] = new SelectList(_context.Post, "PostId", "Title", reaction.PostId);
            ViewData["UserId"] = new SelectList(_context.User, "UserId", "Username", reaction.UserId);
            return View(reaction);
        }

        // GET: Reactions/Delete/5
        public async Task<IActionResult> Delete(string id)
        {
            if (string.IsNullOrEmpty(id)) return NotFound();

            try
            {
                var key = Guid.Parse(_keyManager.Unprotect(id));

                var reaction = await _context.Reaction
                    .Include(r => r.Post)
                    .Include(r => r.User)
                    .FirstOrDefaultAsync(m => m.ReactionId == key);

                if (reaction == null)
                {
                    return NotFound();
                }

                return View(reaction);
            }
            catch (Exception)
            {
                return RedirectToAction("Error", "Home");

            }
        }

        // POST: Reactions/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            try
            {
                var key = Guid.Parse(_keyManager.Unprotect(id));

                var reaction = await _context.Reaction.FindAsync(key);

                if (reaction != null)
                {
                    _context.Reaction.Remove(reaction);

                    await _context.SaveChangesAsync();
                }


                return RedirectToAction(nameof(Index));
            }
            catch (Exception)
            {
                return RedirectToAction("Error", "Home");

            }
        }

        private bool ReactionExists(Guid id)
        {
            return _context.Reaction.Any(e => e.ReactionId == id);
        }
    }
}
