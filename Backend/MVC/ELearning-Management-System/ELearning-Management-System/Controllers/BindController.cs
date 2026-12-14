using ELearning_Management_System.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace ELearning_Management_System.Controllers
{
    public class BindController : Controller
    {
        //public IActionResult pri(int age, int id, string name)
        //{
        //    return View("binding", new PriViewModel() { age = age, id=id, name = name });
        //}

        //public IActionResult pri(string name, int age)
        //{
        //    return View();
        //}

        //public IActionResult pri_arr(string[] colors)
        //{
        //    return View("binding", new PriarrayViewModel() { colors = colors });
        //}

        // phones[men3m]=02324323
        // url?phones[k]=v
        //[HttpGet]
        //public IActionResult pri_dict([FromQuery] Dictionary<string, string> phones)
        //{
        //    return View("binding", new PridictViewModel() { phones = phones });
        //}

        // url
        public IActionResult test_obj(CreateDeptViewModel d)
        {
            return View("binding", d);
        }


    }
}
