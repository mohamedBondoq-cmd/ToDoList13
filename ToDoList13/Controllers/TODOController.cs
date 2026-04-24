using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ToDoList13.DataAccesses;
using ToDoList13.Models;

namespace ToDoList13.Controllers
{

    public class TODOController : Controller
    {
        ApplicationDbContext _context = new ApplicationDbContext();
        public IActionResult Index()
        {
            var tODOs = _context.Tasks.AsQueryable();

            return View(tODOs.AsEnumerable());
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(TODO task, IFormFile file11)
        {
            if (file11 != null)
            {
                var FileName = Guid.NewGuid().ToString() + "-" + file11.FileName;
                var Filepath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\assets", FileName);
                using (var stream = System.IO.File.Create(Filepath))
                {
                    file11.CopyTo(stream);
                }
                task.File = FileName;
            }
            _context.Tasks.Add(task);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        public IActionResult GetName()
        {
            return View();
        }
        [HttpPost]
        public IActionResult GetName(string Name)
        {
            Models.User u = new Models.User() { Name = Name };
            _context.Users.Add(u);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
