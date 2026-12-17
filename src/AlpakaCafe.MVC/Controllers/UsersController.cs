using AlpakaCafe.BLL.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AlpakaCafe.MVC.ViewModels;


namespace AlpakaCafe.MVC.Controllers
{
    [Authorize(Roles = "Admin")]
    public class UsersController : Controller
    {
        private readonly IUserService _userService;

        public UsersController(IUserService userService)
        {
            _userService = userService;
        }

        public IActionResult Index()
        {
            var users = _userService.GetAllUsers()
                .Select(u => new AdminUserViewModel
                {
                    UserId = u.UserId,
                    Name = u.Name,
                    LastName = u.LastName,
                    Email = u.Email,
                    PhoneNumber = u.PhoneNumber,
                    RoleName = u.Role.Name
                })
                .ToList();

            return View(users);
        }
    }
}
