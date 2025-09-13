using Car_Rental_Management.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace Car_Rental_Management.ViewModels
{
    public class CarFilterViewModel
    {
        // Filters
        public string Model { get; set; }
        public string Brand { get; set; }
        public string Type { get; set; }
        public string Fuel { get; set; }
        public string Transmission { get; set; }
        public decimal? MaxPrice { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        [NotMapped]
        public bool IsAvailable { get; set; } = true;
        // List of cars to display
        public List<CarModel> Cars { get; set; } = new List<CarModel>();
    }
}
