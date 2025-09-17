using AlgoNest.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Options;

namespace AlgoNest.Controllers
{
    public class BaseController : Controller
    {
        private readonly IOptions<SiteSettings> _settings;
        public BaseController(IOptions<SiteSettings> settings)
        {
            _settings = settings;
        }

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            ViewData["SiteTitle"] = _settings.Value.SiteTitle;
            base.OnActionExecuting(context);
        }

        public IViewComponentResult Invoke(string pageTitle = null)
        {
            var siteTitle = _settings.Value.SiteTitle;
            var fullTitle = string.IsNullOrWhiteSpace(pageTitle)
                            ? siteTitle
                            : $"{pageTitle} - {siteTitle}";

            return (IViewComponentResult)View("Default", fullTitle);
        }
    }
}
