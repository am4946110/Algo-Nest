using Microsoft.AspNetCore.Localization;

namespace AlgoNest.Models
{
    public class CustomLocationBasedCultureProvider : RequestCultureProvider
    {
        public override Task<ProviderCultureResult> DetermineProviderCultureResult(HttpContext httpContext)
        {
            var ip = httpContext.Connection.RemoteIpAddress?.ToString() ?? "127.0.0.1";

            // (اختياري: اتصل بخدمة خارجية لمعرفة الدولة)
            // string country = GetCountryFromIP(ip);

            string culture = "en"; // الافتراضي

            // مثال يدوي بسيط:
            if (ip.StartsWith("41.")) // Egypt غالبًا
                culture = "ar";

            var result = new ProviderCultureResult(culture);
            return Task.FromResult(result);
        }
    }

}
