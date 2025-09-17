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
    public class PostCategoriesController : Controller
    {
        private readonly AlgoNestDB _context;
        private readonly Sitemap _sitemap;
        private readonly GeoLocationService _geoService;
        private readonly ICustomKeyManager _keyManager;

        public PostCategoriesController(ICustomKeyManager keyManager, Sitemap sitemap, GeoLocationService geoService, AlgoNestDB contextt)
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

        // GET: PostCategories
        public async Task<IActionResult> Index()
        {
            var algoNestDB = await _context.PostCategory.Include(p => p.Category).Include(p => p.Post).ToListAsync();
            
            var key = algoNestDB.Select(p =>
            {
                p.Id = _keyManager.Protect(p.PostCategoryId.ToString());

                return p;

            }).ToList();

            return View(key);
        }

        // GET: PostCategories/Details/5
        public async Task<IActionResult> Details(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return NotFound();
            }

            try
            {
                var key = Guid.Parse(_keyManager.Unprotect(id));

                var postCategory = await _context.PostCategory
                    .Include(p => p.Category)
                    .Include(p => p.Post)
                    .FirstOrDefaultAsync(m => m.PostCategoryId == key);

                if (postCategory == null)
                {
                    return NotFound();
                }

                ViewData["Id"] = _keyManager.Protect(postCategory.PostCategoryId.ToString());

                return View(postCategory);
            }
            catch (Exception)
            {
                return RedirectToAction("Error", "Home");

            }
        }

        // GET: PostCategories/Create
        public IActionResult Create()
        {
            ViewData["CategoryId"] = new SelectList(_context.Category, "CategoryId", "Name");
            ViewData["PostId"] = new SelectList(_context.Post, "PostId", "Title");
            return View();
        }

        // POST: PostCategories/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("PostCategoryId,PostId,CategoryId")] PostCategory postCategory)
        {
            if (!ModelState.IsValid)
            {
                postCategory.PostCategoryId = Guid.NewGuid();
                _context.Add(postCategory);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["CategoryId"] = new SelectList(_context.Category, "CategoryId", "Name", postCategory.CategoryId);
            ViewData["PostId"] = new SelectList(_context.Post, "PostId", "Title", postCategory.PostId);
            return View(postCategory);
        }

        // GET: PostCategories/Edit/5
        public async Task<IActionResult> Edit(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return BadRequest("Invalid request.");
            }


            try
            {
                var key = Guid.Parse(_keyManager.Unprotect(id));

                var postCategory = await _context.PostCategory.FindAsync(key);

                if (postCategory == null)
                {
                    return NotFound();
                }

                ViewData["Id"] = id;

                ViewData["CategoryId"] = new SelectList(_context.Category, "CategoryId", "Name", postCategory.CategoryId);

                ViewData["PostId"] = new SelectList(_context.Post, "PostId", "Title", postCategory.PostId);

                return View(postCategory);
            }
            catch (Exception)
            {
                return RedirectToAction("Error", "Home");

            }
        }

        // POST: PostCategories/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, [Bind("PostCategoryId,PostId,CategoryId")] PostCategory postCategory)
        {
            if (string.IsNullOrEmpty(id))
            {
                return BadRequest("Invalid request.");

            }

            if (!ModelState.IsValid)
            {
                try
                {
                    _context.Update(postCategory);
                   
                    await _context.SaveChangesAsync();
                    
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!PostCategoryExists(postCategory.PostCategoryId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
            }

            ViewData["Id"] = id;

            ViewData["CategoryId"] = new SelectList(_context.Category, "CategoryId", "Name", postCategory.CategoryId);
            
            ViewData["PostId"] = new SelectList(_context.Post, "PostId", "Title", postCategory.PostId);
            
            return View(postCategory);
        }

        // GET: PostCategories/Delete/5
        public async Task<IActionResult> Delete(string id)
        {
            if (string.IsNullOrEmpty(id)) return NotFound();

            try
            {
                var key = Guid.Parse(_keyManager.Unprotect(id));

                var postCategory = await _context.PostCategory
                    .Include(p => p.Category)
                    .Include(p => p.Post)
                    .FirstOrDefaultAsync(m => m.PostCategoryId == key);

                if (postCategory == null)
                {
                    return NotFound();
                }

                return View(postCategory);
            }
            catch (Exception)
            {
                return RedirectToAction("Error", "Home");

            }
        }

        // POST: PostCategories/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            try
            {
                var key = Guid.Parse(_keyManager.Unprotect(id));

                var postCategory = await _context.PostCategory.FindAsync(id);

                if (postCategory != null)
                {
                    _context.PostCategory.Remove(postCategory);

                    await _context.SaveChangesAsync();
                }

                return RedirectToAction(nameof(Index));
            }
            catch (Exception)
            {
                return RedirectToAction("Error", "Home");

            }
        }

        private bool PostCategoryExists(Guid id)
        {
            return _context.PostCategory.Any(e => e.PostCategoryId == id);
        }
    }
}
