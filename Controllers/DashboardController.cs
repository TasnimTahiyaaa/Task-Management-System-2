using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskManagementSystem.Data;
using TaskManagementSystem.ViewModels;

namespace TaskManagementSystem.Controllers
{
    public class DashboardController : Controller
    {
        private readonly AppDbContext _context;
        public DashboardController(AppDbContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            int? userId =
                HttpContext.Session.GetInt32("UserID");

            if (userId == null)
            {
                return RedirectToAction(
                    "Login",
                    "Account"
                );
            }
            int currentUserId = userId.Value;

            int totalProjects = _context.Projects
    .Count(p => p.UserID == currentUserId);

            int totalTasks = _context.Tasks.Count(t => t.Project.UserID == currentUserId);
            
            int completedTasks = _context.Tasks.Count(t =>t.Project.UserID == currentUserId && t.Status == "Completed");

            int overdueTasks = _context.Tasks.Count(t =>
                      t.Project.UserID == currentUserId &&
                      t.DueDate < DateTime.Today &&
                      t.Status != "Completed"
                      );

            ViewBag.UserName =
                HttpContext.Session.GetString("UserName");

            ViewBag.TotalProjects = totalProjects;

            ViewBag.TotalTasks = totalTasks;
            ViewBag.CompletedTasks = completedTasks;
            ViewBag.OverdueTasks = overdueTasks;

            var upcomingTasks = _context.Tasks
    .Where(t =>
        t.Project.UserID == currentUserId &&
        t.Status != "Completed" &&
        t.DueDate >= DateTime.Today)
    .OrderBy(t => t.DueDate)
    .Take(5)
    .ToList();

            var myProjects = _context.Projects
               .Where(p => p.UserID == currentUserId)
               .ToList();

            var projectProgress = _context.Projects
    .Where(p => p.UserID == currentUserId)
    .Select(p => new
    {
        p.ProjectID,
        p.ProjectName,
        p.Status,
        TotalTasks = p.Tasks.Count(),
        CompletedTasks = p.Tasks.Count(t => t.Status == "Completed")
    })
    .ToList();

            var projectProgressList = projectProgress
    .Select(p => new
    {
        p.ProjectID,
        p.ProjectName,
        p.Status,
        p.TotalTasks,
        p.CompletedTasks,

        Progress = p.TotalTasks == 0
            ? 0
            : (p.CompletedTasks * 100) / p.TotalTasks
    })
    .ToList();

            ViewBag.MyProjects = myProjects;

            ViewBag.UpcomingTasks = upcomingTasks;
            ViewBag.ProjectProgress = projectProgressList;

            return View();
        }
    }
}