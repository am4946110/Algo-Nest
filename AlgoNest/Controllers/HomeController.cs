using AlgoNest.Models;
using AlgoNest.Resources;
using DocumentFormat.OpenXml.Drawing.Diagrams;
using DocumentFormat.OpenXml.InkML;
using DocumentFormat.OpenXml.Office2010.Excel;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Localization;
using Microsoft.IdentityModel.Tokens;
using System.Diagnostics;
using System.Security.Claims;
using Comment = AlgoNest.Models.Comment;

namespace AlgoNest.Controllers
{
    public class HomeController : Controller
    {
        private readonly Sitemap _sitemap;
        private readonly GeoLocationService _geoService;
        private readonly AlgoNestDB _context;
        private readonly ILogger<HomeController> _logger;
        private readonly IStringLocalizer<AlgoNest.Resources.SharedResource> _localizer;
        private dynamic message;
        private readonly ICustomKeyManager _keyManager;

        public HomeController(
            IStringLocalizer<SharedResource> localizer,
            Sitemap sitemap,
            GeoLocationService geoService,
            ILogger<HomeController> logger,
            AlgoNestDB nestDB, ICustomKeyManager keyManager)
        {
            _logger = logger;
            _context = nestDB;
            _geoService = geoService;
            _sitemap = sitemap;
            _localizer = localizer;
            _keyManager = keyManager;
        }


        [HttpGet]
        public IActionResult privacypolicy() 
        {
            return View();
        }

