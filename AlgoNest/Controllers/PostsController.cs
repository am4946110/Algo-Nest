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
    public class PostsController : Controller
    {
        private readonly AlgoNestDB _context;
        private readonly Sitemap _sitemap;
        private readonly GeoLocationService _geoService;
        private readonly ICustomKeyManager _keyManager;


        public PostsController(ICustomKeyManager keyManager,Sitemap sitemap, GeoLocationService geoService, AlgoNestDB context)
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

        // GET: Posts
        public async Task<IActionResult> Index()
        {
            var algoNestDB =await _context.Post.Include(p => p.Author).Include(p => p.Category).ToListAsync();

            var key = algoNestDB.Select(p => 
            {
                p.Id = _keyManager.Protect(p.PostId.ToString());

                return p;
            
            }).ToList();

            return View(key);
        }

        // GET: Posts/Details/5
        public async Task<IActionResult> Details(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return NotFound();
            }

            try
            {
                var key = Guid.Parse(_keyManager.Unprotect(id));

                var post = await _context.Post
                    .Include(p => p.Author)
                    .Include(p => p.Category)
                    .FirstOrDefaultAsync(m => m.PostId == key);

                if (post == null)
                {
                    return NotFound();
                }

                ViewData["EncryptedId"] = _keyManager.Protect(post.PostId.ToString());

                return View(post);
            }
            catch (Exception)
            {
                return RedirectToAction("Error", "Home");

            }
        }

        // GET: Posts/Create
        public IActionResult Create()
        {
            ViewData["AuthorId"] = new SelectList(_context.User, "UserId", "Username");
            ViewData["CategoryId"] = new SelectList(_context.Category, "CategoryId", "Name");
            return View();
        }

        // POST: Posts/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("PostId,Title,TitleEn,ContentEn,Content,FormFile,AuthorId,PublishedAt,CategoryId")] Post post)
        {
            if (!ModelState.IsValid)
            {
                post.PostId = Guid.NewGuid();

                if (post.FormFile != null && post.FormFile.Length > 0)
                {
                    using (var memoryStream = new MemoryStream())
                    {
                        await post.FormFile.CopyToAsync(memoryStream);
                        post.CoverImage = memoryStream.ToArray();
                    }
                }

                _context.Add(post);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["AuthorId"] = new SelectList(_context.User, "UserId", "Username", post.AuthorId);
            ViewData["CategoryId"] = new SelectList(_context.Category, "CategoryId", "Name", post.CategoryId);
            return View(post);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(string id)
        {
            if (string.IsNullOrEmpty(id))
                return BadRequest("Invalid request.");

            try
            {
                var key = Guid.Parse(_keyManager.Unprotect(id));
                var post = await _context.Post.FindAsync(key);

                if (post == null)
                    return NotFound();

                ViewData["EncryptedId"] = id;
                ViewData["AuthorId"] = new SelectList(_context.User, "UserId", "Username", post.AuthorId);
                ViewData["CategoryId"] = new SelectList(_context.Category, "CategoryId", "Name", post.CategoryId);

                return View(post);
            }
            catch
            {
                return RedirectToAction("Error", "Home");
            }
        }

        // POST: Posts/Edit/{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            string id,
            [Bind("PostId,Title,TitleEn,Content,ContentEn,FormFile,CoverImage,AuthorId,PublishedAt,CategoryId")] Post post)
        {
            if (string.IsNullOrEmpty(id))
                return BadRequest("Invalid request.");

            Guid postKey;
            try
            {
                postKey = Guid.Parse(_keyManager.Unprotect(id));
            }
            catch
            {
                return BadRequest("Invalid identifier.");
            }

            if (postKey != post.PostId)
                return BadRequest("Mismatched post ID.");

            if (ModelState.IsValid)
            {
                ViewData["EncryptedId"] = id;
                ViewData["AuthorId"] = new SelectList(_context.User, "UserId", "Username", post.AuthorId);
                ViewData["CategoryId"] = new SelectList(_context.Category, "CategoryId", "Name", post.CategoryId);
                return View(post);
            }

            try
            {
                if (post.FormFile != null)
                {
                    using var memoryStream = new MemoryStream();
                    await post.FormFile.CopyToAsync(memoryStream);
                    post.CoverImage = memoryStream.ToArray();
                }
                else
                {
                    _context.Entry(post).Property(p => p.CoverImage).IsModified = false;
                }

                _context.Update(post);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Post.Any(e => e.PostId == post.PostId))
                    return NotFound();

                throw;
            }
        }




        // GET: Posts/Delete/5
        public async Task<IActionResult> Delete(string id)
        {
            if (string.IsNullOrEmpty(id)) return NotFound();


            try
            {
                var key = Guid.Parse(_keyManager.Unprotect(id));


                var post = await _context.Post
                    .Include(p => p.Author)
                    .Include(p => p.Category)
                    .FirstOrDefaultAsync(m => m.PostId == key);

                if (post == null)
                {
                    return NotFound();
                }

                return View(post);
            }
            catch (Exception)
            {
                return RedirectToAction("Error", "Home");

            }
        }

        // POST: Posts/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {

            try
            {
                var key = Guid.Parse(_keyManager.Unprotect(id));

                var post = await _context.Post.FindAsync(key);

                if (post != null)
                {
                    _context.Post.Remove(post);

                    await _context.SaveChangesAsync();

                }

                return RedirectToAction(nameof(Index));
            }
            catch (Exception)
            {
                return RedirectToAction("Error", "Home");

            }
        }

        private bool PostExists(Guid id)
        {
            return _context.Post.Any(e => e.PostId == id);
        }
    }
}
