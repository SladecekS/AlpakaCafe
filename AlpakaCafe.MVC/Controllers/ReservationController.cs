using AlpakaCafe.BLL.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;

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

            return View(reservations);
        }

        // Detalji rezervacije
        public async Task<IActionResult> Details(int id)
        {
            var userId = GetCurrentUserId();

            var reservation =
                await _reservationService.GetReservationByIdAsync(id);

            if (reservation == null || reservation.UserId != userId)
                return NotFound();

            return View(reservation);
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
