using Microsoft.AspNetCore.Mvc;
using TaskManagementSystem.Data;
using TaskManagementSystem.Models;
using TaskManagementSystem.ViewModels;

namespace TaskManagementSystem.Controllers
{
    public class ProjectsController : Controller
    {
        private readonly AppDbContext _context;

        public ProjectsController(AppDbContext context)
        {
            _context = context;
        }

        // =========================
        // PROJECT LIST
        // =========================

        public IActionResult Index(
            string? search,
            string? status,
            string? priority,
            string? deadlineFilter,
            string? sortOrder)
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

            var projects = _context.Projects
                .Where(p => p.UserID == userId.Value);

            // Search by project name
            if (!string.IsNullOrWhiteSpace(search))
            {
                projects = projects.Where(p =>
                    p.ProjectName.Contains(search));
            }

            // Filter by status
            if (!string.IsNullOrWhiteSpace(status))
            {
                projects = projects.Where(p =>
                    p.Status == status);
            }

            // Filter by priority
            if (!string.IsNullOrWhiteSpace(priority))
            {
                projects = projects.Where(p =>
                    p.Priority == priority);
            }

            // Filter by deadline
            if (deadlineFilter == "overdue")
            {
                projects = projects.Where(p =>
                    p.Deadline.Date < DateTime.Today &&
                    p.Status != "Completed");
            }
            else if (deadlineFilter == "upcoming")
            {
                projects = projects.Where(p =>
                    p.Deadline.Date >= DateTime.Today &&
                    p.Status != "Completed");
            }

            // Sorting
            if (sortOrder == "deadline")
            {
                projects = projects.OrderBy(p => p.Deadline);
            }
            else if (sortOrder == "name")
            {
                projects = projects.OrderBy(p => p.ProjectName);
            }
            else if (sortOrder == "priority")
            {
                projects = projects.OrderBy(p => p.Priority);
            }

            var projectList = projects.ToList();

            return View(projectList);
        }

        // =========================
        // CREATE
        // =========================

        [HttpGet]
        public IActionResult Create()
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

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(ProjectViewModel model)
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

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            if (model.Status != "Not Started" &&
                model.Status != "In Progress" &&
                model.Status != "Completed")
            {
                ModelState.AddModelError(
                    "Status",
                    "Invalid project status."
                );

                return View(model);
            }

            if (model.Priority != "Low" &&
                model.Priority != "Medium" &&
                model.Priority != "High")
            {
                ModelState.AddModelError(
                    "Priority",
                    "Invalid project priority."
                );

                return View(model);
            }

            if (string.IsNullOrWhiteSpace(model.ProjectName))
            {
                ModelState.AddModelError(
                    "ProjectName",
                    "Project name cannot be empty."
                );

                return View(model);
            }

            var project = new Project
            {
                UserID = userId.Value,

                ProjectName =
                    model.ProjectName.Trim(),

                Description =
                    string.IsNullOrWhiteSpace(model.Description)
                        ? null
                        : model.Description.Trim(),

                Deadline =
                    model.Deadline!.Value,

                Priority = model.Priority,

                Status = model.Status,

                CreatedDate = DateTime.Now
            };

            _context.Projects.Add(project);

            _context.SaveChanges();

            TempData["SuccessMessage"] =
                "Project created successfully!";

