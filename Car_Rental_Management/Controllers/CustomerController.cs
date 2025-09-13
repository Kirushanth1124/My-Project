using Car_Rental_Management.Data;
using Car_Rental_Management.Models;
using Car_Rental_Management.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace Car_Rental_Management.Controllers
{
    public class CustomerController : Controller
    {
        private readonly ApplicationDbContext _db;

        public CustomerController(ApplicationDbContext dbContext)
        {
            _db = dbContext;
        }

        // ===== Helper: Get logged-in customer ID =====
        private int? GetLoggedInCustomerId() => HttpContext.Session.GetInt32("CustomerId");

        // ===== Password Hashing =====
        private string HashPassword(string password)
        {
            using (var sha = SHA256.Create())
            {
                var bytes = Encoding.UTF8.GetBytes(password);
                var hash = sha.ComputeHash(bytes);
                return Convert.ToBase64String(hash);
            }
        }

        // ===== Dashboard =====
        [HttpGet]
        public IActionResult Index()
        {
            if (GetLoggedInCustomerId() == null)
                return RedirectToAction("Login", "Account");

            return View();
        }

        // ===== Register =====
        [HttpGet]
        public IActionResult Register() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(Customer customer)
        {
            if (!ModelState.IsValid) return View(customer);

            var existingCustomer = await _db.Customers.FirstOrDefaultAsync(c => c.Email == customer.Email);
            if (existingCustomer != null)
            {
                ViewBag.Error = "Email already registered!";
                return View(customer);
            }

            customer.Password = HashPassword(customer.Password);
            _db.Customers.Add(customer);
            await _db.SaveChangesAsync();

            HttpContext.Session.SetInt32("CustomerId", customer.CustomerId);
            HttpContext.Session.SetString("CustomerName", customer.Username);

            TempData["SuccessMessage"] = "Registration successful!";
            return RedirectToAction("ViewCars");
        }

        // ===== Login =====
        [HttpGet]
        public IActionResult Login() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(string email, string password)
        {
            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                ViewBag.Error = "Please enter both email and password.";
                return View();
            }

            string hashedPassword = HashPassword(password);
            var customer = await _db.Customers.FirstOrDefaultAsync(c => c.Email == email.Trim() && c.Password == hashedPassword);

            if (customer == null)
            {
                ViewBag.Error = "Invalid email or password!";
                return View();
            }

            HttpContext.Session.SetInt32("CustomerId", customer.CustomerId);
            HttpContext.Session.SetString("CustomerName", customer.Username);

            return RedirectToAction("ViewCars");
        }

        // ===== Logout =====
        [HttpGet]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login", "Account");
        }

        // ===== View Available Cars (with filters) =====
        [HttpGet]
        public async Task<IActionResult> ViewCars(
            string model,
            string brand,
            string type,
            string fuel,
            string transmission,
            decimal? maxPrice,
            DateTime? startDate,
            DateTime? endDate)
        {
            var carsQuery = _db.CarModels.AsQueryable();

            if (!string.IsNullOrEmpty(model))
                carsQuery = carsQuery.Where(c => c.ModelName.Contains(model.Trim()));
            if (!string.IsNullOrEmpty(brand))
                carsQuery = carsQuery.Where(c => c.Manufacturer.Contains(brand.Trim()));
            if (!string.IsNullOrEmpty(type))
                carsQuery = carsQuery.Where(c => c.CarType.Contains(type.Trim()));
            if (!string.IsNullOrEmpty(fuel))
                carsQuery = carsQuery.Where(c => c.FuelType.Contains(fuel.Trim()));
            if (!string.IsNullOrEmpty(transmission))
                carsQuery = carsQuery.Where(c => c.TransmissionType.Contains(transmission.Trim()));
            if (maxPrice.HasValue)
                carsQuery = carsQuery.Where(c => c.PricePerDay <= maxPrice.Value);

            var cars = await carsQuery.ToListAsync();

            // Mark availability
            foreach (var car in cars)
            {
                if (startDate.HasValue && endDate.HasValue)
                {
                    carsQuery = carsQuery.Where(c => !_db.Bookings.Any(b =>
                        b.CarModelId == c.CarModelId &&
                        !b.IsCanceled &&
                        ((startDate.Value >= b.StartDate && startDate.Value < b.EndDate) ||
                         (endDate.Value > b.StartDate && endDate.Value <= b.EndDate) ||
                         (startDate.Value <= b.StartDate && endDate.Value >= b.EndDate))
                    ));
                }

            }

            var viewModel = new CarFilterViewModel
            {
                Model = model,
                Brand = brand,
                Type = type,
                Fuel = fuel,
                Transmission = transmission,
                MaxPrice = maxPrice,
                StartDate = startDate,
                EndDate = endDate,
                Cars = await carsQuery.ToListAsync()
            };

            return View(viewModel);
        }

        // ===== Book Car =====
        [HttpGet]
        public async Task<IActionResult> BookCar(int? id)
        {
            if (GetLoggedInCustomerId() == null)
                return RedirectToAction("Login", "Account");

            if (id == null) return NotFound();
            var car = await _db.CarModels.FindAsync(id);
            if (car == null) return NotFound();

            return View(car);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> BookCar(int id, DateTime startDate, DateTime endDate)
        {
            var customerId = GetLoggedInCustomerId();
            if (customerId == null)
                return RedirectToAction("Login", "Account");

            var car = await _db.CarModels.FindAsync(id);
            if (car == null) return NotFound();

            if (startDate < DateTime.Today)
            {
                TempData["Error"] = "Start date cannot be in the past.";
                return RedirectToAction("ViewCars");
            }

            if (endDate <= startDate)
            {
                TempData["Error"] = "End date must be after start date.";
                return RedirectToAction("ViewCars");
            }

            // ==== CHECK IF CAR IS ALREADY BOOKED ====
            if (_db.Bookings.Any(b =>
                b.CarModelId == id &&
                ((startDate >= b.StartDate && startDate < b.EndDate) ||
                 (endDate > b.StartDate && endDate <= b.EndDate) ||
                 (startDate <= b.StartDate && endDate >= b.EndDate))))
            {
                TempData["Error"] = "This car is already booked for the selected dates.";
                // Redirect to ViewCars and preserve the selected dates
                return RedirectToAction("ViewCars", new
                {
                    startDate = startDate.ToString("yyyy-MM-dd"),
                    endDate = endDate.ToString("yyyy-MM-dd")
                });
            }

            // ==== IF AVAILABLE, CREATE BOOKING ====
            int days = (endDate - startDate).Days;
            var booking = new Booking
            {
                CarModelId = car.CarModelId,
                CustomerId = customerId.Value,
                StartDate = startDate,
                EndDate = endDate,
                TotalPrice = days * car.PricePerDay
            };

            _db.Bookings.Add(booking);
            await _db.SaveChangesAsync();

            return RedirectToAction("Create", "Payment", new { bookingId = booking.BookingId, amount = booking.TotalPrice });
        }


        // ===== My Bookings =====
        [HttpGet]
        public async Task<IActionResult> MyBookings()
        {
            var customerId = GetLoggedInCustomerId();
            if (customerId == null)
                return RedirectToAction("Login", "Account");

            var bookings = await _db.Bookings
                .Include(b => b.CarModel)
                .Where(b => b.CustomerId == customerId)
                .OrderByDescending(b => b.StartDate)
                .ToListAsync();

            return View(bookings);
        }

        // ===== Booking Details =====
        [HttpGet]
        public async Task<IActionResult> BookingDetails(int id)
        {
            var customerId = GetLoggedInCustomerId();
            if (customerId == null)
                return RedirectToAction("Login", "Account");

            var booking = await _db.Bookings
                .Include(b => b.CarModel)
                .FirstOrDefaultAsync(b => b.BookingId == id && b.CustomerId == customerId);

            if (booking == null) return NotFound();
            return View(booking);
        }

        // ===== Compare Cars (POST now!) =====
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CompareCars(int[] compareCarIds)
        {
            if (compareCarIds == null || compareCarIds.Length < 2)
            {
                TempData["Error"] = "Please select at least 2 cars to compare.";
                return RedirectToAction("ViewCars");
            }

            var carsToCompare = await _db.CarModels
                .Where(c => compareCarIds.Contains(c.CarModelId))
                .ToListAsync();

            return View(carsToCompare);
        }

        // ===== Admin: List Customers =====
        [HttpGet]
        public async Task<IActionResult> AdminCustomers()
        {
            var customers = await _db.Customers.ToListAsync();
            return View(customers);
        }

        // ===== Admin: Customer Details =====
        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var customer = await _db.Customers.FirstOrDefaultAsync(c => c.CustomerId == id);
            if (customer == null) return NotFound();

            return View(customer);

        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CancelBooking(int bookingId)
        {
            var customerId = GetLoggedInCustomerId();
            if (customerId == null)
                return RedirectToAction("Login", "Account");

            var booking = await _db.Bookings
                .FirstOrDefaultAsync(b => b.BookingId == bookingId && b.CustomerId == customerId);

            if (booking == null)
                return NotFound();

            booking.IsCanceled = true;

            // Optional: refund logic
            if (booking.IsPaid)
                booking.IsRefunded = true;

            await _db.SaveChangesAsync();

            TempData["Success"] = "Booking canceled successfully!";
            return RedirectToAction("MyBookings");
        }

    }
}
