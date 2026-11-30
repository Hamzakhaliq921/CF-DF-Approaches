using CodeFirstApproach.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using System.Security.Claims;

namespace CodeFirstApproach.Controllers
{
    public class HomeController : Controller
    {
        private readonly StudentDBContext stddb;

        //private readonly ILogger<HomeController> _logger;

        //public HomeController(ILogger<HomeController> logger)
        //{
        //    _logger = logger;
        //}
        public HomeController(StudentDBContext stddb)
        {
            this.stddb = stddb;
        }

        public IActionResult Index()

        {
            var studentdata=stddb.Students.ToList();
            return View(studentdata);
        }
        public IActionResult Create()

        {
            
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Student stdc)

        {
            if (ModelState.IsValid) {
                var createstd = await stddb.Students.AddAsync(stdc);
                await stddb.SaveChangesAsync();
                TempData["Success"] = "Student added successfully!";

                return RedirectToAction("Index");

            }

            return View(stdc);


        }

        public async Task<IActionResult> Details(int? id)

        {
            
            var detail =await stddb.Students.FirstOrDefaultAsync(s=>s.Id==id);
            if (detail == null)
            {
                return NotFound();
            }
            return View(detail);
        }

        public async Task<IActionResult> Delete(int? id)

        {

            var stu = await stddb.Students.FirstOrDefaultAsync(s => s.Id == id);
            if (stu == null)
            {
                return NotFound();
            }
            return View(stu);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)

        {
            var deletestd = await stddb.Students.FindAsync(id);
            if (deletestd != null)
            {
                stddb.Students.Remove(deletestd);
                await stddb.SaveChangesAsync();
                TempData["Success"] = "Student deleted successfully!";

            }
            return RedirectToAction("Index");


        }
        public async Task<IActionResult> Edit(int? id)

        {

            var stu = await stddb.Students.FirstOrDefaultAsync(s => s.Id == id);
            if (stu == null)
            {
                return NotFound();
            }
            return View(stu);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id,Student student)

