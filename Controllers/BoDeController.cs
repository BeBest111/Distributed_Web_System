using Microsoft.AspNetCore.Mvc;
using THITN.BLL;
using System.Data;

namespace THITN.Controllers
{
    public class BoDeController : BaseController
    {
        public IActionResult Index()
        {
            var username = HttpContext.Session.GetString("Username");
            var role = HttpContext.Session.GetString("Role");

            if (role == "GiangVien")
            {
                ViewBag.BoDe = BoDeBLL.Instance.GetBoDeByGiangVien(username!);
            }
            else
            {
                ViewBag.BoDe = BoDeBLL.Instance.GetAllBoDe();
            }

            ViewBag.MonHoc = MonHocBLL.Instance.GetAllMonHoc();
            ViewBag.Username = username;
            return View();
        }

        [HttpPost]
        public IActionResult Insert(string maMH, string trinhDo, string noiDung, string a, string b, string c, string d, string dapAn)
        {
            try
            {
                var username = HttpContext.Session.GetString("Username");
                bool result = BoDeBLL.Instance.InsertBoDe(maMH, username!, trinhDo, noiDung, a, b, c, d, dapAn);
                if (result)
                    TempData["Success"] = "Thêm câu hỏi thành công!";
                else
                    TempData["Error"] = "Thêm câu hỏi thất bại!";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Lỗi: " + ex.Message;
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Update(int caTH, string maMH, string trinhDo, string noiDung, string a, string b, string c, string d, string dapAn)
        {
            try
            {
                var username = HttpContext.Session.GetString("Username");
                bool result = BoDeBLL.Instance.UpdateBoDe(caTH, maMH, username!, trinhDo, noiDung, a, b, c, d, dapAn);
                if (result)
                    TempData["Success"] = "Cập nhật câu hỏi thành công!";
                else
                    TempData["Error"] = "Cập nhật câu hỏi thất bại!";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Lỗi: " + ex.Message;
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Delete(int caTH)
        {
            try
            {
                bool result = BoDeBLL.Instance.DeleteBoDe(caTH);
                if (result)
                    TempData["Success"] = "Xóa câu hỏi thành công!";
                else
                    TempData["Error"] = "Xóa câu hỏi thất bại!";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Lỗi: " + ex.Message;
            }
            return RedirectToAction("Index");
        }

        private void CheckLogin()
        {
            var username = HttpContext.Session.GetString("Username");
            var role = HttpContext.Session.GetString("Role");
            if (string.IsNullOrEmpty(username) || role != "GiangVien")
            {
                Response.Redirect("/Login");
            }
        }
    }
}
