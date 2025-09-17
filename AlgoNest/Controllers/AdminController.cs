using AlgoNest.Models;
using DocumentFormat.OpenXml.InkML;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics.Metrics;
using System.Text;

namespace AlgoNest.Controllers
{
    [ActivityLog]
    public class AdminController : Controller
    {
        private readonly Sitemap _sitemap;

        public AdminController(Sitemap sitemap)
        {
            _sitemap = sitemap ?? throw new ArgumentNullException(nameof(sitemap));
        }

        [HttpGet("Admin/VisitStats")]
        public async Task<IActionResult> VisitStats([FromQuery] string range = "today")
        {
            ViewData["Range"] = range;

            var now = DateTime.UtcNow;
            DateTime fromDate;

            // تحديد تاريخ البداية بناءً على النطاق المطلوب
            switch (range.ToLower())
            {
                case "week":
                    fromDate = now.AddDays(-7); // أسبوع مضى
                    break;
                case "month":
                    fromDate = now.AddMonths(-1); // شهر مضى
                    break;
                case "years":
                    fromDate = now.AddYears(-1); // سنة مضت
                    break;
                default:
                    fromDate = now.Date; // اليوم فقط
                    break;
            }

            // جلب الزيارات المصفاة
            var filteredVisits = await _sitemap.Visits
                .Where(v => v.VisitTime >= fromDate)
                .ToListAsync();

            // تجميع حسب الدولة
            var groupedByCountry = filteredVisits
                .GroupBy(v => v.Country)
                .Select(g => new CountryCount
                {
                    Country = g.Key,
                    Code = GetCountryCode(g.Key),
                    Count = g.Count()
                })
                .OrderByDescending(c => c.Count)
                .Take(10)
                .ToList();

            // إعداد الموديل
            var model = new VisitStatisticsViewModel
            {
                TotalVisits = await _sitemap.Visits.CountAsync(),
                TodayVisits = await _sitemap.Visits.CountAsync(v => v.VisitTime.Date == now.Date),
                TopCountries = groupedByCountry
            };

            return View(model);
        }


