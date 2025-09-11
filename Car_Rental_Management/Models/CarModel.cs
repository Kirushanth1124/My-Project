using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Car_Rental_Management.Models
{
    [Table("CarModels")]
    public class CarModel
    {
        [Key]
        public int CarModelId { get; set; }

        [Required, StringLength(100)]
        public string ModelName { get; set; }

        [Required, StringLength(100)]
        public string Manufacturer { get; set; }

        [Required]
        [Range(2000, 2100)]
        public int Year { get; set; }

        [Required, StringLength(50)]
        public string TransmissionType { get; set; }

        [Required]
        public int SeatingCapacity { get; set; }

        [Required, Column(TypeName = "decimal(18,2)")]
        public decimal PricePerDay { get; set; }

        [Required, StringLength(255)]
        public string ImageName { get; set; } = "default-car.jpg";

        [Required, StringLength(50)]
        public string CarType { get; set; } = "Sedan";  // New

        [Required, StringLength(50)]
        public string FuelType { get; set; } = "Petrol"; // New

        [Required]
        public bool IsAvailable { get; set; } = true;  // New

        [StringLength(50)]
        public string Color { get; set; }  // Optional

        [StringLength(100)]
        public string Location { get; set; } // Optional

        [StringLength(255)]
        public string Features { get; set; } // Optional

        public virtual ICollection<Car> Cars { get; set; } = new List<Car>();
        public virtual ICollection<Booking> Bookings { get; set; } = new List<Booking>();
    }
}
