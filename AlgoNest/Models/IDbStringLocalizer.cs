using System;
using System.Globalization;

namespace AlgoNest.Models
{
    public interface IDbStringLocalizer
    {
        string this[string key] { get; }
    }

    public class DbStringLocalizer : IDbStringLocalizer
    {
        private readonly AppDbContext _context;
        private readonly string _culture;

        public DbStringLocalizer(AppDbContext context, IHttpContextAccessor accessor)
        {
            _context = context;
            _culture = CultureInfo.CurrentUICulture.Name;
        }

        public string this[string key]
        {
            get
            {
                var translation = _context.Translations
                    .FirstOrDefault(t => t.Key == key && t.Culture == _culture);
                return translation?.Value ?? key;
            }
        }
    }

}
