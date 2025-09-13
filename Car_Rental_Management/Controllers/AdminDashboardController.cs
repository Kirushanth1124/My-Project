using Car_Rental_Management.Data;
using Car_Rental_Management.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Car_Rental_Management.Controllers
{
    public class AdminDashboardController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminDashboardController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            // Total counts
            ViewBag.CustomerCount = await _context.Customers.CountAsync();
            ViewBag.BookingCount = await _context.Bookings.CountAsync();
            ViewBag.PaymentCount = await _context.Payments.CountAsync();
            ViewBag.CarsCount = await _context.CarModels.CountAsync();

            // Total payment amount
            ViewBag.TotalPayments = await _context.Payments.SumAsync(p => p.Amount);

            // Recent activities (example: last 5 bookings/payments)
            var recentActivities = await _context.Bookings
                .Include(b => b.Customer)
                .Include(b => b.CarModel)
                .OrderByDescending(b => b.StartDate)
                .Take(5)
                .Select(b => $"Booking: {b.Customer.Username} booked {b.CarModel.ModelName} from {b.StartDate:dd/MM/yyyy} to {b.EndDate:dd/MM/yyyy}")
                .ToListAsync();
            ViewBag.RecentActivities = recentActivities;

            // Last 1 week bookings with successful payments
            var oneWeekAgo = DateTime.Now.AddDays(-7);
            var weeklyBookings = await _context.Bookings
                .Include(b => b.Customer)
                .Include(b => b.CarModel)
                .Join(_context.Payments,
                      b => b.BookingId,
                      p => p.BookingId,
                      (b, p) => new
                      {
                          b.Customer.Username,
                          CarName = b.CarModel.ModelName,
                          b.StartDate,
                          b.EndDate,
                          PaymentAmount = p.Amount,
                          p.PaymentMethod,
                          p.PaymentDate
                      })
                .Where(bp => bp.StartDate >= oneWeekAgo)
                .OrderByDescending(bp => bp.StartDate)
                .ToListAsync();

            ViewBag.WeeklyBookings = weeklyBookings;

            return View();
        }
    }
}
