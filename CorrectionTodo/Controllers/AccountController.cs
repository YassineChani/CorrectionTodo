using CorrectionTodo.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace CorrectionTodo.Controllers
{
    public class AccountController : Controller
    {
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(LoginViewModel vm)
        {
            if (vm.Login == "admin" && vm.Password == "123")
            {
                HttpContext.Session.SetString("User", vm.Login);
                return RedirectToAction("Index", "Todos");
            }

            ViewBag.Error = "Login incorrect";
            return View(vm);
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}
