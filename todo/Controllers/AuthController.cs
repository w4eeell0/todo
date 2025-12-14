using Microsoft.AspNetCore.Mvc;
using todo.Services;
using todo.ViewModels;


namespace todo.Controllers
{
    public class AuthController : Controller
    {
        private readonly AuthService authService;

        public AuthController(AuthService authService)
        {
            this.authService = authService;
        }

        [Route("/login")]
        public IActionResult Login()
        {
            return View();
        }

        
        [HttpPost]
        [Route("/login")]
        public IActionResult Login(LoginVm vm)
        {
            if (!ModelState.IsValid)
            {
                return View();
            }

            authService.login(vm);

            return RedirectToActionPermanent("List","todo");

        }
    }
}
