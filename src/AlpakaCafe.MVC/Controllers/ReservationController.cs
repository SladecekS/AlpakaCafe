using AlpakaCafe.BLL.Interfaces;
using AlpakaCafe.MVC.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace AlpakaCafe.MVC.Controllers
{
    [Authorize]
    public class ReservationController : Controller
    {
        private readonly IReservationService _reservationService;

        public ReservationController(
            IReservationService reservationService)
        {
            _reservationService = reservationService;
        }

        private ReservationViewModel MapToViewModel(AlpakaCafe.DAL.Models.Reservation reservation)
        {
            return new ReservationViewModel
            {
                ReservationId = reservation.ReservationId,
                NumberOfPeople = reservation.NumberOfPeople,
                Status = reservation.Status,
                StartDate = reservation.TimeSlot?.StartDate,
                EndDate = reservation.TimeSlot?.EndDate
            };
        }

        // ID trenutno prijavljenog korisnika
        private int GetCurrentUserId()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId) ||
                !int.TryParse(userId, out int id))
            {
                throw new UnauthorizedAccessException();
            }

            return id;
        }

        // Prikaz rezervacija prijavljenog korisnika
        public async Task<IActionResult> MyReservation()
        {
            var userId = GetCurrentUserId();

            var reservations =
                await _reservationService.GetUserReservationsAsync(userId);

            var model = reservations.Select(MapToViewModel).ToList();

            return View(model);
        }

        // Detalji rezervacije
        public async Task<IActionResult> Details(int id)
        {
            var userId = GetCurrentUserId();

            var reservation =
                await _reservationService.GetReservationByIdAsync(id);

            if (reservation == null || reservation.UserId != userId)
                return NotFound();

            return View(MapToViewModel(reservation));
        }

        // Otkazivanje rezervacije
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int id)
        {
            var userId = GetCurrentUserId();

            try
            {
                await _reservationService.CancelReservationAsync(id, userId);

                TempData["Success"] = "Rezervacija je uspešno otkazana.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
            }

            return RedirectToAction(nameof(MyReservation));
        }
    }
}