        private string GetCountryCode(string countryName)
        {
            var map = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
              { "The Netherlands", "nl" },
              { "Afghanistan", "af" },
              { "Albania", "al" },
              { "Algeria", "dz" },
              { "Andorra", "ad" },
              { "Angola", "ao" },
              { "Argentina", "ar" },
              { "Armenia", "am" },
              { "Australia", "au" },
              { "Austria", "at" },
              { "Azerbaijan", "az" },
              { "Bahamas", "bs" },
              { "Bahrain", "bh" },
              { "Bangladesh", "bd" },
              { "Barbados", "bb" },
              { "Belarus", "by" },
              { "Belgium", "be" },
              { "Belize", "bz" },
              { "Benin", "bj" },
              { "Bhutan", "bt" },
              { "Bolivia", "bo" },
              { "Bosnia and Herzegovina", "ba" },
              { "Botswana", "bw" },
              { "Brazil", "br" },
              { "Brunei", "bn" },
              { "Bulgaria", "bg" },
              { "Burkina Faso", "bf" },
              { "Burundi", "bi" },
              { "Cambodia", "kh" },
              { "Cameroon", "cm" },
              { "Canada", "ca" },
              { "Central African Republic", "cf" },
              { "Chad", "td" },
              { "Chile", "cl" },
              { "China", "cn" },
              { "Colombia", "co" },
              { "Congo, Democratic Republic of the", "cd" },
              { "Congo, Republic of the", "cg" },
              { "Costa Rica", "cr" },
              { "Croatia", "hr" },
              { "Cuba", "cu" },
              { "Cyprus", "cy" },
              { "Czech Republic", "cz" },
              { "Denmark", "dk" },
              { "Djibouti", "dj" },
              { "Dominican Republic", "do" },
              { "Ecuador", "ec" },
              { "Egypt", "eg" },
              { "El Salvador", "sv" },
              { "Equatorial Guinea", "gq" },
              { "Eritrea", "er" },
              { "Estonia", "ee" },
              { "Eswatini", "sz" },
              { "Ethiopia", "et" },
              { "Fiji", "fj" },
              { "Finland", "fi" },
              { "France", "fr" },
              { "Gabon", "ga" },
              { "Gambia", "gm" },
              { "Georgia", "ge" },
              { "Germany", "de" },
              { "Ghana", "gh" },
              { "Greece", "gr" },
              { "Guatemala", "gt" },
              { "Guinea", "gn" },
              { "Guinea-Bissau", "gw" },
              { "Guyana", "gy" },
              { "Haiti", "ht" },
              { "Honduras", "hn" },
              { "Hungary", "hu" },
              { "Iceland", "is" },
              { "India", "in" },
              { "Indonesia", "id" },
              { "Iran", "ir" },
              { "Iraq", "iq" },
              { "Ireland", "ie" },
              { "Israel", "il" },
              { "Italy", "it" },
              { "Jamaica", "jm" },
              { "Japan", "jp" },
              { "Jordan", "jo" },
              { "Kazakhstan", "kz" },
              { "Kenya", "ke" },
              { "Kuwait", "kw" },
              { "Latvia", "lv" },
              { "Lebanon", "lb" },
              { "Liberia", "lr" },
              { "Libya", "ly" },
              { "Liechtenstein", "li" },
              { "Lithuania", "lt" },
              { "Luxembourg", "lu" },
              { "Madagascar", "mg" },
              { "Malaysia", "my" },
              { "Maldives", "mv" },
              { "Mali", "ml" },
              { "Malta", "mt" },
              { "Mauritania", "mr" },
              { "Mexico", "mx" },
              { "Monaco", "mc" },
              { "Mongolia", "mn" },
              { "Morocco", "ma" },
              { "Mozambique", "mz" },
              { "Myanmar", "mm" },
              { "Namibia", "na" },
              { "Nepal", "np" },
              { "Netherlands", "nl" },
              { "New Zealand", "nz" },
              { "Nicaragua", "ni" },
              { "Niger", "ne" },
              { "Nigeria", "ng" },
              { "North Korea", "kp" },
              { "North Macedonia", "mk" },
              { "Norway", "no" },
              { "Oman", "om" },
              { "Pakistan", "pk" },
              { "Palestine", "ps" },
              { "Panama", "pa" },
              { "Papua New Guinea", "pg" },
              { "Paraguay", "py" },
              { "Peru", "pe" },
              { "Philippines", "ph" },
              { "Poland", "pl" },
              { "Portugal", "pt" },
              { "Qatar", "qa" },
              { "Romania", "ro" },
              { "Russia", "ru" },
              { "Rwanda", "rw" },
              { "Saint Kitts and Nevis", "kn" },
              { "Saint Lucia", "lc" },
              { "Saint Vincent and the Grenadines", "vc" },
              { "Samoa", "ws" },
              { "San Marino", "sm" },
              { "Saudi Arabia", "sa" },
              { "Senegal", "sn" },
              { "Serbia", "rs" },
              { "Seychelles", "sc" },
              { "Sierra Leone", "sl" },
              { "Singapore", "sg" },
              { "Slovakia", "sk" },
              { "Slovenia", "si" },
              { "Somalia", "so" },
              { "South Africa", "za" },
              { "South Korea", "kr" },
              { "South Sudan", "ss" },
              { "Spain", "es" },
              { "Sri Lanka", "lk" },
              { "Sudan", "sd" },
              { "Sweden", "se" },
              { "Switzerland", "ch" },
              { "Syria", "sy" },
              { "Taiwan", "tw" },
              { "Tajikistan", "tj" },
              { "Tanzania", "tz" },
              { "Thailand", "th" },
              { "Togo", "tg" },
              { "Tunisia", "tn" },
              { "Turkey", "tr" },
              { "Turkmenistan", "tm" },
              { "Uganda", "ug" },
              { "Ukraine", "ua" },
              { "United Arab Emirates", "ae" },
              { "United Kingdom", "gb" },
              { "United States", "us" },
              { "Uruguay", "uy" },
              { "Uzbekistan", "uz" },
              { "Venezuela", "ve" },
              { "Vietnam", "vn" },
              { "Yemen", "ye" },
              { "Zambia", "zm" },
              { "Zimbabwe", "zw" }
            };

            return map.TryGetValue(countryName ?? "", out var code) ? code : "xx";
        }


    }
}
