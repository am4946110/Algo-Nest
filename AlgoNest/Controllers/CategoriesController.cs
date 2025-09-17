using AlgoNest.Migrations.sitemapMigrations;
using AlgoNest.Models;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace AlgoNest.Controllers
{
    [ActivityLog]
    [Authorize(Roles = "Administrators")]
    public class CategoriesController : Controller
    {
        private readonly AlgoNestDB _context;
        private readonly Sitemap _sitemap;
        private readonly GeoLocationService _geoService;
        private readonly ICustomKeyManager _keyManager;

        public CategoriesController(ICustomKeyManager keyManager,Sitemap sitemap, GeoLocationService geoService, AlgoNestDB context)
        {
            _context = context;
            _sitemap = sitemap;
            _geoService = geoService;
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


        // GET: Categories
        public async Task<IActionResult> Index()
        {
            var cat = await _context.Category.ToListAsync();

            var key = cat.Select(c =>
            {
                c.Id = _keyManager.Protect(c.CategoryId.ToString());

                return c;

            }).ToList();

            return View(key);
        }

        // GET: Categories/Details/5
        public async Task<IActionResult> Details(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return NotFound();
            }

            try
            {
                var key = Guid.Parse(_keyManager.Unprotect(id));

                var category = await _context.Category
                        .FirstOrDefaultAsync(m => m.CategoryId == key);

                if (category == null)
                {
                    return NotFound();
                }

                ViewData["EncryptedId"] = _keyManager.Protect(category.CategoryId.ToString());

                return View(category);
            }
            catch (Exception)
            {
                return RedirectToAction("Error", "Home");
            }
        }

        // GET: Categories/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Categories/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("CategoryId,Name,Slug,Description")] Category category)
        {
            if (!ModelState.IsValid)
            {
                category.CategoryId = Guid.NewGuid();
                _context.Add(category);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(category);
        }

        // GET: Categories/Edit/5
        public async Task<IActionResult> Edit(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return BadRequest("Invalid request.");
            }

            try
            {
                var key = Guid.Parse(_keyManager.Unprotect(id));

                var category = await _context.Category.FindAsync(key);

                if (category == null)
                {
                    return NotFound();
                }

                ViewData["EncryptedId"] = id;

                return View(category);
            }
            catch (Exception)
            {
                return RedirectToAction("Error", "Home");
            }
        }

        // POST: Categories/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, [Bind("CategoryId,Name,Slug,Description")] Category category)
        {
            if (string.IsNullOrEmpty(id))
            {
                return BadRequest("Invalid request.");

            }

            if (!ModelState.IsValid)
            {
                try
                {
                    _context.Update(category);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CategoryExists(category.CategoryId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
            }
            return View(category);
        }

        // GET: Categories/Delete/{id}
        public async Task<IActionResult> Delete(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
                return NotFound();

            try
            {
                var key = Guid.Parse(_keyManager.Unprotect(id));

                var category = await _context.Category
                    .FirstOrDefaultAsync(c => c.CategoryId == key);

                if (category == null)
                    return NotFound();

                return View(category);
            }
            catch (Exception)
            {
                return RedirectToAction("Error", "Home");
            }
        }

        // POST: Categories/Delete/{id}
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
                return BadRequest("Invalid request.");

            try
            {
                var key = Guid.Parse(_keyManager.Unprotect(id));

                var category = await _context.Category.FindAsync(key);
                if (category == null)
                    return NotFound();

                _context.Category.Remove(category);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }
            catch (Exception)
            {
                return RedirectToAction("Error" , "Home");
            }
        }


        private bool CategoryExists(Guid id)
        {
            return _context.Category.Any(e => e.CategoryId == id);
        }
    }
}
