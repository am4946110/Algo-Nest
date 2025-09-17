using AlgoNest.Migrations.sitemapMigrations;
using AlgoNest.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace AlgoNest.Controllers
{
    [ActivityLog]
    [Authorize]
    public class UsersController : Controller
    {
        private readonly AlgoNestDB _context;
        private readonly Sitemap _sitemap;
        private readonly GeoLocationService _geoService;
        private readonly ICustomKeyManager _keyManager;


        public UsersController(ICustomKeyManager keyManager,Sitemap sitemap, GeoLocationService geoService, AlgoNestDB context)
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

        [Authorize(Roles = "Administrators")]

        public async Task<IActionResult> Index()
        {
            var user =await  _context.User.ToListAsync();

            var key = user.Select(x => 
            {
                x.Id = _keyManager.Protect(x.UserId.ToString());

                return x;

            }).ToList();

            return View(key);
        }

        [Authorize(Roles = "Administrators")]
        public async Task<IActionResult> Details(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return NotFound();
            }

            try
            {
                var key = Guid.Parse(_keyManager.Unprotect(id));

                var user = await _context.User
                    .FirstOrDefaultAsync(m => m.UserId == key);

                if (user == null)
                {
                    return NotFound();
                }

                ViewData["EncryptedId"] = _keyManager.Protect(user.UserId.ToString());
                return View(user);
            }
            catch (Exception)
            {
                return RedirectToAction("Error","Home");

            }
        }

        // GET: Users/Create
        public IActionResult Create()
        {
            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("UserId,Username,Email,FormFile,CreatedAt,IsActive")] User user)
        {
            if (!ModelState.IsValid)
            {
                user.UserId = Guid.NewGuid();

                user.CreatedAt = DateTime.Now;

                if (user.FormFile != null)
                {
                    using (var memoryStream = new MemoryStream())
                    {
                        await user.FormFile.CopyToAsync(memoryStream);
                        user.ProfileImage = memoryStream.ToArray();
                    }
                }
                _context.Add(user);
                await _context.SaveChangesAsync();
                return RedirectToAction("Login", "Accounts");
            }
            return View(user);
        }

        [Authorize(Roles = "Administrators")]
        public async Task<IActionResult> Edit(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return BadRequest("Invalid request.");
            }

            try
            {
                var key = Guid.Parse(_keyManager.Unprotect(id));
                var user = await _context.User.FindAsync(key);
                if (user == null)
                {
                    return NotFound();
                }
                ViewData["EncryptedId"] = id;
                return View(user);
            }
            catch (Exception)
            {
                return RedirectToAction("Error", "Home");

            }
        }

        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, [Bind("UserId,Username,Email,FormFile,CreatedAt,IsActive")] User user)
        {
            if (string.IsNullOrEmpty(id))
            {
                return BadRequest("Invalid request.");

            }

            if (!ModelState.IsValid)
            {
                try
                {
                    if (user.FormFile != null)
                    {
                        using (var memoryStream = new MemoryStream())
                        {
                            await user.FormFile.CopyToAsync(memoryStream);
                            user.ProfileImage = memoryStream.ToArray();
                        }
                    }
                    _context.Update(user);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!UserExists(user.UserId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
            }
            return View(user);
        }

        [Authorize(Roles = "Administrators")]
        public async Task<IActionResult> Delete(string id)
        {
            if (string.IsNullOrEmpty(id)) return NotFound();
            try
            {
                var key = Guid.Parse(_keyManager.Unprotect(id));

                var user = await _context.User
                    .FirstOrDefaultAsync(m => m.UserId == key);
                    
                if (user == null)
                {
                    return NotFound();
                }

                return View(user);
            }
            catch (Exception)
            {
                return RedirectToAction("Error", "Home");

            }
        }

        // POST: Users/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            try
            {
                var key = Guid.Parse(_keyManager.Unprotect(id));

                var user = await _context.User.FindAsync(id);

                if (user != null)
                {
                    _context.User.Remove(user);

                    await _context.SaveChangesAsync();
                }

                return RedirectToAction(nameof(Index));
            }
            catch (Exception)
            {
                return RedirectToAction("Error", "Home");

            }
        }

        private bool UserExists(Guid id)
        {
            return _context.User.Any(e => e.UserId == id);
        }
    }
}
