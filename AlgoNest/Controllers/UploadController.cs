using Microsoft.AspNetCore.Mvc;

namespace AlgoNest.Controllers
{
    public class UploadController : Controller
    {
        [HttpPost]
        public IActionResult CKEditorImageUpload(IFormFile upload)
        {
            if (upload != null && upload.Length > 0)
            {
                var fileName = Path.GetFileName(upload.FileName);
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads", fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    upload.CopyTo(stream);
                }

                var fileUrl = Url.Content("~/uploads/" + fileName);
                return Json(new { uploaded = 1, fileName = fileName, url = fileUrl });
            }
            return Json(new { uploaded = 0, error = new { message = "No file uploaded" } });
        }
    }
}
