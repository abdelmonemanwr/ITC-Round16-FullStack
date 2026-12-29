using ELearning_Management_System.Helpers;
using ELearning_Management_System.Services.Abstraction;
using ELearning_Management_System.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace ELearning_Management_System.Controllers
{
    public class UploadController : Controller
    {
        private readonly IUploadService _uploadService;

        public UploadController(IUploadService uploadService)
        {
            _uploadService = uploadService;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View("Upload", new UploadViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequestFormLimits(MultipartBodyLengthLimit = Constants.MultipartBodyLengthLimit)]
        public async Task<IActionResult> Index(UploadViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                var filePath = await _uploadService.UploadFileAsync(model.File);
                ViewBag.ImagePath = filePath;
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("File", ex.Message);
                return View(model);
            }

            return View("Upload", new UploadViewModel());
        }

    }
}
