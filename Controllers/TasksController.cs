using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TaskManagementSystem.Data;
using TaskManagementSystem.Models;
using TaskManagementSystem.ViewModels;

namespace TaskManagementSystem.Controllers
{
    public class TasksController : Controller
    {
        private readonly AppDbContext _context;

        public TasksController(AppDbContext context)
        {
            _context = context;
        }

        // =========================
        // TASK LIST
        // =========================

        public IActionResult Index(
            string? search,
            string? status,
            string? priority,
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

            var tasks = _context.Tasks
                .Include(t => t.Project)
                .Where(t =>
                    t.Project!.UserID ==
                    userId.Value);

            // Search
            if (!string.IsNullOrWhiteSpace(search))
            {
                tasks = tasks.Where(t =>
                    t.TaskTitle.Contains(search));
            }

            // Status filter
            if (!string.IsNullOrWhiteSpace(status))
            {
                tasks = tasks.Where(t =>
                    t.Status == status);
            }

            // Priority filter
            if (!string.IsNullOrWhiteSpace(priority))
            {
                tasks = tasks.Where(t =>
                    t.Priority == priority);
            }

            // Sorting
            if (sortOrder == "dueDate")
            {
                tasks = tasks.OrderBy(
                    t => t.DueDate);
            }
            else if (sortOrder == "priority")
            {
                tasks = tasks.OrderBy(
                    t => t.Priority);
            }
            else if (sortOrder == "title")
            {
                tasks = tasks.OrderBy(
                    t => t.TaskTitle);
            }

            var taskList =
                tasks.ToList();

            return View(taskList);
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

            var task = _context.Tasks
                .Include(t => t.Project)
                .FirstOrDefault(t =>
                    t.TaskID == id &&
                    t.Project!.UserID ==
                        currentUserId.Value);

            if (task == null)
            {
                return NotFound();
            }

            return View(task);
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

            var task = _context.Tasks
                .Include(t => t.Project)
                .FirstOrDefault(t =>
                    t.TaskID == id &&
                    t.Project!.UserID ==
                        currentUserId.Value);

            if (task == null)
            {
                return NotFound();
            }

            var model = new TaskViewModel
            {
                TaskID = task.TaskID,
                TaskTitle = task.TaskTitle,
                Description = task.Description,
                DueDate = task.DueDate,
                Priority = task.Priority,
                Status = task.Status,
                ProjectID = task.ProjectID
            };

            var projects = _context.Projects
                .Where(p =>
                    p.UserID ==
                    currentUserId.Value)
                .ToList();

            ViewBag.Projects =
                new SelectList(
                    projects,
                    "ProjectID",
                    "ProjectName",
                    task.ProjectID
                );

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(
            TaskViewModel model)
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
                var projects =
                    _context.Projects
                        .Where(p =>
                            p.UserID ==
                            currentUserId.Value)
                        .ToList();

                ViewBag.Projects =
                    new SelectList(
                        projects,
                        "ProjectID",
                        "ProjectName",
                        model.ProjectID
                    );

                return View(model);
            }

            var task = _context.Tasks
                .Include(t => t.Project)
                .FirstOrDefault(t =>
                    t.TaskID == model.TaskID &&
                    t.Project!.UserID ==
                        currentUserId.Value);

            if (task == null)
            {
                return NotFound();
            }

            // Verify selected project
            // belongs to current user.
            var project = _context.Projects
                .FirstOrDefault(p =>
                    p.ProjectID ==
                        model.ProjectID!.Value &&
                    p.UserID ==
                        currentUserId.Value);

            if (project == null)
            {
                ModelState.AddModelError(
                    "ProjectID",
                    "The selected project is invalid."
                );

                LoadProjects(
                    currentUserId.Value,
                    model.ProjectID
                );

                return View(model);
            }

            // Validate task status.
            if (model.Status != "To Do" &&
                model.Status != "In Progress" &&
                model.Status != "Completed")
            {
                ModelState.AddModelError(
                    "Status",
                    "Invalid task status."
                );

                LoadProjects(
                    currentUserId.Value,
                    model.ProjectID
                );

                return View(model);
            }

            // Validate task priority.
            if (model.Priority != "Low" &&
                model.Priority != "Medium" &&
                model.Priority != "High")
            {
                ModelState.AddModelError(
                    "Priority",
                    "Invalid task priority."
                );

                LoadProjects(
                    currentUserId.Value,
                    model.ProjectID
                );

                return View(model);
            }

            // Task cannot extend beyond project deadline.
            if (model.DueDate!.Value.Date >
                project.Deadline.Date)
            {
                ModelState.AddModelError(
                    "DueDate",
                    "Task due date cannot be later than the project deadline."
                );

                LoadProjects(
                    currentUserId.Value,
                    model.ProjectID
                );

                return View(model);
            }

