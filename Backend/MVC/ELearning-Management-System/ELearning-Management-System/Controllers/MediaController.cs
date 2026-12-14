using ELearning_Management_System.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace ELearning_Management_System.Controllers
{
    public class MediaController : Controller
    {
        public IActionResult Upload(UploadViewModel model)
        {
            return View();
        }
    }
}
