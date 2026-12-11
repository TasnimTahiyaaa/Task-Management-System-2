using Microsoft.AspNetCore.Mvc;
using TaskManagementSystem.Data;
using TaskManagementSystem.Helpers;
using TaskManagementSystem.Models;
using TaskManagementSystem.ViewModels;

namespace TaskManagementSystem.Controllers
{
    public class ProfileController : Controller
    {
        private readonly AppDbContext _context;

        public ProfileController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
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

            var user = _context.UserInfo
                .FirstOrDefault(u =>
                    u.UserID == userId.Value);

            if (user == null)
            {
                return NotFound();
            }

            return View(user);
        }

        [HttpGet]
        public IActionResult Edit()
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

            var user = _context.UserInfo
                .FirstOrDefault(u =>
                    u.UserID == userId.Value);

            if (user == null)
            {
                return NotFound();
            }

            return View(user);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(UserInfo model)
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

            if (model.UserID != userId.Value)
            {
                return Unauthorized();
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = _context.UserInfo
                .FirstOrDefault(u =>
                    u.UserID == userId.Value);

            if (user == null)
            {
                return NotFound();
            }

            string normalizedEmail =
    model.Email.Trim().ToLower();

            bool emailExists = _context.UserInfo
     .Any(u =>
         u.Email.ToLower() == normalizedEmail &&
         u.UserID != userId.Value);

            if (emailExists)
            {
                ModelState.AddModelError(
                    "Email",
                    "This email is already registered."
                );

                return View(model);
            }

            user.Name = model.Name.Trim();
            user.Email = normalizedEmail;
            user.DateOfBirth = model.DateOfBirth;

            _context.SaveChanges();

            HttpContext.Session.SetString(
                "UserName",
                user.Name
            );

            TempData["SuccessMessage"] =
                "Profile updated successfully!";

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult ChangePassword()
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
        public IActionResult ChangePassword(
    ChangePasswordViewModel model)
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

            var user = _context.UserInfo
                .FirstOrDefault(u =>
                    u.UserID == userId.Value);

            if (user == null)
            {
                return NotFound();
            }

            byte[] storedHash =
                Convert.FromBase64String(user.PasswordHash);

            byte[] storedSalt =
                Convert.FromBase64String(user.PasswordSalt);

            using (var hmac = new System.Security.Cryptography.HMACSHA512(storedSalt))
            {
                byte[] currentPasswordHash =
                    hmac.ComputeHash(
                        System.Text.Encoding.UTF8.GetBytes(
                            model.CurrentPassword
                        )
                    );

                if (!System.Security.Cryptography.CryptographicOperations
                    .FixedTimeEquals(
                        currentPasswordHash,
                        storedHash))
                {
                    ModelState.AddModelError(
                        "CurrentPassword",
                        "Current password is incorrect."
                    );

                    return View(model);
                }
            }

            PasswordHelper.CreatePasswordHash(
                model.NewPassword,
                out byte[] newHash,
                out byte[] newSalt
            );

            user.PasswordHash =
                Convert.ToBase64String(newHash);

            user.PasswordSalt =
                Convert.ToBase64String(newSalt);

            _context.SaveChanges();

            TempData["SuccessMessage"] =
                "Password changed successfully!";

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult DeleteAccount()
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
        public IActionResult DeleteAccount(
    DeleteAccountViewModel model)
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

            var user = _context.UserInfo
                .FirstOrDefault(u =>
                    u.UserID == userId.Value);

            if (user == null)
            {
                return NotFound();
            }

            byte[] storedHash =
                Convert.FromBase64String(user.PasswordHash);

            byte[] storedSalt =
                Convert.FromBase64String(user.PasswordSalt);

            using (var hmac =
                   new System.Security.Cryptography.HMACSHA512(
                       storedSalt))
            {
                byte[] enteredPasswordHash =
                    hmac.ComputeHash(
                        System.Text.Encoding.UTF8.GetBytes(
                            model.Password
                        )
                    );

                if (!System.Security.Cryptography
                        .CryptographicOperations
                        .FixedTimeEquals(
                            enteredPasswordHash,
                            storedHash))
                {
                    ModelState.AddModelError(
                        "Password",
                        "Incorrect password."
                    );

                    return View(model);
                }
            }

            var projects = _context.Projects
                .Where(p => p.UserID == userId.Value)
                .ToList();

            var projectIds = projects
                .Select(p => p.ProjectID)
                .ToList();

            var tasks = _context.Tasks
                .Where(t => projectIds.Contains(t.ProjectID))
                .ToList();

            _context.Tasks.RemoveRange(tasks);
            _context.Projects.RemoveRange(projects);
            _context.UserInfo.Remove(user);

            _context.SaveChanges();

            HttpContext.Session.Clear();

            TempData["SuccessMessage"] =
                "Your account has been deleted successfully.";

            return RedirectToAction(
                "Index",
                "Home"
            );
        }
    }
}