            // Empty/whitespace task title.
            if (string.IsNullOrWhiteSpace(
                model.TaskTitle))
            {
                ModelState.AddModelError(
                    "TaskTitle",
                    "Task title cannot be empty."
                );

                LoadProjects(
                    currentUserId.Value,
                    model.ProjectID
                );

                return View(model);
            }

            task.ProjectID =
                model.ProjectID.Value;

            task.TaskTitle =
                model.TaskTitle.Trim();

            task.Description =
                string.IsNullOrWhiteSpace(
                    model.Description)
                    ? null
                    : model.Description.Trim();

            task.DueDate =
                model.DueDate.Value;

            task.Priority =
                model.Priority;

            task.Status =
                model.Status;

            _context.SaveChanges();

            TempData["SuccessMessage"] =
                "Task updated successfully!";

            return RedirectToAction(
                "Details",
                new { id = task.TaskID }
            );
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

            LoadProjects(
                userId.Value,
                null
            );

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(
            TaskViewModel model)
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
                LoadProjects(
                    userId.Value,
                    model.ProjectID
                );

                return View(model);
            }

            // Verify selected project
            // belongs to current user.
            var project = _context.Projects
                .FirstOrDefault(p =>
                    p.ProjectID ==
                        model.ProjectID!.Value &&
                    p.UserID ==
                        userId.Value);

            if (project == null)
            {
                ModelState.AddModelError(
                    "ProjectID",
                    "The selected project is invalid."
                );

                LoadProjects(
                    userId.Value,
                    model.ProjectID
                );

                return View(model);
            }

            // Task cannot extend beyond
            // project deadline.
            if (model.DueDate!.Value.Date >
                project.Deadline.Date)
            {
                ModelState.AddModelError(
                    "DueDate",
                    "Task due date cannot be later than the project deadline."
                );

                LoadProjects(
                    userId.Value,
                    model.ProjectID
                );

                return View(model);
            }

            // Validate task status.
            if (model.Status != "To Do" &&
                model.Status != "In Progress" &&
                model.Status != "Completed")
            {
                ModelState.AddModelError(
                    "Status",
                    "Invalid task status."
                );

                LoadProjects(
                    userId.Value,
                    model.ProjectID
                );

                return View(model);
            }

            // Validate task priority.
            if (model.Priority != "Low" &&
                model.Priority != "Medium" &&
                model.Priority != "High")
            {
                ModelState.AddModelError(
                    "Priority",
                    "Invalid task priority."
                );

                LoadProjects(
                    userId.Value,
                    model.ProjectID
                );

                return View(model);
            }

            // Empty/whitespace task title.
            if (string.IsNullOrWhiteSpace(
                model.TaskTitle))
            {
                ModelState.AddModelError(
                    "TaskTitle",
                    "Task title cannot be empty."
                );

                LoadProjects(
                    userId.Value,
                    model.ProjectID
                );

                return View(model);
            }

            var task = new TaskItem
            {
                ProjectID =
                    model.ProjectID.Value,

                TaskTitle =
                    model.TaskTitle.Trim(),

                Description =
                    string.IsNullOrWhiteSpace(
                        model.Description)
                        ? null
                        : model.Description.Trim(),

                DueDate =
                    model.DueDate.Value,

                Priority =
                    model.Priority,

                Status =
                    model.Status,

                CreatedDate =
                    DateTime.Now
            };

            _context.Tasks.Add(task);

            _context.SaveChanges();

            TempData["SuccessMessage"] =
                "Task created successfully!";

            return RedirectToAction(
                nameof(Index)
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

            var task = _context.Tasks
                .Include(t => t.Project)
                .FirstOrDefault(t =>
                    t.TaskID == id &&
                    t.Project!.UserID ==
                        currentUserId.Value);

            if (task == null)
            {
                return NotFound();
            }

            return View(task);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(
            int id)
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

            var task = _context.Tasks
                .FirstOrDefault(t =>
                    t.TaskID == id &&
                    t.Project!.UserID ==
                        userId.Value);

            if (task == null)
            {
                return NotFound();
            }

            _context.Tasks.Remove(task);

            _context.SaveChanges();

            TempData["SuccessMessage"] =
                "Task deleted successfully!";

            return RedirectToAction(
                nameof(Index)
            );
        }

        // =========================
        // HELPER
        // =========================

        private void LoadProjects(
            int userId,
            int? selectedProjectId)
        {
            var projects = _context.Projects
                .Where(p =>
                    p.UserID == userId)
                .ToList();

            ViewBag.Projects =
                new SelectList(
                    projects,
                    "ProjectID",
                    "ProjectName",
                    selectedProjectId
                );
        }
    }
}