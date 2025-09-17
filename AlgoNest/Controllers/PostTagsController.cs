using AlgoNest.Migrations.sitemapMigrations;
using AlgoNest.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace AlgoNest.Controllers
{
    [ActivityLog]
    [Authorize(Roles = "Administrators")]
    public class PostTagsController : Controller
    {
        private readonly AlgoNestDB _context;
        private readonly Sitemap _sitemap;
        private readonly GeoLocationService _geoService;
        private readonly ICustomKeyManager _keyManager;

        public PostTagsController(
            ICustomKeyManager keyManager,
            Sitemap sitemap,
            GeoLocationService geoService,
            AlgoNestDB context)
        {
            _context = context;
            _geoService = geoService;
            _sitemap = sitemap;
            _keyManager = keyManager;
        }

        // إحصائيات الزوار
        public async Task<IActionResult> VisitorsCount()
        {
            var total = await _sitemap.Visits.CountAsync();
            var today = await _sitemap.Visits.CountAsync(v => v.VisitTime.Date == DateTime.Now.Date);

            ViewBag.Total = total;
            ViewBag.Today = today;

            return View();
        }

        // GET: PostTags
        public async Task<IActionResult> Index()
        {
            var postTags = await _context.PostTag
                .Include(p => p.Post)
                .Include(p => p.Tag)
                .ToListAsync();

            // تشفير الـ Id
            foreach (var item in postTags)
            {
                item.Id = _keyManager.Protect(item.PostTagId.ToString());
            }

            return View(postTags);
        }

        // GET: PostTags/Details/5
        public async Task<IActionResult> Details(string id)
        {
            if (string.IsNullOrEmpty(id))
                return NotFound();

            try
            {
                var key = Guid.Parse(_keyManager.Unprotect(id));
                var postTag = await _context.PostTag
                    .Include(p => p.Post)
                    .Include(p => p.Tag)
                    .FirstOrDefaultAsync(m => m.PostTagId == key);

                if (postTag == null)
                    return NotFound();

                ViewData["EncryptedId"] = _keyManager.Protect(postTag.PostTagId.ToString());

                return View(postTag);
            }
            catch (Exception)
            {
                return RedirectToAction("Error", "Home");

            }
        }

        // GET: PostTags/Create
        public IActionResult Create()
        {
            ViewData["PostId"] = new SelectList(_context.Post, "PostId", "Title");
            ViewData["TagId"] = new SelectList(_context.Tag, "TagId", "Name");
            return View();
        }

        // POST: PostTags/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("PostTagId,PostId,TagId")] PostTag postTag)
        {
            if (ModelState.IsValid) // ✅ التصحيح
            {
                postTag.PostTagId = Guid.NewGuid();
                _context.Add(postTag);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewData["PostId"] = new SelectList(_context.Post, "PostId", "Title", postTag.PostId);
            ViewData["TagId"] = new SelectList(_context.Tag, "TagId", "Name", postTag.TagId);
            return View(postTag);
        }

        // GET: PostTags/Edit/5
        public async Task<IActionResult> Edit(string id)
        {
            if (string.IsNullOrEmpty(id))
                return BadRequest("Invalid request.");

            try
            {
                var key = Guid.Parse(_keyManager.Unprotect(id));
                var postTag = await _context.PostTag.FindAsync(key);

                if (postTag == null)
                    return NotFound();

                ViewData["EncryptedId"] = id;
                ViewData["PostId"] = new SelectList(_context.Post, "PostId", "Title", postTag.PostId);
                ViewData["TagId"] = new SelectList(_context.Tag, "TagId", "Name", postTag.TagId);

                return View(postTag);
            }
            catch (Exception)
            {
                return RedirectToAction("Error", "Home");

            }
        }

        // POST: PostTags/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, [Bind("PostTagId,PostId,TagId")] PostTag postTag)
        {
            if (string.IsNullOrEmpty(id))
                return BadRequest("Invalid request.");

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(postTag);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!PostTagExists(postTag.PostTagId))
                        return NotFound();
                    else
                        throw;
                }
            }

            ViewData["EncryptedId"] = id;
            ViewData["PostId"] = new SelectList(_context.Post, "PostId", "Title", postTag.PostId);
            ViewData["TagId"] = new SelectList(_context.Tag, "TagId", "Name", postTag.TagId);

            return View(postTag);
        }

        // GET: PostTags/Delete/5
        public async Task<IActionResult> Delete(string id)
        {
            if (string.IsNullOrEmpty(id))
                return NotFound();

            try
            {
                var key = Guid.Parse(_keyManager.Unprotect(id));
                var postTag = await _context.PostTag
                    .Include(p => p.Post)
                    .Include(p => p.Tag)
                    .FirstOrDefaultAsync(m => m.PostTagId == key);

                if (postTag == null)
                    return NotFound();

                return View(postTag);
            }
            catch (Exception)
            {
                return RedirectToAction("Error", "Home");

            }
        }

        // POST: PostTags/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            try
            {
                var key = Guid.Parse(_keyManager.Unprotect(id));
                var postTag = await _context.PostTag.FindAsync(key); // ✅ التصحيح

                if (postTag != null)
                {
                    _context.PostTag.Remove(postTag);
                    await _context.SaveChangesAsync();
                }

                return RedirectToAction(nameof(Index));
            }
            catch (Exception)
            {
                return RedirectToAction("Error", "Home");

            }
        }

        private bool PostTagExists(Guid id)
        {
            return _context.PostTag.Any(e => e.PostTagId == id);
        }
    }
}
