using Car_Rental_Management.Data;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Collections.Generic;

namespace Car_Rental_Management.Controllers
{
    public class StaffDashboardController : Controller
    {
        private readonly ApplicationDbContext _context;

        public StaffDashboardController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            ViewBag.BookingCount = _context.Bookings.Count();
            ViewBag.CustomerCount = _context.Customers.Count(); // Read-only
            ViewBag.PaymentCount = _context.Payments.Count();
            ViewBag.CarsCount = _context.CarModels.Count();

            ViewBag.RecentActivities = new List<string>
            {
                "Booking #101 handled today",
                "Payment of $120 processed today",
                "Booking #99 marked as completed"
            };

            return View();
            }

                // 🔹 Show Registered Customers for Staff
            public IActionResult StaffCustomers()
            {
                var customers = _context.Customers.ToList();
                return View(customers);
            }
    
    }
}
