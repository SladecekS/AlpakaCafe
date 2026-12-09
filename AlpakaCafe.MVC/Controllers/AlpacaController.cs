using AlpakaCafe.BLL.Interfaces;
using AlpakaCafe.DAL.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AlpakaCafe.MVC.Controllers
{
    public class AlpacaController : Controller
    {
        private readonly IAlpacaService _alpacaService;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public AlpacaController(
            IAlpacaService alpacaService,
            IWebHostEnvironment webHostEnvironment)
        {
            _alpacaService = alpacaService;
            _webHostEnvironment = webHostEnvironment;
        }

        // 1. Prikaz aktivnih alpaka
        [Authorize]
        public async Task<IActionResult> Index()
        {
            var alpacas =
                await _alpacaService.GetActiveAlpacasAsync();

            return View(alpacas);
        }

        // 2. Detalji alpake
        [Authorize]
        public async Task<IActionResult> Details(int id)
        {
            var alpaca =
                await _alpacaService.GetAlpacaByIdAsync(id);

            if (alpaca == null || !alpaca.IsActive)
                return NotFound();

            return View(alpaca);
        }

        // 3. Dodavanje alpake - GET
        [Authorize(Roles = "Admin")]
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // 4. Dodavanje alpake - POST
        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            Alpaca alpaca,
            IFormFile? imageFile)
        {
            if (imageFile != null)
            {
                if (!IsValidImage(imageFile))
                {
                    ModelState.AddModelError(
                        "ImageUrl",
                        "Dozvoljene su JPG, JPEG, PNG i WEBP slike do 5 MB.");
                }
            }

            if (!ModelState.IsValid)
                return View(alpaca);

            if (imageFile != null)
            {
                alpaca.ImageUrl = await SaveImageAsync(imageFile);
            }

            alpaca.IsActive = true;

            await _alpacaService.AddAlpacaAsync(alpaca);

            TempData["SuccessMessage"] =
                "Alpaka je uspešno dodata.";

            return RedirectToAction(nameof(Index));
        }

        // 5. Izmena alpake - GET
        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var alpaca =
                await _alpacaService.GetAlpacaByIdAsync(id);

            if (alpaca == null)
                return NotFound();

            return View(alpaca);
        }

        // 6. Izmena alpake - POST
        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            Alpaca alpaca,
            IFormFile? imageFile)
        {
            if (id != alpaca.AlpacaId)
                return BadRequest();

            var existingAlpaca =
                await _alpacaService.GetAlpacaByIdAsync(id);

            if (existingAlpaca == null)
                return NotFound();

            if (imageFile != null)
            {
                if (!IsValidImage(imageFile))
                {
                    ModelState.AddModelError(
                        "ImageUrl",
                        "Dozvoljene su JPG, JPEG, PNG i WEBP slike do 5 MB.");
                }
            }

            if (!ModelState.IsValid)
                return View(alpaca);

            if (imageFile != null)
            {
                string? oldImage = existingAlpaca.ImageUrl;

                alpaca.ImageUrl = await SaveImageAsync(imageFile);

                DeleteImage(oldImage);
            }
            else
            {
                alpaca.ImageUrl = existingAlpaca.ImageUrl;
            }

            await _alpacaService.UpdateAlpacaAsync(alpaca);

            TempData["SuccessMessage"] =
                "Podaci o alpaki su uspešno izmenjeni.";

            return RedirectToAction(nameof(Index));
        }

        // 7. Trajno brisanje alpake
        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var alpaca =
                    await _alpacaService.GetAlpacaByIdAsync(id);

                if (alpaca == null)
                    return NotFound();

                string? imageUrl = alpaca.ImageUrl;

                await _alpacaService.DeleteAlpacaAsync(id);

                DeleteImage(imageUrl);

                TempData["SuccessMessage"] =
                    "Alpaka je uspešno obrisana.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }

        // 8. Validacija slike
        private bool IsValidImage(IFormFile imageFile)
        {
            string[] allowedExtensions =
            {
                ".jpg", ".jpeg", ".png", ".webp"
            };

            string extension =
                Path.GetExtension(imageFile.FileName).ToLowerInvariant();

            return allowedExtensions.Contains(extension)
                   && imageFile.Length > 0
                   && imageFile.Length <= 5 * 1024 * 1024;
        }

        // 9. Čuvanje slike
        private async Task<string> SaveImageAsync(IFormFile imageFile)
        {
            string uploadsFolder = Path.Combine(
                _webHostEnvironment.WebRootPath,
                "images",
                "alpacas");

            Directory.CreateDirectory(uploadsFolder);

            string extension =
                Path.GetExtension(imageFile.FileName).ToLowerInvariant();

            string uniqueFileName =
                Guid.NewGuid().ToString() + extension;

            string filePath =
                Path.Combine(uploadsFolder, uniqueFileName);

            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await imageFile.CopyToAsync(fileStream);
            }

            return "/images/alpacas/" + uniqueFileName;
        }

        // 10. Brisanje slike sa servera
        private void DeleteImage(string? imageUrl)
        {
            if (string.IsNullOrEmpty(imageUrl))
                return;

            string fileName = Path.GetFileName(imageUrl);

            string uploadsFolder = Path.GetFullPath(
                Path.Combine(
                    _webHostEnvironment.WebRootPath,
                    "images",
                    "alpacas"));

            string filePath = Path.GetFullPath(
                Path.Combine(uploadsFolder, fileName));

            if (!filePath.StartsWith(
                    uploadsFolder + Path.DirectorySeparatorChar,
                    StringComparison.OrdinalIgnoreCase))
                return;

            if (System.IO.File.Exists(filePath))
            {
                System.IO.File.Delete(filePath);
            }
        }
    }
}
