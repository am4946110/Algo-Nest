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
    public class CommentsController : Controller
    {
        private readonly AlgoNestDB _context;
        private readonly Sitemap _sitemap;
        private readonly GeoLocationService _geoService;
        private readonly ICustomKeyManager _keyManager;

        public CommentsController(ICustomKeyManager keyManager,Sitemap sitemap, GeoLocationService geoService, AlgoNestDB context)
        {
            _context = context;
            _keyManager = keyManager;
            _sitemap = sitemap;
            _geoService = geoService;

        }

        public async Task<IActionResult> VisitorsCount()
        {
            var total = await _sitemap.Visits.CountAsync();
            var today = await _sitemap.Visits.CountAsync(v => v.VisitTime.Date == DateTime.Now.Date);
            ViewBag.Total = total;
            ViewBag.Today = today;
            return View();
        }

        // GET: Comments
        public async Task<IActionResult> Index()
        {
            var algoNestDB = await _context.Comment.Include(c => c.Post).Include(c => c.User).ToListAsync();
          
            var key = algoNestDB.Select(c =>
            {
                c.Id = _keyManager.Protect(c.CommentId.ToString());
                
                return c;
            
            }).ToList();
            
            return View(key);
        }

        // GET: Comments/Details/5
        public async Task<IActionResult> Details(string id)
        {
            if (string.IsNullOrEmpty(id)) return NotFound();

            try
            {
                var Key = Guid.Parse(_keyManager.Unprotect(id));

                var comment = await _context.Comment
                    .Include(c => c.Post)
                    .Include(c => c.User)
                    .FirstOrDefaultAsync(m => m.CommentId == Key);

                if (comment == null)
                {
                    return NotFound();
                }

                ViewData["ID"] = _keyManager.Protect(comment.CommentId.ToString());

                return View(comment);
            }
            catch (Exception)
            {
                return RedirectToAction("Error", "Home");
            }
        }

        // GET: Comments/Create
        public IActionResult Create()
        {
            ViewData["PostId"] = new SelectList(_context.Post, "PostId", "Title");
            ViewData["UserId"] = new SelectList(_context.User, "UserId", "Username");
            return View();
        }

        // POST: Comments/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("CommentId,PostId,UserId,Content,CreatedAt,IsApproved,ParentCommentId")] Comment comment)
        {
            if (ModelState.IsValid)
            {
                comment.CommentId = Guid.NewGuid();
                _context.Add(comment);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["PostId"] = new SelectList(_context.Post, "PostId", "Title", comment.PostId);
            ViewData["UserId"] = new SelectList(_context.User, "UserId", "Username", comment.UserId);
            return View(comment);
        }

        // GET: Comments/Edit/5
        public async Task<IActionResult> Edit(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return BadRequest("Invalid request.");
            }

            try
            {

                var key = Guid.Parse(_keyManager.Unprotect(id));

                var comment = await _context.Comment.FindAsync(key);

                if (comment == null)
                {
                    return NotFound();
                }

                ViewData["ID"] = id;

                ViewData["PostId"] = new SelectList(_context.Post, "PostId", "Title", comment.PostId);

                ViewData["UserId"] = new SelectList(_context.User, "UserId", "Username", comment.UserId);

                return View(comment);
            }
            catch (Exception)
            {
                return RedirectToAction("Error", "Home");
            }
        }

        // POST: Comments/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, [Bind("CommentId,PostId,UserId,Content,CreatedAt,IsApproved,ParentCommentId")] Comment comment)
        {
            if (id != comment.CommentId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(comment);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CommentExists(comment.CommentId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
               
            }
            ViewData["PostId"] = new SelectList(_context.Post, "PostId", "Title", comment.PostId);
            ViewData["UserId"] = new SelectList(_context.User, "UserId", "Username", comment.UserId);
            return View(comment);
        }

        // GET: Comments/Delete/5
        public async Task<IActionResult> Delete(string id)
        {
            if (string.IsNullOrEmpty(id)) return NotFound();

            try
            {
                var key = Guid.Parse(_keyManager.Unprotect(id));

                var comment = await _context.Comment
                    .Include(c => c.Post)
                    .Include(c => c.User)
                    .FirstOrDefaultAsync(m => m.CommentId == key);

                if (comment == null)
                {
                    return NotFound();
                }

                return View(comment);
            }
            catch (Exception)
            {
                return RedirectToAction("Error", "Home");
            }
        }

        // POST: Comments/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            try
            {
                var key = Guid.Parse(_keyManager.Unprotect(id));

                var comment = await _context.Comment.FindAsync(key);

                if (comment != null)
                {
                    _context.Comment.Remove(comment);

                    await _context.SaveChangesAsync();
                }

                return RedirectToAction(nameof(Index));
            }
            catch (Exception)
            {
                return RedirectToAction("Error", "Home");
            }
        }

        private bool CommentExists(Guid id)
        {
            return _context.Comment.Any(e => e.CommentId == id);
        }
    }
}
