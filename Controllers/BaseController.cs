using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace THITN.Controllers
{
    public class BaseController : Controller
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            base.OnActionExecuting(context);
            
            // Kiểm tra đăng nhập
            var username = HttpContext.Session.GetString("Username");
            if (string.IsNullOrEmpty(username))
            {
                context.Result = RedirectToAction("Index", "Login");
                return;
            }
            
            // Set cơ sở hiện tại từ session
            var coSo = HttpContext.Session.GetString("CoSo");
            if (!string.IsNullOrEmpty(coSo))
            {
                DAL.DataProvider.Instance.CurrentCoSo = coSo;
            }
        }
    }
}
