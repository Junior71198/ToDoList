using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using ToDoList.DataAccess;
using ToDoList.Models;
using ToDoList.ViewModel;

namespace ToDoList.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController()
        {
            _context = new ApplicationDbContext();
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Create()
        {

           
            return View();
        }

        [HttpPost]
        public IActionResult Create(ToDoTask toDoTask,IFormFile pdfFile)
        {
            var fileName = Guid.NewGuid().ToString() + "_" + pdfFile.FileName;
            var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\file\\", fileName);
            using(var stream = System.IO.File.Create(filePath))
            {
                pdfFile.CopyTo(stream);
            }

              toDoTask.FileName = fileName;

            var tasks = _context.Tasks.Add(toDoTask);
            _context.SaveChanges();
            return RedirectToAction(nameof(YourTasks));
        }


        [HttpGet]
        public IActionResult Edit(int id)
        {
            var tasks = _context.Tasks.FirstOrDefault(ts => ts.Id == id);
            if (tasks is null)
            {
                return NotFound();
            }
            return View(tasks);
        }
        [HttpPost]

        public IActionResult Edit(ToDoTask toDoTask, IFormFile pdfFile)
        {

            var fileName = Guid.NewGuid().ToString() + "_" + pdfFile.FileName;
            var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\file\\", fileName);
            using (var stream = System.IO.File.Create(filePath))
            {
                pdfFile.CopyTo(stream);
            }
            var oldPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\file\\", fileName);

            if (System.IO.File.Exists(oldPath))
            {
                System.IO.File.Delete(oldPath);
            }
            toDoTask.FileName = fileName;

            var tasks = _context.Tasks.Update(toDoTask);
            _context.SaveChanges();
            return RedirectToAction(nameof(YourTasks));
        }


        public IActionResult Delete(ToDoTask toDoTask, int id)
        {

            var tasks = _context.Tasks.FirstOrDefault(c => c.Id == id);
            if (tasks is null)
            {
                return NotFound();
            }
            var oldPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\file\\", tasks.FileName);

            if (System.IO.File.Exists(oldPath))
            {
                System.IO.File.Delete(oldPath);
            }
            _context.Tasks.Remove(tasks);
            _context.SaveChanges();
            return RedirectToAction(nameof(YourTasks));
            
        }


        public IActionResult YourTasks(DateOnly? deadLine, int page=1)
        {
            var tasks = _context.Tasks.OrderBy(t=>t.DeadLine).AsQueryable();
            if (deadLine != null)
            {     
            tasks = tasks.Where(ts => ts.DeadLine == deadLine);
            ViewBag.DeadLine = deadLine;
            }
            var TotalPages = (int)Math.Ceiling(tasks.Count() / 5.0);
            ViewBag.TotalPages = TotalPages;
            ViewBag.CurrentPage = page;
            tasks = tasks.Skip((page - 1) * 5).Take(5);

            return View(tasks.AsEnumerable());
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
