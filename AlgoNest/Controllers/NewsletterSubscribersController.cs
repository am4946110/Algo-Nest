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
using System.Security.Cryptography;
using System.Threading.Tasks;

namespace AlgoNest.Controllers
{
    [ActivityLog]
    [Authorize(Roles = "Administrators")]
    public class NewsletterSubscribersController : Controller
    {
        private readonly AlgoNestDB _context;
        private readonly Sitemap _sitemap;
        private readonly GeoLocationService _geoService;
        private readonly ICustomKeyManager _keyManager;

        public NewsletterSubscribersController(ICustomKeyManager keyManager,Sitemap sitemap, GeoLocationService geoService, AlgoNestDB context)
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

        // GET: NewsletterSubscribers
        public async Task<IActionResult> Index()
        {
            var news = await _context.NewsletterSubscriber.ToListAsync();

            var key = news.Select(n =>
            {
                n.Id = _keyManager.Protect(n.SubscriberId.ToString());

                return n;

            }).ToList();

            return View(key);
        }

        // GET: NewsletterSubscribers/Details/5
        public async Task<IActionResult> Details(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return NotFound();
            }

            try
            {
                var key = Guid.Parse(_keyManager.Unprotect(id));

                var newsletterSubscriber = await _context.NewsletterSubscriber
                    .FirstOrDefaultAsync(m => m.SubscriberId == key);

                if (newsletterSubscriber == null)
                {
                    return NotFound();
                }

                ViewData["Id"] = _keyManager.Protect(newsletterSubscriber.SubscriberId.ToString());

                return View(newsletterSubscriber);
            }
            catch (Exception)
            {
                return RedirectToAction("Error", "Home");

            }
        }

        // GET: NewsletterSubscribers/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: NewsletterSubscribers/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("SubscriberId,Email,SubscribedAt,IsConfirmed")] NewsletterSubscriber newsletterSubscriber)
        {
            if (!ModelState.IsValid)
            {
                newsletterSubscriber.SubscriberId = Guid.NewGuid();
                _context.Add(newsletterSubscriber);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(newsletterSubscriber);
        }

        // GET: NewsletterSubscribers/Edit/5
        public async Task<IActionResult> Edit(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return BadRequest("Invalid request.");
            }

            try
            {
                var key = Guid.Parse(_keyManager.Unprotect(id));

                var newsletterSubscriber = await _context.NewsletterSubscriber.FindAsync(key);

                if (newsletterSubscriber == null)
                {
                    return NotFound();
                }

                ViewData["Id"] = id;

                return View(newsletterSubscriber);
            }
            catch (CryptographicException)
            {
                return RedirectToAction("Error", "Home");
            }
            catch (Exception)
            {
                return RedirectToAction("Error", "Home");

            }
        }

        // POST: NewsletterSubscribers/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, [Bind("SubscriberId,Email,SubscribedAt,IsConfirmed")] NewsletterSubscriber newsletterSubscriber)
        {
            if (string.IsNullOrEmpty(id))
            {
                return BadRequest("Invalid request.");

            }

            if (!ModelState.IsValid)
            {
                try
                {
                    _context.Update(newsletterSubscriber);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!NewsletterSubscriberExists(newsletterSubscriber.SubscriberId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
            }
            return View(newsletterSubscriber);
        }

        // GET: NewsletterSubscribers/Delete/5
        public async Task<IActionResult> Delete(string id)
        {
            if (string.IsNullOrEmpty(id)) return NotFound();

            try
            {
                var key = Guid.Parse(_keyManager.Unprotect(id));

                var newsletterSubscriber = await _context.NewsletterSubscriber
                    .FirstOrDefaultAsync(m => m.SubscriberId == key);

                if (newsletterSubscriber == null)
                {
                    return NotFound();
                }

                return View(newsletterSubscriber);
            }
            catch (Exception)
            {
                return RedirectToAction("Error", "Home");
            }
        }

        // POST: NewsletterSubscribers/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            try
            {
                var key = Guid.Parse(_keyManager.Unprotect(id));

                var newsletterSubscriber = await _context.NewsletterSubscriber.FindAsync(key);

                if (newsletterSubscriber != null)
                {
                    _context.NewsletterSubscriber.Remove(newsletterSubscriber);

                    await _context.SaveChangesAsync();

                }

                return RedirectToAction(nameof(Index));
            }
            catch (CryptographicException)
            {
                return RedirectToAction("Error", "Home");
            }
            catch (Exception)
            {
                return RedirectToAction("Error", "Home");
            }
        }

        private bool NewsletterSubscriberExists(Guid id)
        {
            return _context.NewsletterSubscriber.Any(e => e.SubscriberId == id);
        }
    }
}