        public async Task<IActionResult> VisitorsCount()
        {
            var total = await _sitemap.Visits.CountAsync();
            var today = await _sitemap.Visits.CountAsync(v => v.VisitTime.Date == DateTime.Now.Date);
            ViewBag.Total = total;
            ViewBag.Today = today;
            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Subscribers([Bind("SubscriberId,Email,SubscribedAt,IsConfirmed")] NewsletterSubscriber newsletterSubscriber)
        {
            if (ModelState.IsValid)
            {
                newsletterSubscriber.SubscriberId = Guid.NewGuid();
                newsletterSubscriber.SubscribedAt = DateTime.Now;
                
                _context.Add(newsletterSubscriber);
                await _context.SaveChangesAsync();
                return Redirect(Request.Headers["Referer"].ToString());
            }
            return View(newsletterSubscriber);
        }


        [HttpPost]
        public IActionResult SetLanguage(string culture, string returnUrl = null)
        {
            Response.Cookies.Append(
                CookieRequestCultureProvider.DefaultCookieName,
                CookieRequestCultureProvider.MakeCookieValue(new RequestCulture(culture)),
                new CookieOptions { Expires = DateTimeOffset.UtcNow.AddYears(1) }
            );

            return LocalRedirect(returnUrl ?? "/");
        }

        [HttpGet]
        public IActionResult Whoweare() {  return View(); }

        [HttpGet]
        public IActionResult Contactus() 
        { 
            return View(); 
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Message(ContactMessage contactMessage)
        {
            if (ModelState.IsValid) // ✅ صح
            {
                contactMessage.MessageId = Guid.NewGuid();
                contactMessage.SentAt = DateTime.UtcNow;
                contactMessage.IsRead = false;

                _context.Add(contactMessage);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            return View(contactMessage); // هيرجع الفورم مع الأخطاء لو فيه مشاكل
        }

        public async Task<IActionResult> Index()
        {
            var categories = await _context.Category.ToListAsync();
            var posts = await _context.Post
                .Include(p => p.Author)
                .Include(p => p.Category)
                .OrderByDescending(p => p.PostId)
                .ToListAsync();

            var latest = await _context.Post
                .Include(p => p.Author)
                .Include(p => p.Category)
                .OrderByDescending(p => p.PublishedAt)
                .FirstOrDefaultAsync();

            var model = new Home
            {
                Categories = categories.Select(c => new CategoryViewModel
                {
                    Id = _keyManager.Protect(c.CategoryId.ToString()),  // مشفر للروابط
                    RealId = c.CategoryId,                              // الـ Guid الحقيقي
                    Name = c.Name,
                    Slug = c.Slug
                }).ToList(),

                Posts = posts.Select(p => new PostViewModel
                {
                    Id = _keyManager.Protect(p.PostId.ToString()),  // مشفر
                    Title = p.Title,
                    TitleEn = p.TitleEn,
                    Content = p.Content,
                    ContentEn = p.ContentEn,
                    CoverImage = p.CoverImage,
                    AuthorName = p.Author?.Username,
                    CategoryId = p.CategoryId,                      // Guid حقيقي
                    CategoryName = p.Category?.Name,
                    CategorySlug = p.Category?.Slug
                }).ToList(),

                LatestPost = latest == null ? null : new PostViewModel
                {
                    Id = _keyManager.Protect(latest.PostId.ToString()),
                    Title = latest.Title,
                    TitleEn = latest.TitleEn,
                    Content = latest.Content,
                    ContentEn = latest.ContentEn,
                    CoverImage = latest.CoverImage,
                    AuthorName = latest.Author?.Username,
                    CategoryId = latest.CategoryId,
                    CategoryName = latest.Category?.Name,
                    CategorySlug = latest.Category?.Slug
                }
            };

            return View(model);
        }

        public async Task<IActionResult> Post(string id)
        {
            try
            {
                if (string.IsNullOrEmpty(id))
                    return NotFound();

                var decrypted = _keyManager.Unprotect(id);
                if (!Guid.TryParse(decrypted, out var postId))
                    return BadRequest("Invalid post id.");

                // 1. المنشور مع الكاتب
                var post = await _context.Post
                    .Include(p => p.Author)
                    .FirstOrDefaultAsync(p => p.PostId == postId);

                if (post == null)
                    return NotFound();

                // 2. التصنيفات المرتبطة
                var categoryIds = await _context.PostCategory
                    .Where(pc => pc.PostId == postId)
                    .Select(pc => pc.CategoryId)
                    .ToListAsync();

                var categories = await _context.Category
                    .Where(c => categoryIds.Contains(c.CategoryId))
                    .ToListAsync();

                // 3. الوسوم
                var tagIds = await _context.PostTag
                    .Where(pt => pt.PostId == postId)
                    .Select(pt => pt.TagId)
                    .ToListAsync();

                var tags = await _context.Tag
                    .Where(t => tagIds.Contains(t.TagId))
                    .ToListAsync();

                // 4. التعليقات
                var comments = await _context.Comment
                    .Where(c => c.PostId == postId)
                    .ToListAsync();

                // 5. التفاعلات
                var reactions = await _context.Reaction
                    .Where(r => r.PostId == postId)
                    .ToListAsync();

                // 6. بناء ViewModel
                var viewModel = new PostDetailsViewModel
                {
                    Post = post,
                    PostProtectedId = _keyManager.Protect(post.PostId.ToString()), // ✅ المحمي
                    Categories = categories,
                    Tags = tags,
                    Comments = comments,
                    Reactions = reactions,
                };

                return View(viewModel);
            }
            catch (Exception)
            {
                return RedirectToAction(nameof(Error));
            }
        }


        [HttpPost]
        public async Task<IActionResult> AddComment(Comment comment)
        {
            if (!ModelState.IsValid)
            {
                comment.CommentId = Guid.NewGuid();
                _context.Add(comment);
                await _context.SaveChangesAsync();
                return Redirect(Request.Headers["Referer"].ToString());
            }

            ViewData["PostId"] = new SelectList(_context.Post, "PostId", "Title", comment.PostId);
            ViewData["UserId"] = new SelectList(_context.User, "UserId", "Username", comment.UserId);
            return View(comment);

        }

        [HttpPost]
        public async Task<IActionResult> AddReaction([Bind("ReactionId,PostId,UserId,Type,CreatedAt")] Reaction reaction)
        {
            // التحقق من وجود تفاعل مسبق من نفس المستخدم لنفس المنشور
            var existingReaction = await _context.Reaction
                .FirstOrDefaultAsync(r => r.PostId == reaction.PostId && r.UserId == reaction.UserId);

            if (existingReaction != null)
            {
                TempData["ReactionMessage"] = "You have already interacted with this post.";
                return Redirect(Request.Headers["Referer"].ToString());
            }

            // حفظ التفاعل الجديد
            reaction.ReactionId = Guid.NewGuid();
            reaction.CreatedAt = DateTime.Now;

            _context.Add(reaction);
            await _context.SaveChangesAsync();

            TempData["ReactionMessage"] = "Your interaction has been successfully registered.";
            return Redirect(Request.Headers["Referer"].ToString());
        }


        public async Task<IActionResult> PostsByCategory(string id)
        {
            try
            {
                if (string.IsNullOrEmpty(id))
                    return NotFound();

                // فك التشفير
                var decrypted = _keyManager.Unprotect(id);
                if (!Guid.TryParse(decrypted, out var categoryId))
                    return BadRequest("Invalid category id.");

                var category = await _context.Category
                    .FirstOrDefaultAsync(c => c.CategoryId == categoryId);

                if (category == null)
                    return NotFound();

                var posts = await _context.Post
                    .Where(p => p.CategoryId == categoryId)
                    .Include(p => p.Author)
                    .Include(p => p.Category)
                    .ToListAsync();

                // لو محتاج بس IDs المحمية
                var protectedKeys = posts
                    .Select(p => _keyManager.Protect(p.PostId.ToString()))
                    .ToList();

                var model = new Home
                {
                    Categories = new List<CategoryViewModel>
                {
                    new CategoryViewModel
                    {
                        Id = _keyManager.Protect(category.CategoryId.ToString()), // المحمي
                        RealId = category.CategoryId, // الأصلي
                        Name = category.Name,
                        Slug = category.Slug
                    }
                },
                    Posts = posts.Select(p => new PostViewModel
                    {
                        Id = _keyManager.Protect(p.PostId.ToString()),
                        Title = p.Title,
                        TitleEn = p.TitleEn,
                        Content = p.Content,
                        ContentEn = p.ContentEn,
                        PublishedAt = p.PublishedAt,
                        CoverImage = p.CoverImage,
                        AuthorName = p.Author?.Username,
                        CategoryName = p.Category?.Name,
                        CategorySlug = p.Category?.Slug,
                        CategoryId = p.CategoryId
                    }),
                    key = string.Join(",", protectedKeys) // لو خاصية Key عندك string
                };

                return View(model);
            }
            catch (Exception)
            {
                return RedirectToAction(nameof(Error));
            }
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        [HttpGet]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
            });
        }

        [HttpPost]
        [ActionName("ErrorPost")]
        public IActionResult ErrorPost(string returnUrl = null)
        {
            // محاولة أخذ الرابط السابق من الـ Referer
            var previousUrl = Request.Headers["Referer"].ToString();

            // إذا فيه returnUrl يتم إعادة التوجيه له
            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return LocalRedirect(returnUrl);
            }

            // إذا ما فيش returnUrl، نستخدم previousUrl
            if (!string.IsNullOrEmpty(previousUrl) && Url.IsLocalUrl(previousUrl))
            {
                return LocalRedirect(previousUrl);
            }

            // fallback على الصفحة الرئيسية
            return RedirectToAction("Index", "Home");
        }
    }
}
