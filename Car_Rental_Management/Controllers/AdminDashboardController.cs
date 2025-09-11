using Car_Rental_Management.Data;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace Car_Rental_Management.Controllers
{
    public class AdminDashboardController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminDashboardController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            ViewBag.CustomerCount = _context.Customers.Count();
            ViewBag.BookingCount = _context.Bookings.Count();
            ViewBag.PaymentCount = _context.Payments.Count();
            ViewBag.CarsCount = _context.CarModels.Count();

            // Example activity list
            ViewBag.RecentActivities = new List<string>
            {
                "New booking created yesterday",
                "Payment of $150 received today",
                "Customer John Doe registered 2 days ago"
            };

            return View();
        }
    }
}
