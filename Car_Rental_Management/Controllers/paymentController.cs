using Microsoft.AspNetCore.Mvc;
using Car_Rental_Management.Data;
using Car_Rental_Management.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Car_Rental_Management.Controllers
{
    public class PaymentController : Controller
    {
        private readonly ApplicationDbContext _context;

        public PaymentController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Payment (Admin view)
        public async Task<IActionResult> Index()
        {
            var payments = await _context.Payments
                                         .Include(p => p.Booking)
                                         .ThenInclude(b => b.CarModel)
                                         .ToListAsync();
            return View(payments);
        }

        // GET: Payment/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var payment = await _context.Payments
                                        .Include(p => p.Booking)
                                        .ThenInclude(b => b.CarModel)
                                        .FirstOrDefaultAsync(p => p.PaymentId == id);
            if (payment == null) return NotFound();

            return View(payment);
        }

        // GET: Payment/Create?bookingId=1&amount=5000
        public async Task<IActionResult> Create(int bookingId, decimal amount)
        {
            var booking = await _context.Bookings.FindAsync(bookingId);
            if (booking == null) return NotFound();

            var payment = new Payment
            {
                BookingId = bookingId,
                Amount = amount,
                PaymentDate = DateTime.Now
            };

            return View(payment);
        }

        // POST: Payment/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Payment payment)
        {
            if (!ModelState.IsValid) return View(payment);

            // Save payment
            payment.PaymentDate = DateTime.Now;
            _context.Payments.Add(payment);

            // Mark booking as paid
            var booking = await _context.Bookings.FindAsync(payment.BookingId);
            if (booking != null)
            {
                booking.IsPaid = true;
                _context.Bookings.Update(booking);
            }

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Payment successful! Your booking is confirmed.";
            return RedirectToAction("MyBookings", "Customer");
        }

        // GET: Payment/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var payment = await _context.Payments.FindAsync(id);
            if (payment == null) return NotFound();

            return View(payment);
        }

        // POST: Payment/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Payment payment)
        {
            if (id != payment.PaymentId) return BadRequest();

            if (!ModelState.IsValid) return View(payment);

            try
            {
                _context.Update(payment);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Payments.Any(e => e.PaymentId == id))
                    return NotFound();
                throw;
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: Payment/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var payment = await _context.Payments
                                        .Include(p => p.Booking)
                                        .ThenInclude(b => b.CarModel)
                                        .FirstOrDefaultAsync(p => p.PaymentId == id);
            if (payment == null) return NotFound();

            return View(payment);
        }

        // POST: Payment/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var payment = await _context.Payments.FindAsync(id);
            if (payment != null)
            {
                // Optional: mark booking as unpaid if deleting payment
                var booking = await _context.Bookings.FindAsync(payment.BookingId);
                if (booking != null)
                {
                    booking.IsPaid = false;
                    _context.Bookings.Update(booking);
                }

                _context.Payments.Remove(payment);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
