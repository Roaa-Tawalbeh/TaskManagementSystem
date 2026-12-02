using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Metadata.Ecma335;
using TaskManagementSystem.Context;
using TaskManagementSystem.Models;

namespace TaskManagementSystem.Controllers
{
    public class TasksWebController : Controller
    {
        private readonly AppDbContext _context;

        public TasksWebController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Index(string statusFilter , int? projectId , string searchString)
        {
            var tasksQuery = _context.Tasks.Include(t => t.Project).AsQueryable();
            if(!string.IsNullOrEmpty(statusFilter))
            {
                tasksQuery = tasksQuery.Where(t => t.Status == statusFilter);
            }
            if(projectId.HasValue)
            {
                tasksQuery = tasksQuery.Where(t => t.ProjectId == projectId.Value);
            }

            if(!string.IsNullOrEmpty(searchString))
            {
                tasksQuery = tasksQuery.Where(t => t.Title.ToLower().Contains(searchString.ToLower()));
            }
            ViewBag.Projects = new SelectList(_context.Projects, "ProjectId", "Title", projectId);
            ViewBag.CurrentStatus = statusFilter;
            var tasks = await tasksQuery.ToListAsync();
            ViewBag.TotalTasks = _context.Tasks.Count();
            ViewBag.CompletedTasks = _context.Tasks.Where(t => t.Status == "Completed").Count();
            ViewBag.PendingTasks = _context.Tasks.Where(t => t.Status == "Pending").Count();
            return View(tasks);

        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            ViewBag.Projects = new SelectList(_context.Projects, "ProjectId", "Title");
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(MyTask task)
        {
            ModelState.Remove("Id");
            ModelState.Remove("CreatedAt");
            ModelState.Remove("ProjectId");
            ModelState.Remove("Project");  

            if(task.DueDate < DateOnly.FromDateTime(DateTime.Now))
            {
                ModelState.AddModelError("DueDate", "Due Date cannot be in the past!");
            }

            if (ModelState.IsValid)
            {
                task.CreatedAt = DateTime.UtcNow;
                _context.Tasks.Add(task);
                await _context.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            return View(task);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            ViewBag.Projects = new SelectList(_context.Projects, "ProjectId", "Title");
            var task = await _context.Tasks.FindAsync(id);
            if (task == null)
            {
                return NotFound();
            }
            else
            {
                return View(task);
            }
        }

        [HttpPost]
        public async Task<IActionResult> Edit(MyTask task)
        {
            ModelState.Remove("Id");
            ModelState.Remove("CreatedAt");
            ModelState.Remove("ProjectId");
            ModelState.Remove("Project");   
            if (ModelState.IsValid)
            {
                task.CreatedAt = DateTime.UtcNow;
                _context.Tasks.Update(task);
                await _context.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            else
            {
                return View(task);
            }
        }

        public async Task<IActionResult> Delete(int id)
        {
            var task = await _context.Tasks.FindAsync(id);
            if (task != null)
            {
                _context.Tasks.Remove(task);
                await _context.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            else
            {
                return NotFound();
            }
        }
        public async Task<IActionResult> ToggleStatus(int id)
        {

            var task = await _context.Tasks.FindAsync(id);
            if (task != null)
            {
                if (task.Status == "Pending")
                {
                    task.Status = "Completed";
                }

                else
                {
                    task.Status = "Pending";
                }
                await _context.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            return NotFound();
        }
    }
}