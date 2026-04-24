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
            return RedirectToAction(nameof(Index));
        }
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var task = _context.Tasks.FirstOrDefault(t => t.Id == id);
            if (task == null)
            {
                return NotFound();
            }
            return View(task);
        }

        [HttpPost]
        public IActionResult Edit(TODO task, IFormFile file11)
        {
            var existingTask = _context.Tasks.FirstOrDefault(t => t.Id == task.Id);
            if (existingTask == null)
            {
                return NotFound();
            }

            if (file11 != null)
            {
                var FileName = Guid.NewGuid().ToString() + "-" + file11.FileName;
                var Filepath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\assets", FileName);
                using (var stream = System.IO.File.Create(Filepath))
                {
                    file11.CopyTo(stream);
                }
                existingTask.File = FileName;
            }

            existingTask.Title = task.Title;
            existingTask.Description = task.Description;
            existingTask.DeadLine = task.DeadLine;

            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
       
        public IActionResult Delete(int id, IFormFile file)
        {
            var task = _context.Tasks.FirstOrDefault(b => b.Id == id);
            if (task == null)
            {
                return NotFound();
            }
            var OldPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "assets", task.File);

            if (System.IO.File.Exists(OldPath))
            {
                System.IO.File.Delete(OldPath);
            }
            _context.Tasks.Remove(task);
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }


    }
}