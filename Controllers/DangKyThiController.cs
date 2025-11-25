using Microsoft.AspNetCore.Mvc;
using THITN.BLL;
using System.Data;

namespace THITN.Controllers
{
    public class DangKyThiController : BaseController
    {
        public IActionResult Index()
        {
            var username = HttpContext.Session.GetString("Username");
            
            ViewBag.DangKy = ThiBLL.Instance.GetAllDangKy();
            ViewBag.Lop = KhoaLopBLL.Instance.GetAllLop();
            ViewBag.MonHoc = MonHocBLL.Instance.GetAllMonHoc();
            ViewBag.Username = username;
            
            return View();
        }

        [HttpPost]
        public IActionResult DangKy(string maLop, string maMH, string trinhDo, DateTime ngayThi, int lanThi, int soCau, int thoiGian)
        {
            try
            {
                var username = HttpContext.Session.GetString("Username");
                bool result = ThiBLL.Instance.DangKyThi(username!, maLop, maMH, trinhDo, ngayThi, lanThi, soCau, thoiGian);
                if (result)
                    TempData["Success"] = "Đăng ký thi thành công!";
                else
                    TempData["Error"] = "Đăng ký thi thất bại!";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Lỗi: " + ex.Message;
            }
            return RedirectToAction("Index");
        }

        [HttpGet]
        public JsonResult GetDangKyByLop(string maLop)
        {
            DataTable dt = ThiBLL.Instance.GetDangKyByLop(maLop);
            var list = new List<object>();
            foreach (DataRow row in dt.Rows)
            {
                list.Add(new
                {
                    MAGV = row["MAGV"],
                    MALOP = row["MALOP"],
                    MAMH = row["MAMH"],
                    TRINHDO = row["TRINHDO"],
                    NGAYTHI = row["NGAYTHI"],
                    LANTHI = row["LANTHI"],
                    SOCAU = row["SOCAU"],
                    THOIGIAN = row["THOIGIAN"]
                });
            }
            return Json(list);
        }

        [HttpPost]
        public IActionResult Delete(string maGV, string maLop, string maMH, int lanThi)
        {
            try
            {
                bool result = ThiBLL.Instance.DeleteDangKy(maGV, maLop, maMH, lanThi);
                if (result)
                    TempData["Success"] = "Xóa đăng ký thi thành công!";
                else
                    TempData["Error"] = "Xóa đăng ký thi thất bại!";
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
