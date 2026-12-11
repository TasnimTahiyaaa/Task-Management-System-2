using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskManagementSystem.Data;
using TaskManagementSystem.ViewModels;
using TaskManagementSystem.Helpers;
using TaskManagementSystem.Models;

namespace TaskManagementSystem.Controllers
{
    public class AccountController : Controller
    {
        private readonly AppDbContext _context;

        public AccountController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Register(RegisterViewModel model)
        {
            // Check validation
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            if (model.DateOfBirth!.Value.Date > DateTime.Today)
            {
                ModelState.AddModelError(
                    "DateOfBirth",
                    "Date of birth cannot be in the future."
                );

                return View(model);
            }

            string normalizedEmail = model.Email.Trim().ToLower();

            // Check duplicate email
            bool emailExists = _context.UserInfo
    .Any(user =>
        user.Email.ToLower() == normalizedEmail);

            if (emailExists)
            {
                ModelState.AddModelError(
                    "Email",
                    "This email is already registered."
                );

                return View(model);
            }

            // Generate password hash and salt
            PasswordHelper.CreatePasswordHash(
                model.Password,
                out byte[] passwordHash,
                out byte[] passwordSalt
            );

            // Create UserInfo object
            var newUser = new UserInfo
            {
                Name = model.Name.Trim(),
                Email = normalizedEmail,
                DateOfBirth = model.DateOfBirth!.Value,

                PasswordHash = Convert.ToBase64String(passwordHash),
                PasswordSalt = Convert.ToBase64String(passwordSalt),

                CreatedDate = DateTime.Now
            };

            // Add user
            _context.UserInfo.Add(newUser);

            // Save to SQL Server
            _context.SaveChanges();

            TempData["SuccessMessage"] =
                "Account created successfully!";

            return RedirectToAction(nameof(Register));
        }


        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Login(LoginViewModel model)
        {
            // Step 1: Check model validation
            if (!ModelState.IsValid)
            {
                return View(model);
            }


            // Step 2: Find user by email
            var user = _context.UserInfo
                .FirstOrDefault(u => u.Email == model.Email);


            // Step 3: Check if email exists
            if (user == null)
            {
                ModelState.AddModelError(
                    "",
                    "Invalid email or password."
                );

                return View(model);
            }


            // Step 4: Convert stored hash and salt
            // from Base64 string back to byte arrays
            byte[] storedPasswordHash =
                Convert.FromBase64String(user.PasswordHash);

            byte[] storedPasswordSalt =
                Convert.FromBase64String(user.PasswordSalt);


            // Step 5: Verify entered password
            bool isPasswordCorrect =
                PasswordHelper.VerifyPasswordHash(
                    model.Password,
                    storedPasswordHash,
                    storedPasswordSalt
                );


            // Step 6: Wrong password
            if (!isPasswordCorrect)
            {
                ModelState.AddModelError(
                    "",
                    "Invalid email or password."
                );

                return View(model);
            }


            

            HttpContext.Session.SetInt32(
                "UserID",
                user.UserID
            );

            HttpContext.Session.SetString(
                "UserName",
                user.Name
            );


            return RedirectToAction(
                "Index",
                "Dashboard"
            );
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();

            return RedirectToAction(
                "Index",
                "Home"
            );
        }
    }
}