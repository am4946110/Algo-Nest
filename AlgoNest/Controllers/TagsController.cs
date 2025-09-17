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
    public class TagsController : Controller
    {
        private readonly AlgoNestDB _context;
        private readonly Sitemap _sitemap;
        private readonly GeoLocationService _geoService;
        private readonly ICustomKeyManager _keyManager;

        public TagsController(ICustomKeyManager keyManager, Sitemap sitemap, GeoLocationService geoService, AlgoNestDB contextt)
        {
            _context = contextt;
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

        // GET: Tags
        public async Task<IActionResult> Index()
        {
            var tag = await _context.Tag.ToListAsync();

            var key = tag.Select(t =>
            {
                t.Id = _keyManager.Protect(t.TagId.ToString());

                return t;
   
            }).ToList();

            return View(key);
        }

        // GET: Tags/Details/5
        public async Task<IActionResult> Details(string id)
        {
            if (string.IsNullOrEmpty(id))
                return NotFound();
            try
            {
                var key = Guid.Parse(_keyManager.Unprotect(id));

                var tag = await _context.Tag
                    .FirstOrDefaultAsync(m => m.TagId == key);
                if (tag == null)
                {
                    return NotFound();
                }

                ViewData["EncryptedId"] = _keyManager.Protect(tag.TagId.ToString());

                return View(tag);
            }
            catch (Exception)
            {
                return RedirectToAction("Error", "Home");

            }
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("TagId,Name,Slug")] Tag tag)
        {
            if (!ModelState.IsValid)
            {
                tag.TagId = Guid.NewGuid();
                _context.Add(tag);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(tag);
        }

        // GET: Tags/Edit/5
        public async Task<IActionResult> Edit(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return BadRequest("Invalid request.");
            }

            try
            {
                var key = Guid.Parse(_keyManager.Unprotect(id));

                var tag = await _context.Tag.FindAsync(key);
                
                if (tag == null)
                {
                    return NotFound();
                }

                ViewData["EncryptedId"] = id;

                return View(tag);
            }
            catch (Exception)
            {
                return RedirectToAction("Error", "Home");

            }
        }

        // POST: Tags/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, [Bind("TagId,Name,Slug")] Tag tag)
        {
            if (string.IsNullOrEmpty(id))
            {
                return BadRequest("Invalid request.");

            }

            if (!ModelState.IsValid)
            {
                try
                {
                    _context.Update(tag);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TagExists(tag.TagId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
            }
            return View(tag);
        }

        // GET: Tags/Delete/5
        public async Task<IActionResult> Delete(string id)
        {
            if (string.IsNullOrEmpty(id)) return NotFound();

            try
            {
                var key = Guid.Parse(_keyManager.Unprotect(id));

                var tag = await _context.Tag
                       .FirstOrDefaultAsync(m => m.TagId == key);
               
                if (tag == null)
                {
                    return NotFound();
                }

                return View(tag);
            }
            catch (Exception)
            {
                return RedirectToAction("Error", "Home");

            }
        }

        // POST: Tags/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            try
            {
                var key = Guid.Parse(_keyManager.Unprotect(id));

                var tag = await _context.Tag.FindAsync(id);

                if (tag != null)
                {
                    _context.Tag.Remove(tag);

                    await _context.SaveChangesAsync();
                }

                return RedirectToAction(nameof(Index));

            }
            catch (Exception)
            {
                return RedirectToAction("Error", "Home");

            }
        }

        private bool TagExists(Guid id)
        {
            return _context.Tag.Any(e => e.TagId == id);
        }
    }
}
