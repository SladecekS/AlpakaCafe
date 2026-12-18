using AlpakaCafe.BLL.Interfaces;
using AlpakaCafe.MVC.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace AlpakaCafe.MVC.Controllers
{
    public class TimeSlotController : Controller
    {
        private readonly ITimeSlotService _timeSlotService;
        private readonly IReservationService _reservationService;

        public TimeSlotController(
            ITimeSlotService timeSlotService,
            IReservationService reservationService)
        {
            _timeSlotService = timeSlotService;
            _reservationService = reservationService;
        }


        [Authorize]
        public async Task<IActionResult> Index(DateTime? date)
        {
            // Ako datum nije izabran, prikazujemo današnji datum
            var selectedDate = date?.Date ?? DateTime.Today;

            var timeSlots =
                await _timeSlotService.GetAvailableTimeSlotsAsync();

            // Prikazujemo samo termine za izabrani datum
            var filteredTimeSlots = timeSlots
                .Where(t => t.StartDate.Date == selectedDate)
                .ToList();

            var model = filteredTimeSlots.Select(t => new TimeSlotViewModel
            {
                TimeSlotId = t.TimeSlotId,
                StartDate = t.StartDate,
                EndDate = t.EndDate,
                Capacity = t.Capacity,
                AvailablePlaces = t.Capacity - t.Reservations
                .Where(r => r.Status == "Confirmed")
                .Sum(r => r.NumberOfPeople)
                }).ToList();

            ViewBag.SelectedDate = selectedDate.ToString("yyyy-MM-dd");

            return View(model);
        }


        [Authorize]
        public async Task<IActionResult> Details(int id)
        {
            var timeSlots =
                await _timeSlotService.GetAllTimeSlotsAsync();

            var timeSlot = timeSlots.FirstOrDefault(
                t => t.TimeSlotId == id);

            if (timeSlot == null || !timeSlot.IsActive ||
                timeSlot.StartDate <= DateTime.Now)
            {
                return NotFound();
            }

            int reservedPlaces = timeSlot.Reservations
                .Where(r => r.Status == "Confirmed")
                .Sum(r => r.NumberOfPeople);

            var model = new TimeSlotViewModel
            {
                TimeSlotId = timeSlot.TimeSlotId,
                StartDate = timeSlot.StartDate,
                EndDate = timeSlot.EndDate,
                Capacity = timeSlot.Capacity,
                AvailablePlaces = timeSlot.Capacity - reservedPlaces
            };

            return View(model);
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Book(int timeSlotId, int numberOfPeople)
        {
            var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userIdValue) ||
                !int.TryParse(userIdValue, out int userId))
            {
                return Unauthorized();
            }

            if (numberOfPeople <= 0)
            {
                TempData["Error"] = "Broj osoba mora biti veći od nule.";
                return RedirectToAction(nameof(Details), new { id = timeSlotId });
            }

            try
            {
                await _reservationService.CreateReservationAsync(
                    userId,
                    timeSlotId,
                    numberOfPeople);

                TempData["Success"] = "Rezervacija je uspešno kreirana.";

                return RedirectToAction("MyReservation", "Reservation");
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;

                return RedirectToAction(nameof(Details), new { id = timeSlotId });
            }
        }

        
        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var timeSlots =
                await _timeSlotService.GetAllTimeSlotsAsync();

            var timeSlot = timeSlots.FirstOrDefault(
                t => t.TimeSlotId == id);

            if (timeSlot == null)
                return NotFound();

            var model = new TimeSlotViewModel
            {
                TimeSlotId = timeSlot.TimeSlotId,
                StartDate = timeSlot.StartDate,
                EndDate = timeSlot.EndDate,
                Capacity = timeSlot.Capacity
            };

            return View(model);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, TimeSlotViewModel model)
        {
            if (id != model.TimeSlotId)
                return BadRequest();

            if (model.StartDate <= DateTime.Now)
            {
                ModelState.AddModelError(
                    "StartDate",
                    "Početak termina mora biti u budućnosti.");
            }

            if (model.EndDate <= model.StartDate)
            {
                ModelState.AddModelError(
                    "EndDate",
                    "Završetak mora biti posle početka.");
            }

            if (model.Capacity <= 0)
            {
                ModelState.AddModelError(
                    "Capacity",
                    "Kapacitet mora biti veći od nule.");
            }

            if (!ModelState.IsValid)
                return View(model);

            var timeSlot = new AlpakaCafe.DAL.Models.TimeSlot
            {
                TimeSlotId = model.TimeSlotId,
                StartDate = model.StartDate,
                EndDate = model.EndDate,
                Capacity = model.Capacity
            };

            await _timeSlotService.UpdateTimeSlotAsync(timeSlot);

            TempData["SuccessMessage"] =
                "Termin je uspešno izmenjen.";

            return RedirectToAction(nameof(Index));
        }

        
        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Deactivate(int id)
        {
            await _timeSlotService.DeactivateTimeSlotAsync(id);

            TempData["SuccessMessage"] =
                "Termin je deaktiviran.";

            return RedirectToAction(nameof(Index));
        }

        
        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await _timeSlotService.DeleteTimeSlotAsync(id);

                TempData["SuccessMessage"] =
                    "Termin je uspešno obrisan.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }


        [Authorize(Roles = "Admin")]
        [HttpGet]
        public IActionResult Generate()
        {
            var model = new TimeSlotGenerationViewModel();

            return View(model);
        }


        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Generate(
            TimeSlotGenerationViewModel model)
        {
            if (model.Date.Date < DateTime.Today)
            {
                ModelState.AddModelError(
                    "Date",
                    "Datum ne može biti u prošlosti.");
            }

            if (model.EndTime <= model.StartTime)
            {
                ModelState.AddModelError(
                    "EndTime",
                    "Kraj radnog vremena mora biti posle početka.");
            }

            if (model.DurationMinutes <= 0)
            {
                ModelState.AddModelError(
                    "DurationMinutes",
                    "Trajanje mora biti veće od nule.");
            }

            if (!ModelState.IsValid)
                return View(model);

            try
            {
                int count = await _timeSlotService.GenerateTimeSlotsAsync(
                    model.Date,
                    model.StartTime,
                    model.EndTime,
                    model.DurationMinutes,
                    model.Capacity
                );

                TempData["SuccessMessage"] =
                    $"Uspešno je generisano {count} termina.";

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);

                return View(model);
            }
        }

    }
}
