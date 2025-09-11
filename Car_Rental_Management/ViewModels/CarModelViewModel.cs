using System.ComponentModel.DataAnnotations;

namespace Car_Rental_Management.ViewModels
{
    public class CarModelViewModel
    {
        [Key]
        public int CarModelId { get; set; }

        [Required]
        [Display(Name = "Model Name")]
        public string ModelName { get; set; }

        [Required(ErrorMessage = "Please Enter the Manufacturer")]
        public string Manufacturer { get; set; }

        [Required]
        [Range(2000, 2100)]
        public int Year { get; set; }

        [Required]
        [Display(Name = "Transmission Type")]
        public string TransmissionType { get; set; }

        [Required]
        [Range(2, 20)]
        [Display(Name = "Seating Capacity")]
        public int SeatingCapacity { get; set; }

        [Required]
        [Display(Name = "Price Per Day (Rs.)")]
        public decimal PricePerDay { get; set; }

        public string ImageName { get; set; } = "default-car.jpg";

        // ✅ Additional Fields for Search/Filter & Details
        [Display(Name = "Car Type")]
        public string CarType { get; set; }          // SUV, Sedan, Hatchback, Luxury

        [Display(Name = "Fuel Type")]
        public string FuelType { get; set; }         // Petrol, Diesel, Electric, Hybrid

        [Display(Name = "Availability")]
        public bool IsAvailable { get; set; }        // True = Available, False = Booked

        [Display(Name = "Color")]
        public string Color { get; set; }

        [Display(Name = "Location")]
        public string Location { get; set; }         // City/Branch

        [Display(Name = "Features")]
        public string Features { get; set; }         // e.g., AC, GPS, Bluetooth, Sunroof
    }
}
