using AlgoNest.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace AlgoNest.Controllers
{
    [Route("seo")]
    public class SeoController : Controller
    {
        private readonly Sitemap _context;

        public SeoController(Sitemap context)
        {
            _context = context;
        }

        [HttpGet("sitemap-pages.xml")]
        public IActionResult SitemapPages()
        {
            return Content("sitemap pages content will go here", "text/plain");
        }

        [HttpGet("/sitemap.xml")]
        public IActionResult Sitemap()
        {
            var baseUrl = $"{Request.Scheme}://{Request.Host}";

            var urls = new List<string>
            {
                $"{baseUrl}/",
                $"{baseUrl}/Home/About",
                $"{baseUrl}/Home/Contact",
                $"{baseUrl}/Blog"
            };

            // استخدم XNamespace لتفادي التعارض
            XNamespace ns = "http://www.sitemaps.org/schemas/sitemap/0.9";

            var urlset = new XElement(ns + "urlset",
                urls.Select(url =>
                    new XElement(ns + "url",
                        new XElement(ns + "loc", url),
                        new XElement(ns + "lastmod", DateTime.UtcNow.ToString("yyyy-MM-dd")),
                        new XElement(ns + "changefreq", "weekly"),
                        new XElement(ns + "priority", "0.8")
                    )
                )
            );

            var xdoc = new XDocument(
                new XDeclaration("1.0", "utf-8", "yes"),
                urlset
            );

            using var memoryStream = new MemoryStream();
            using (var writer = XmlWriter.Create(memoryStream, new XmlWriterSettings
            {
                Encoding = new UTF8Encoding(false),
                Indent = true
            }))
            {
                xdoc.WriteTo(writer);
                writer.Flush();
            }

            memoryStream.Position = 0;
            return File(memoryStream.ToArray(), "application/xml");
        }

        [HttpGet("/sitemap-products.xml")]
        public async Task<IActionResult> SitemapProducts()
        {
            var baseUrl = $"{Request.Scheme}://{Request.Host}";
            var products = await _context.Products
                                         .AsNoTracking()
                                         .ToListAsync();

            XNamespace ns = "http://www.sitemaps.org/schemas/sitemap/0.9";
            var urlset = new XElement(ns + "urlset");

            // حتى لو لم توجد منتجات، ضع على الأقل رابط صفحة المنتجات
            if (products == null || !products.Any())
            {
                urlset.Add(
                    new XElement(ns + "url",
                        new XElement(ns + "loc", $"{baseUrl}/Products"),
                        new XElement(ns + "lastmod", DateTime.UtcNow.ToString("yyyy-MM-dd")),
                        new XElement(ns + "changefreq", "monthly"),
                        new XElement(ns + "priority", "0.3")
                    )
                );
            }
            else
            {
                foreach (var product in products)
                {
                    urlset.Add(
                        new XElement(ns + "url",
                            new XElement(ns + "loc", $"{baseUrl}/Products/Details/{product.ProductId}"),
                            new XElement(ns + "lastmod", DateTime.UtcNow.ToString("yyyy-MM-dd")),
                            new XElement(ns + "changefreq", "monthly"),
                            new XElement(ns + "priority", "0.7")
                        )
                    );
                }
            }

            var xdoc = new XDocument(
                new XDeclaration("1.0", "utf-8", "yes"),
                urlset
            );

            return Content(xdoc.ToString(SaveOptions.DisableFormatting), "application/xml", Encoding.UTF8);
        }


        [HttpGet("/sitemap-categories.xml")]
        public async Task<IActionResult> SitemapCategories()
        {
            var baseUrl = $"{Request.Scheme}://{Request.Host}";
            var categories = await _context.Categories.AsNoTracking().ToListAsync();

            XNamespace ns = "http://www.sitemaps.org/schemas/sitemap/0.9";
            var urlset = new XElement(ns + "urlset");

            if (categories == null || !categories.Any())
            {
                urlset.Add(
                    new XElement(ns + "url",
                        new XElement(ns + "loc", $"{baseUrl}/Categories"),
                        new XElement(ns + "lastmod", DateTime.UtcNow.ToString("yyyy-MM-dd")),
                        new XElement(ns + "changefreq", "monthly"),
                        new XElement(ns + "priority", "0.3")
                    )
                );
            }


            foreach (var category in categories)
            {
                urlset.Add(
                    new XElement(ns + "url",
                        new XElement(ns + "loc", $"{baseUrl}/Categories/Details/{category.CategoryId}"),
                        new XElement(ns + "lastmod", DateTime.UtcNow.ToString("yyyy-MM-dd")),
                        new XElement(ns + "changefreq", "weekly"),
                        new XElement(ns + "priority", "0.6")
                    )
                );
            }

            var xdoc = new XDocument(
                new XDeclaration("1.0", "utf-8", "yes"),
                urlset
            );

            return Content(xdoc.ToString(SaveOptions.DisableFormatting), "application/xml", Encoding.UTF8);
        }

    }
}
