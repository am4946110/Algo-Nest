using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using AlgoNest.Models;


namespace AlgoNest.Controllers
{
    [ActivityLog]
    public class UserImageViewComponent : ViewComponent
    {
        private readonly UserManager<MyUser> _userManager;

        public UserImageViewComponent(UserManager<MyUser> userManager)
        {
            _userManager = userManager;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var user = await _userManager.GetUserAsync(HttpContext.User);
            var imagePath = user?.ImagePath;
            return View(imagePath);
        }
    }
}
