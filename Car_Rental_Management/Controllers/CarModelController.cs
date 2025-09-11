using Car_Rental_Management.Data;
using Car_Rental_Management.Models;
using Car_Rental_Management.ViewModels;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Car_Rental_Management.Controllers
{
    public class CarModelController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly IWebHostEnvironment _hostEnvironment;

        public CarModelController(ApplicationDbContext db, IWebHostEnvironment hostEnvironment)
        {
            _db = db;
            _hostEnvironment = hostEnvironment;
        }

        // GET: CarModel
        public async Task<IActionResult> Index()
        {
            var cars = await _db.CarModels
                .Select(c => new CarModelViewModel
                {
                    CarModelId = c.CarModelId,
                    ModelName = c.ModelName,
                    Manufacturer = c.Manufacturer,
                    Year = c.Year,
                    TransmissionType = c.TransmissionType,
                    SeatingCapacity = c.SeatingCapacity,
                    PricePerDay = c.PricePerDay,
                    ImageName = c.ImageName,
                    CarType = c.CarType,
                    FuelType = c.FuelType,
                    IsAvailable = c.IsAvailable,
                    Color = c.Color,
                    Location = c.Location,
                    Features = c.Features
                }).ToListAsync();

            return View(cars);
        }

        // GET: CarModel/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: CarModel/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CarModelViewModel model, IFormFile CarImage)
        {
            if (ModelState.IsValid)
            {
                var carModel = new CarModel
                {
                    ModelName = model.ModelName,
                    Manufacturer = model.Manufacturer,
                    Year = model.Year,
                    TransmissionType = model.TransmissionType,
                    SeatingCapacity = model.SeatingCapacity,
                    PricePerDay = model.PricePerDay,
                    CarType = model.CarType,
                    FuelType = model.FuelType,
                    IsAvailable = model.IsAvailable,
                    Color = model.Color,
                    Location = model.Location,
                    Features = model.Features
                };

                // Save uploaded image
                if (CarImage != null && CarImage.Length > 0)
                {
                    var folderPath = Path.Combine(_hostEnvironment.WebRootPath, "Images/cars");
                    if (!Directory.Exists(folderPath))
                        Directory.CreateDirectory(folderPath);

                    var fileName = model.ModelName.ToLower()
                        .Replace(" ", "-")
                        .Replace("/", "-")
                        .Replace("\\", "-") + Path.GetExtension(CarImage.FileName);

                    var filePath = Path.Combine(folderPath, fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await CarImage.CopyToAsync(stream);
                    }

                    carModel.ImageName = fileName;
                }
                else
                {
                    carModel.ImageName = "default-car.jpg";
                }

                _db.CarModels.Add(carModel);
                await _db.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            return View(model);
        }

        // GET: CarModel/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var car = await _db.CarModels.FindAsync(id);
            if (car == null) return NotFound();

            var vm = new CarModelViewModel
            {
                CarModelId = car.CarModelId,
                ModelName = car.ModelName,
                Manufacturer = car.Manufacturer,
                Year = car.Year,
                TransmissionType = car.TransmissionType,
                SeatingCapacity = car.SeatingCapacity,
                PricePerDay = car.PricePerDay,
                ImageName = car.ImageName,
                CarType = car.CarType,
                FuelType = car.FuelType,
                IsAvailable = car.IsAvailable,
                Color = car.Color,
                Location = car.Location,
                Features = car.Features
            };

            return View(vm);
        }

        // POST: CarModel/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, CarModelViewModel vm, IFormFile CarImage)
        {
            if (id != vm.CarModelId) return NotFound();

            if (ModelState.IsValid)
            {
                var car = await _db.CarModels.FindAsync(id);
                if (car == null) return NotFound();

                car.ModelName = vm.ModelName;
                car.Manufacturer = vm.Manufacturer;
                car.Year = vm.Year;
                car.TransmissionType = vm.TransmissionType;
                car.SeatingCapacity = vm.SeatingCapacity;
                car.PricePerDay = vm.PricePerDay;
                car.CarType = vm.CarType;
                car.FuelType = vm.FuelType;
                car.IsAvailable = vm.IsAvailable;
                car.Color = vm.Color;
                car.Location = vm.Location;
                car.Features = vm.Features;

                if (CarImage != null && CarImage.Length > 0)
                {
                    var folderPath = Path.Combine(_hostEnvironment.WebRootPath, "Images/cars");
                    if (!Directory.Exists(folderPath))
                        Directory.CreateDirectory(folderPath);

                    var fileName = vm.ModelName.ToLower()
                        .Replace(" ", "-")
                        .Replace("/", "-")
                        .Replace("\\", "-") + Path.GetExtension(CarImage.FileName);

                    var filePath = Path.Combine(folderPath, fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await CarImage.CopyToAsync(stream);
                    }

                    car.ImageName = fileName;
                }

                _db.Update(car);
                await _db.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            return View(vm);
        }

        // GET: CarModel/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var car = await _db.CarModels.FindAsync(id);
            if (car == null) return NotFound();

            var vm = new CarModelViewModel
            {
                CarModelId = car.CarModelId,
                ModelName = car.ModelName,
                Manufacturer = car.Manufacturer,
                Year = car.Year,
                TransmissionType = car.TransmissionType,
                SeatingCapacity = car.SeatingCapacity,
                PricePerDay = car.PricePerDay,
                ImageName = car.ImageName,
                CarType = car.CarType,
                FuelType = car.FuelType,
                IsAvailable = car.IsAvailable,
                Color = car.Color,
                Location = car.Location,
                Features = car.Features
            };

            return View(vm);
        }

        // POST: CarModel/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var car = await _db.CarModels.FindAsync(id);
            if (car != null)
            {
                _db.CarModels.Remove(car);
                await _db.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: CarModel/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var car = await _db.CarModels.FindAsync(id);
            if (car == null) return NotFound();

            var vm = new CarModelViewModel
            {
                CarModelId = car.CarModelId,
                ModelName = car.ModelName,
                Manufacturer = car.Manufacturer,
                Year = car.Year,
                TransmissionType = car.TransmissionType,
                SeatingCapacity = car.SeatingCapacity,
                PricePerDay = car.PricePerDay,
                ImageName = car.ImageName,
                CarType = car.CarType,
                FuelType = car.FuelType,
                IsAvailable = car.IsAvailable,
                Color = car.Color,
                Location = car.Location,
                Features = car.Features
            };

            return View(vm);
        }
    }
}
