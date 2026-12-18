using AlpakaCafe.BLL.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using AlpakaCafe.MVC.ViewModels;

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

        private ReviewViewModel MapToViewModel(AlpakaCafe.DAL.Models.Review review)
        {
            return new ReviewViewModel
            {
                ReviewId = review.ReviewId,
                ReservationId = review.ReservationId,
                Rating = review.Rating,
                Comment = review.Comment,
                Created = review.Created,
                UserEmail = review.User?.Email ?? ""
            };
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

            var model = reviews
                .Select(r => MapToViewModel(r))
                .ToList();

            return View(model);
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

            return View(MapToViewModel(review));
        }

        // GET: Kreiranje recenzije
        [HttpGet]
        public IActionResult Create(int reservationId)
        {
            var model = new CreateReviewViewModel
            {
                ReservationId = reservationId
            };

            return View(model);
        }

        // POST: Kreiranje recenzije
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateReviewViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            int userId = GetCurrentUserId();

            try
            {
                await _reviewService.AddReviewAsync(
                    userId,
                    model.ReservationId,
                    model.Rating,
                    model.Comment);

                TempData["Success"] =
                    "Recenzija je uspešno dodata.";

                return RedirectToAction(nameof(MyReviews));
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
                return View(model);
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

            var model = myReviews
                .Select(r => MapToViewModel(r))
                .ToList();

            return View(model);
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
