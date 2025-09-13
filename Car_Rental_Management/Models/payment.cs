using Microsoft.EntityFrameworkCore;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Car_Rental_Management.Models
{
    [Table("Payments")]
    public class Payment
    {
        [Key]
        public int PaymentId { get; set; }

        [Required]
        [ForeignKey("Booking")]
        public int BookingId { get; set; }

        [Required]
        [Range(0, double.MaxValue, ErrorMessage = "Amount must be greater than 0")]
        [Precision(18, 2)]
        public decimal Amount { get; set; }

        [Required]
        public string PaymentMethod { get; set; }   // Credit Card, Debit Card, Cash, UPI, Net Banking

        [Required]
        public DateTime PaymentDate { get; set; } = DateTime.Now;

        // Navigation property to Booking
        public virtual Booking Booking { get; set; }
    }
}
