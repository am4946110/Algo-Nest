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
    public class ContactMessagesController : Controller
    {
        private readonly AlgoNestDB _context;
        private readonly Sitemap _sitemap;
        private readonly GeoLocationService _geoService;
        private readonly ICustomKeyManager _keyManager;

        public ContactMessagesController(ICustomKeyManager keyManager, Sitemap sitemap, GeoLocationService geoService,AlgoNestDB context)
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

        // GET: ContactMessages
        public async Task<IActionResult> Index()
        {
            var cont = await _context.ContactMessage.ToListAsync();

            var key = cont.Select(c =>
            {
                c.Id = _keyManager.Protect(c.MessageId.ToString());

                return c;
            
            }).ToList();

            return View(key);
        }

        public async Task<IActionResult> Details(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return NotFound();
            }

            try
            {
                var key = Guid.Parse(_keyManager.Unprotect(id));

                var contactMessage = await _context.ContactMessage
                    .FirstOrDefaultAsync(m => m.MessageId == key);

                if (contactMessage == null)
                {
                    return NotFound();
                }

                ViewData["EncryptedId"] = _keyManager.Protect(contactMessage.MessageId.ToString());

                return View(contactMessage);
            }
            catch (Exception)
            {
                return RedirectToAction("Error", "Home");
            }
        }

        // GET: ContactMessages/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: ContactMessages/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("MessageId,Name,Email,Subject,Message,SentAt,IsRead")] ContactMessage contactMessage)
        {
            if (ModelState.IsValid)
            {
                contactMessage.MessageId = Guid.NewGuid();
                _context.Add(contactMessage);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(contactMessage);
        }

        // GET: ContactMessages/Edit/5
        public async Task<IActionResult> Edit(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return BadRequest("Invalid request.");
            }

            try
            {
                var key = Guid.Parse(_keyManager.Unprotect(id));

                var contactMessage = await _context.ContactMessage.FindAsync(key);

                if (contactMessage == null)
                {
                    return NotFound();
                }

                ViewData["EncryptedId"] = id;

                return View(contactMessage);
            }
            catch (Exception)
            {
                return RedirectToAction("Error", "Home");
            }
        }

        // POST: ContactMessages/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, [Bind("MessageId,Name,Email,Subject,Message,SentAt,IsRead")] ContactMessage contactMessage)
        {
            if (string.IsNullOrEmpty(id))
            {
                return BadRequest("Invalid request.");

            }

            if (!ModelState.IsValid)
            {
                try
                {
                    _context.Update(contactMessage);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ContactMessageExists(contactMessage.MessageId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
            }
            return View(contactMessage);
        }

        // GET: ContactMessages/Delete/5
        public async Task<IActionResult> Delete(string id)
        {
            if (string.IsNullOrEmpty(id)) return NotFound();


            try
            {
                var key = Guid.Parse(_keyManager.Unprotect(id));

                var contactMessage = await _context.ContactMessage
                    .FirstOrDefaultAsync(m => m.MessageId == key);

                if (contactMessage == null)
                {
                    return NotFound();
                }

                return View(contactMessage);
            }
            catch (Exception)
            {
                return RedirectToAction("Error", "Home");
            }
        }

        // POST: ContactMessages/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            try
            {
                var key = Guid.Parse(_keyManager.Unprotect(id));

                var contactMessage = await _context.ContactMessage.FindAsync(key);

                if (contactMessage != null)
                {
                    _context.ContactMessage.Remove(contactMessage);

                    await _context.SaveChangesAsync();

                }

                return RedirectToAction(nameof(Index));
            }
            catch (Exception)
            {
                return RedirectToAction("Error", "Home");
            }
        }

        private bool ContactMessageExists(Guid id)
        {
            return _context.ContactMessage.Any(e => e.MessageId == id);
        }
    }
}
