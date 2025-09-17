using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;
using AlgoNest.Models; // تأكد أن هذا يحتوي على Visit و AlgoNestDB
using System;
using System.Linq;


namespace AlgoNest.Models
{
    public class VisitTrackingMiddleware
    {
        private readonly RequestDelegate _next;

        public VisitTrackingMiddleware(RequestDelegate next)
        {
            _next = next;
        }


        public async Task Invoke(HttpContext context, Sitemap db, GeoLocationService geo)
        {
            try
            {
                var ip = context.Connection.RemoteIpAddress?.ToString();
                if (string.IsNullOrWhiteSpace(ip) || ip == "::1")
                    ip = "8.8.8.8";

                var country = await geo.GetCountryFromIpAsync(ip);
                var userAgent = context.Request.Headers["User-Agent"].FirstOrDefault();
                var language = context.Request.Headers["Accept-Language"].FirstOrDefault();

                // يمكنك تقليل التسجيل المكرر بنفس اليوم
                bool alreadyVisitedToday = await db.Visits
                    .AnyAsync(v => v.IpAddress == ip && v.VisitTime.Date == DateTime.UtcNow.Date);

                if (!alreadyVisitedToday)
                {
                    db.Visits.Add(new Visit
                    {
                        IpAddress = ip,
                        Country = country,
                        VisitTime = DateTime.UtcNow,
                        UserAgent = userAgent,
                        Language = language
                    });

                    await db.SaveChangesAsync();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("خطأ في تسجيل الزيارة: " + ex.Message);
                // يمكنك تخزينه في جدول Errors أو استخدام ILogger
            }

            await _next(context);
        }


    }
}