        {
            if (id != student.Id)
            {
                return NotFound();
            }
            if (ModelState.IsValid)
            {
                stddb.Update(student);
                await stddb.SaveChangesAsync();
                TempData["Success"] = "Student updated successfully!";

                return RedirectToAction("Index");
            }
            return View(student);
           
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


//using CodeFirstApproach.Models;
//using Microsoft.AspNetCore.Http.HttpResults;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.EntityFrameworkCore;
//using System.Diagnostics;
//using System.Security.Claims;

//namespace CodeFirstApproach.Controllers
//{
//    public class HomeController : Controller
//    {
//        private readonly StudentDBContext stddb;

//        //private readonly ILogger<HomeController> _logger;

//        //public HomeController(ILogger<HomeController> logger)
//        //{
//        //    _logger = logger;
//        //}
//        public HomeController(StudentDBContext stddb)
//        {
//            this.stddb = stddb;
//        }

//        public IActionResult Index()

//        {
//            var studentdata = stddb.Students.ToList();
//            return View(studentdata);
//        }
//        public IActionResult Create()

//        {

//            return View();
//        }
//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> Create(Student stdc)

//        {
//            if (ModelState.IsValid)
//            {
//                var createstd = await stddb.Students.AddAsync(stdc);
//                await stddb.SaveChangesAsync();
//                TempData["Success"] = "Student added successfully!";

//                return RedirectToAction("Index");

//            }

//            return View(stdc);


//        }

//        public async Task<IActionResult> Details(int? id)

//        {

//            var detail = await stddb.Students.FirstOrDefaultAsync(s => s.Id == id);
//            if (detail == null)
//            {
//                return NotFound();
//            }
//            return View(detail);
//        }

//        public async Task<IActionResult> Delete(int? id)

//        {

//            var stu = await stddb.Students.FirstOrDefaultAsync(s => s.Id == id);
//            if (stu == null)
//            {
//                return NotFound();
//            }
//            return View(stu);
//        }
//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> Delete(int id)

//        {
//            var deletestd = await stddb.Students.FindAsync(id);
//            if (deletestd != null)
//            {
//                stddb.Students.Remove(deletestd);
//                await stddb.SaveChangesAsync();
//                TempData["Success"] = "Student deleted successfully!";

//            }
//            return RedirectToAction("Index");


//        }
//        public async Task<IActionResult> Edit(int? id)

//        {

//            var stu = await stddb.Students.FirstOrDefaultAsync(s => s.Id == id);
//            if (stu == null)
//            {
//                return NotFound();
//            }
//            return View(stu);
//        }
//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> Edit(int id, Student student)

//        {
//            if (id != student.Id)
//            {
//                return NotFound();
//            }
//            if (ModelState.IsValid)
//            {
//                stddb.Update(student);
//                await stddb.SaveChangesAsync();
//                TempData["Success"] = "Student updated successfully!";

//                return RedirectToAction("Index");
//            }
//            return View(student);

//        }

//        public IActionResult Privacy()
//        {
//            return View();
//        }

//        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
//        public IActionResult Error()
//        {
//            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
//        }
//    }
//}



//using CodeFirstApproach.Models;
//using Microsoft.AspNetCore.Http.HttpResults;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.EntityFrameworkCore;
//using System.Diagnostics;
//using System.Security.Claims;

//namespace CodeFirstApproach.Controllers
//{
//    public class HomeController : Controller
//    {
//        private readonly StudentDBContext stddb;

//        //private readonly ILogger<HomeController> _logger;

//        //public HomeController(ILogger<HomeController> logger)
//        //{
//        //    _logger = logger;
//        //}
//        public HomeController(StudentDBContext stddb)
//        {
//            this.stddb = stddb;
//        }

//        public IActionResult Index()

//        {
//            var studentdata = stddb.Students.ToList();
//            return View(studentdata);
//        }
//        public IActionResult Create()

//        {

//            return View();
//        }
//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> Create(Student stdc)

//        {
//            if (ModelState.IsValid)
//            {
//                var createstd = await stddb.Students.AddAsync(stdc);
//                await stddb.SaveChangesAsync();
//                TempData["Success"] = "Student added successfully!";

//                return RedirectToAction("Index");

//            }

//            return View(stdc);


//        }

//        public async Task<IActionResult> Details(int? id)

//        {

//            var detail = await stddb.Students.FirstOrDefaultAsync(s => s.Id == id);
//            if (detail == null)
//            {
//                return NotFound();
//            }
//            return View(detail);
//        }

//        public async Task<IActionResult> Delete(int? id)

//        {

//            var stu = await stddb.Students.FirstOrDefaultAsync(s => s.Id == id);
//            if (stu == null)
//            {
//                return NotFound();
//            }
//            return View(stu);
//        }
//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> Delete(int id)

//        {
//            var deletestd = await stddb.Students.FindAsync(id);
//            if (deletestd != null)
//            {
//                stddb.Students.Remove(deletestd);
//                await stddb.SaveChangesAsync();
//                TempData["Success"] = "Student deleted successfully!";

//            }
//            return RedirectToAction("Index");


//        }
//        public async Task<IActionResult> Edit(int? id)

//        {

//            var stu = await stddb.Students.FirstOrDefaultAsync(s => s.Id == id);
//            if (stu == null)
//            {
//                return NotFound();
//            }
//            return View(stu);
//        }
//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> Edit(int id, Student student)

//        {
//            if (id != student.Id)
//            {
//                return NotFound();
//            }
//            if (ModelState.IsValid)
//            {
//                stddb.Update(student);
//                await stddb.SaveChangesAsync();
//                TempData["Success"] = "Student updated successfully!";

//                return RedirectToAction("Index");
//            }
//            return View(student);

//        }

//        public IActionResult Privacy()
//        {
//            return View();
//        }

//        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
//        public IActionResult Error()
//        {
//            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
//        }
//    }
//}