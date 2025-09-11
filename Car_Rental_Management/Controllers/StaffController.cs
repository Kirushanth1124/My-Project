using Car_Rental_Management.Data;
using Car_Rental_Management.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using System.Linq;
using System.Threading.Tasks;

namespace Car_Rental_Management.Controllers
{
    public class StaffController : Controller
    {
        private readonly ApplicationDbContext _db;

        public StaffController(ApplicationDbContext db)
        {
            _db = db;
        }

        // ================= Dashboard =================
        public IActionResult Index()
        {
            // Role-based access check
            if (HttpContext.Session.GetString("Role") != "Staff")
            {
                return RedirectToAction("Login", "Account");
            }

            var staffList = _db.Staffs.ToList();
            return View(staffList);
        }

        // ================= Create =================
        public IActionResult Create()
        {
            if (HttpContext.Session.GetString("Role") != "Staff")
            {
                return RedirectToAction("Login", "Account");
            }
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Staff staff)
        {
            if (HttpContext.Session.GetString("Role") != "Staff")
            {
                return RedirectToAction("Login", "Account");
            }

            if (ModelState.IsValid)
            {
                // Optional: Check if email already exists
                var existing = _db.Staffs.FirstOrDefault(s => s.Email == staff.Email);
                if (existing != null)
                {
                    ViewBag.Error = "Email already registered!";
                    return View(staff);
                }

                _db.Staffs.Add(staff);
                await _db.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            return View(staff);
        }

        // ================= Edit =================
        public IActionResult Edit(int id)
        {
            if (HttpContext.Session.GetString("Role") != "Staff")
            {
                return RedirectToAction("Login", "Account");
            }

            var staff = _db.Staffs.FirstOrDefault(s => s.StaffId == id);
            if (staff == null) return NotFound();

            return View(staff);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Staff staff)
        {
            if (HttpContext.Session.GetString("Role") != "Staff")
            {
                return RedirectToAction("Login", "Account");
            }

            if (id != staff.StaffId) return BadRequest();

            if (ModelState.IsValid)
            {
                var existing = _db.Staffs.FirstOrDefault(s => s.StaffId == id);
                if (existing == null) return NotFound();

                existing.Username = staff.Username;
                existing.Email = staff.Email;
                existing.Password = staff.Password;

                await _db.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            return View(staff);
        }

        // ================= Delete =================
        public IActionResult Delete(int id)
        {
            if (HttpContext.Session.GetString("Role") != "Staff")
            {
                return RedirectToAction("Login", "Account");
            }

            var staff = _db.Staffs.FirstOrDefault(s => s.StaffId == id);
            if (staff == null) return NotFound();

            return View(staff);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (HttpContext.Session.GetString("Role") != "Staff")
            {
                return RedirectToAction("Login", "Account");
            }

            var staff = _db.Staffs.FirstOrDefault(s => s.StaffId == id);
            if (staff == null) return NotFound();

            _db.Staffs.Remove(staff);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // ================= Details =================
        public IActionResult Details(int id)
        {
            if (HttpContext.Session.GetString("Role") != "Staff")
            {
                return RedirectToAction("Login", "Account");
            }

            var staff = _db.Staffs.FirstOrDefault(s => s.StaffId == id);
            if (staff == null) return NotFound();

            return View(staff);
        }
    }
}
