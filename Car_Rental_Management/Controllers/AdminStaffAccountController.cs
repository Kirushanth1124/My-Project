using Car_Rental_Management.Data;
using Microsoft.AspNetCore.Mvc;

namespace Car_Rental_Management.Controllers
{
    public class AdminStaffAccountController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminStaffAccountController(ApplicationDbContext context)
        {
            _context = context;
        }

        // 🔹 GET: Login Page
        public IActionResult Login()
        {
            return View();
        }

        // 🔹 POST: Login
        [HttpPost]
        public IActionResult Login(string username, string password)
        {
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                ViewBag.Error = "Username and Password are required.";
                return View();
            }

            // Check User in DB
            var user = _context.Users.FirstOrDefault(u => u.Username == username && u.Password == password);

            if (user == null)
            {
                ViewBag.Error = "Invalid username or password.";
                return View();
            }

            // Allow only Admin and Staff
            if (user.Role != "Admin" && user.Role != "Staff")
            {
                ViewBag.Error = "Access denied. Only Admin and Staff can login.";
                return View();
            }

            // Store Session
            HttpContext.Session.SetInt32("UserId", user.UserId);
            HttpContext.Session.SetString("Username", user.Username);
            HttpContext.Session.SetString("Role", user.Role);

            // Redirect Based on Role
            if (user.Role == "Admin")
                return RedirectToAction("Index", "AdminDashboard");
            else if (user.Role == "Staff")
                return RedirectToAction("Index", "StaffDashboard");

            return View();
        }

        // 🔹 Logout
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login", "AdminStaffAccount");
        }
    }
}
