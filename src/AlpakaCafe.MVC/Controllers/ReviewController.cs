using AlpakaCafe.BLL.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace AlpakaCafe.MVC.Controllers
{
    [Authorize]
    public class ReviewController : Controller
    {
        private readonly IReviewService _reviewService;

        public ReviewController(IReviewService reviewService)
        {
            _reviewService = reviewService;
        }

        // ID trenutno prijavljenog korisnika
        private int GetCurrentUserId()
        {
            var userId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId) ||
                !int.TryParse(userId, out int id))
            {
                throw new UnauthorizedAccessException();
            }

            return id;
        }

        // Prikaz svih recenzija

        [Authorize]
        public async Task<IActionResult> Index()
        {
            var reviews = await _reviewService.GetAllReviewsAsync();
            return View(reviews);
        }

        // Detalji recenzije
        [Authorize]
        public async Task<IActionResult> Details(int id)
        {
            var review = await _reviewService.GetReviewByIdAsync(id);

            if (review == null)
            {
                return NotFound();
            }

            return View(review);
        }

        // GET: Kreiranje recenzije
        [HttpGet]
        public IActionResult Create(int reservationId)
        {
            ViewBag.ReservationId = reservationId;

            return View();
        }

        // POST: Kreiranje recenzije
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            int reservationId,
            int rating,
            string comment)
        {
            int userId = GetCurrentUserId();

            try
            {
                await _reviewService.AddReviewAsync(
                    userId,
                    reservationId,
                    rating,
                    comment);

                TempData["Success"] =
                    "Recenzija je uspešno dodata.";

                return RedirectToAction(nameof(MyReviews));
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;

                ViewBag.ReservationId = reservationId;

                return View();
            }
        }

        // Moje recenzije
        public async Task<IActionResult> MyReviews()
        {
            int userId = GetCurrentUserId();

            var allReviews =
                await _reviewService.GetAllReviewsAsync();

            var myReviews = allReviews
                .Where(r => r.UserId == userId)
                .ToList();

            return View(myReviews);
        }

        // Brisanje recenzije
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            int userId = GetCurrentUserId();

            try
            {
                await _reviewService.DeleteReviewAsync(
                    id,
                    userId);

                TempData["Success"] =
                    "Recenzija je uspešno obrisana.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
            }

            return RedirectToAction(nameof(MyReviews));
        }
    }
}
