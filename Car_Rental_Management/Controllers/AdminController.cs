using Car_Rental_Management.Data;
using Car_Rental_Management.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using System.Linq;
using System.Threading.Tasks;

namespace Car_Rental_Management.Controllers
{
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _db;

        public AdminController(ApplicationDbContext db)
        {
            _db = db;
        }

        // ================= Dashboard / List Admins =================
        public IActionResult Index()
        {
            if (HttpContext.Session.GetString("Role") != "Admin")
            {
                return RedirectToAction("Login", "Account");
            }

            var adminList = _db.Admins.ToList();
            return View(adminList);
        }

        // ================= Create =================
        public IActionResult Create()
        {
            if (HttpContext.Session.GetString("Role") != "Admin")
            {
                return RedirectToAction("Login", "Account");
            }

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Admin admin)
        {
            if (HttpContext.Session.GetString("Role") != "Admin")
            {
                return RedirectToAction("Login", "Account");
            }

            if (ModelState.IsValid)
            {
                var existing = _db.Admins.FirstOrDefault(a => a.Email == admin.Email);
                if (existing != null)
                {
                    ViewBag.Error = "Email already registered!";
                    return View(admin);
                }

                _db.Admins.Add(admin);
                await _db.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            return View(admin);
        }

        // ================= Edit =================
        public IActionResult Edit(int id)
        {
            if (HttpContext.Session.GetString("Role") != "Admin")
            {
                return RedirectToAction("Login", "Account");
            }

            var admin = _db.Admins.FirstOrDefault(a => a.AdminId == id);
            if (admin == null) return NotFound();

            return View(admin);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Admin admin)
        {
            if (HttpContext.Session.GetString("Role") != "Admin")
            {
                return RedirectToAction("Login", "Account");
            }

            if (id != admin.AdminId) return BadRequest();

            if (ModelState.IsValid)
            {
                var existing = _db.Admins.FirstOrDefault(a => a.AdminId == id);
                if (existing == null) return NotFound();

                existing.Username = admin.Username;
                existing.Email = admin.Email;
                existing.Password = admin.Password;

                await _db.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            return View(admin);
        }

        // ================= Delete =================
        public IActionResult Delete(int id)
        {
            if (HttpContext.Session.GetString("Role") != "Admin")
            {
                return RedirectToAction("Login", "Account");
            }

            var admin = _db.Admins.FirstOrDefault(a => a.AdminId == id);
            if (admin == null) return NotFound();

            return View(admin);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (HttpContext.Session.GetString("Role") != "Admin")
            {
                return RedirectToAction("Login", "Account");
            }

            var admin = _db.Admins.FirstOrDefault(a => a.AdminId == id);
            if (admin == null) return NotFound();

            _db.Admins.Remove(admin);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // ================= Details =================
        public IActionResult Details(int id)
        {
            if (HttpContext.Session.GetString("Role") != "Admin")
            {
                return RedirectToAction("Login", "Account");
            }

            var admin = _db.Admins.FirstOrDefault(a => a.AdminId == id);
            if (admin == null) return NotFound();

            return View(admin);
        }
    }
}
