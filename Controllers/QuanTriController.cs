using Microsoft.AspNetCore.Mvc;

namespace THITN.Controllers
{
    public class QuanTriController : Controller
    {
        public IActionResult Index()
        {
            var username = HttpContext.Session.GetString("Username");
            var role = HttpContext.Session.GetString("Role");
            var vaiTro = HttpContext.Session.GetString("VaiTro");

            if (string.IsNullOrEmpty(username) || role != "QuanTri")
            {
                return RedirectToAction("Index", "Login");
            }

            ViewBag.Username = username;
            ViewBag.VaiTro = vaiTro;
            ViewBag.CoSo = HttpContext.Session.GetString("CoSo");

            return View();
        }
    }
}