            return RedirectToAction(
                nameof(Index)
            );
        }

        // =========================
        // DETAILS
        // =========================

        [HttpGet]
        public IActionResult Details(int id)
        {
            int? currentUserId =
                HttpContext.Session.GetInt32("UserID");

            if (currentUserId == null)
            {
                return RedirectToAction(
                    "Login",
                    "Account"
                );
            }

            var project = _context.Projects
                .FirstOrDefault(p =>
                    p.ProjectID == id &&
                    p.UserID == currentUserId.Value);

            if (project == null)
            {
                return NotFound();
            }

            return View(project);
        }

        // =========================
        // EDIT
        // =========================

        [HttpGet]
        public IActionResult Edit(int id)
        {
            int? currentUserId =
                HttpContext.Session.GetInt32("UserID");

            if (currentUserId == null)
            {
                return RedirectToAction(
                    "Login",
                    "Account"
                );
            }

            var project = _context.Projects
                .FirstOrDefault(p =>
                    p.ProjectID == id &&
                    p.UserID == currentUserId.Value);

            if (project == null)
            {
                return NotFound();
            }

            return View(project);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Project model)
        {
            int? currentUserId =
                HttpContext.Session.GetInt32("UserID");

            if (currentUserId == null)
            {
                return RedirectToAction(
                    "Login",
                    "Account"
                );
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var project = _context.Projects
                .FirstOrDefault(p =>
                    p.ProjectID == model.ProjectID &&
                    p.UserID == currentUserId.Value);

            if (project == null)
            {
                return NotFound();
            }

            // A project deadline cannot be earlier
            // than an existing task due date.
            bool hasInvalidTasks = _context.Tasks
                .Any(t =>
                    t.ProjectID == project.ProjectID &&
                    t.DueDate.Date > model.Deadline.Date);

            if (hasInvalidTasks)
            {
                ModelState.AddModelError(
                    "Deadline",
                    "Project deadline cannot be earlier than an existing task due date."
                );

                return View(model);
            }

            if (model.Status != "Not Started" &&
                model.Status != "In Progress" &&
                model.Status != "Completed")
            {
                ModelState.AddModelError(
                    "Status",
                    "Invalid project status."
                );

                return View(model);
            }

            if (model.Priority != "Low" &&
                model.Priority != "Medium" &&
                model.Priority != "High")
            {
                ModelState.AddModelError(
                    "Priority",
                    "Invalid project priority."
                );

                return View(model);
            }

            if (string.IsNullOrWhiteSpace(model.ProjectName))
            {
                ModelState.AddModelError(
                    "ProjectName",
                    "Project name cannot be empty."
                );

                return View(model);
            }

            project.ProjectName =
                model.ProjectName.Trim();

            project.Description =
                string.IsNullOrWhiteSpace(model.Description)
                    ? null
                    : model.Description.Trim();

            project.Deadline =
                model.Deadline;

            project.Priority =
                model.Priority;

            project.Status =
                model.Status;

            _context.SaveChanges();

            TempData["SuccessMessage"] =
                "Project updated successfully!";

            return RedirectToAction(
                "Details",
                new { id = project.ProjectID }
            );
        }

        // =========================
        // DELETE
        // =========================

        [HttpGet]
        public IActionResult Delete(int id)
        {
            int? currentUserId =
                HttpContext.Session.GetInt32("UserID");

            if (currentUserId == null)
            {
                return RedirectToAction(
                    "Login",
                    "Account"
                );
            }

            var project = _context.Projects
                .FirstOrDefault(p =>
                    p.ProjectID == id &&
                    p.UserID == currentUserId.Value);

            if (project == null)
            {
                return NotFound();
            }

            return View(project);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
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

            var project = _context.Projects
                .FirstOrDefault(p =>
                    p.ProjectID == id &&
                    p.UserID == userId.Value);

            if (project == null)
            {
                return NotFound();
            }

            // Do not delete projects
            // that still contain incomplete tasks.
            bool hasIncompleteTasks =
                _context.Tasks.Any(t =>
                    t.ProjectID == project.ProjectID &&
                    t.Status != "Completed");

            if (hasIncompleteTasks)
            {
                TempData["ErrorMessage"] =
                    "This project cannot be deleted because it has incomplete tasks.";

                return RedirectToAction(
                    nameof(Index)
                );
            }

            // Delete completed child tasks first.
            var projectTasks = _context.Tasks
                .Where(t =>
                    t.ProjectID == project.ProjectID)
                .ToList();

            _context.Tasks.RemoveRange(
                projectTasks
            );

            _context.Projects.Remove(project);

            _context.SaveChanges();

            TempData["SuccessMessage"] =
                "Project deleted successfully.";

            return RedirectToAction(
                nameof(Index)
            );
        }
    }
}