using ELearning_Management_System.Models;
using ELearning_Management_System.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace ELearning_Management_System.Controllers
{
    public class StudentsController : Controller
    {
        private readonly MiniLMSContext miniLMSContext;

        public StudentsController(MiniLMSContext miniLMSContext)
        {
            this.miniLMSContext = miniLMSContext;
        }

        //[HttpGet]
        //public IActionResult GetStudents()
        //{
        //    var students = miniLMSContext.Students.ToList();
        //    return View("ShowStudents", students);
        //}

        //[HttpGet]
        //public IActionResult GetStudents()
        //{
        //    string msg = "hello world";
        //    int temp = 33;
        //    List<string> branches = [ "Sohg", "tanta", "cairo", "alex" ];
        //    string color = "blue";

        //    // k: string, v: object
        //    ViewData["Msg"] = msg;
        //    ViewData["Temp"] = temp;
        //    ViewBag.Color = color;
        //    ViewData["Branches"] = branches;

        //    ViewBag.Msg = "hello";
        //    ViewData["Color"] = "red";

        //    var students = miniLMSContext.Students.ToList();
        //    return View("ShowStudents", students);
        //}


        [HttpGet]
        public IActionResult GetStudents()
        {
            string msg = "hello world";
            string color = "blue";

            var students = miniLMSContext.Students.ToList();

            //var users = miniLMSContext.Users.Where(s=>s.user)

            List<GetStudentViewModel> studentsVM = new();
            foreach(var st in students)
            {
                studentsVM.Add(new GetStudentViewModel(){
                    Name = st.Name,
                    Email = st.Email,
                    Address = st.Address,
                    Id = st.Id,
                    PhoneNumber = st.PhoneNumber,
                    ImageUrl = st.ImageUrl
                });
            }

            return View("ShowStudents", new GetStudentsVM()
            {
                StudentViewModel = studentsVM,
                Color = color,
                Msg = msg
            });
        }

        // ViewData
        // ViewBag
        // ViewModel


        [HttpGet]
        public IActionResult Session()
        {
            // Session
            var count = HttpContext.Session.GetInt32("Count") ?? 0;
            HttpContext.Session.SetInt32("Count", ++count);
            return Ok(count);
        }

        [HttpGet]
        public IActionResult Cookie()
        {
            // Session
            var count = int.Parse(HttpContext.Request.Cookies["Count"] ?? "0");
            count++;
            var cookieOptions = new CookieOptions()
            {
                Expires = DateTimeOffset.UtcNow.AddMonths(2),
                IsEssential = true,
                HttpOnly = true
            };
            HttpContext.Response.Cookies.Append("Count", count.ToString(), cookieOptions);
            return Ok(count);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View("AddNewStudent");
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateStudentViewModel studentViewModel)
        {
            if (!ModelState.IsValid) { 

                return View("AddNewStudent", studentViewModel);
            }
            await miniLMSContext.Students.AddAsync(new Student()
            {
                Name = studentViewModel.StName,
                Address = studentViewModel.StAddress,
                Email = studentViewModel.StEmail,
                PhoneNumber = studentViewModel.StPhoneNumber,
                CreatedAt = DateTime.UtcNow,
            });
            await miniLMSContext.SaveChangesAsync();
            return RedirectToAction("GetStudents", "Students");
        }
    }
}
