using Car_Rental_Management.Data;
using Car_Rental_Management.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using System.Linq;
using System.Threading.Tasks;

namespace Car_Rental_Management.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _db;

        public AccountController(ApplicationDbContext db)
        {
            _db = db;
        }

        // ===== GET: Account/Login =====
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        // ===== POST: Account/Login =====
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Login(string email, string password)
        {
            email = email?.Trim();
            password = password?.Trim();

            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                ViewBag.Error = "Please enter both email and password.";
                return View();
            }

            // ===== Check Admin =====
            var admin = _db.Admins.FirstOrDefault(a => a.Email == email && a.Password == password);
            if (admin != null)
            {
                HttpContext.Session.SetInt32("UserId", admin.AdminId);
                HttpContext.Session.SetString("Role", "Admin");
                HttpContext.Session.SetString("UserName", admin.Username);
                return RedirectToAction("Index", "AdminDashboard");
            }

            // ===== Check Staff =====
            var staff = _db.Staffs.FirstOrDefault(s => s.Email == email && s.Password == password);
            if (staff != null)
            {
                HttpContext.Session.SetInt32("UserId", staff.StaffId);
                HttpContext.Session.SetString("Role", "Staff");
                HttpContext.Session.SetString("UserName", staff.Username);
                return RedirectToAction("Index", "StaffDashboard");
            }

            // ===== Check Customer =====
            var customer = _db.Customers.FirstOrDefault(c => c.Email == email && c.Password == password);
            if (customer != null)
            {
                HttpContext.Session.SetInt32("CustomerId", customer.CustomerId);
                HttpContext.Session.SetString("Role", "Customer");
                HttpContext.Session.SetString("CustomerName", customer.Username);
                return RedirectToAction("ViewCars", "Customer");
            }

            // ===== Invalid Login =====
            ViewBag.Error = "Invalid email or password!";
            return View();
        }

        // ===== GET: Account/Register =====
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        // ===== POST: Account/Register =====
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(Customer customer)
        {
            if (!ModelState.IsValid)
            {
                return View(customer);
            }

            // Check if email already exists
            var existingCustomer = _db.Customers.FirstOrDefault(c => c.Email == customer.Email);
            if (existingCustomer != null)
            {
                ViewBag.Error = "Email already registered!";
                return View(customer);
            }

            _db.Customers.Add(customer);
            await _db.SaveChangesAsync();

            // Auto-login after registration for Customer
            HttpContext.Session.SetInt32("CustomerId", customer.CustomerId);
            HttpContext.Session.SetString("Role", "Customer");
            HttpContext.Session.SetString("CustomerName", customer.Username);

            return RedirectToAction("ViewCars", "Customer");
        }

        // ===== Logout =====
        [HttpGet]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}