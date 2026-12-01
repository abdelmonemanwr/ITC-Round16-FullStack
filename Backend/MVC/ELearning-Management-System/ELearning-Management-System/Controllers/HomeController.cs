using ELearning_Management_System.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace ELearning_Management_System.Controllers
{
    public class HomeController : Controller
    {
        public string First()
        {
            return "wlcm";
        }
        public ContentResult Second()
        {
            ContentResult result = new ContentResult();
            result.Content = "hello";
            return result;
        }

        public ViewResult ShowView()
        {
            ViewResult result = new ();
            result.ViewName = "myView";
            return result;
        }

        // parent p = new child();
        public IActionResult ShowMix(bool isView)
        {
            if (!isView)
            {
                ContentResult result = new ContentResult();
                result.Content = "hello";
                return result;
            }
            else
            {
                //ViewResult result = new ();
                //result.ViewName = "myView";
                //return result;
                //return CreateView("myView");
                return View("myView");
            }
        }

        private ViewResult CreateView(string viewName)
        {
            ViewResult result = new();
            result.ViewName = viewName;
            return result;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
