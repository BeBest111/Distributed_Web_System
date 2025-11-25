using Microsoft.AspNetCore.Mvc;
using THITN.BLL;
using System.Data;

namespace THITN.Controllers
{
    public class SinhVienController : BaseController
    {
        public IActionResult Index()
        {
            var username = HttpContext.Session.GetString("Username");
            var role = HttpContext.Session.GetString("Role");

            if (role == "SinhVien")
            {
                ViewBag.SinhVien = SinhVienBLL.Instance.GetSinhVienByMaSV(username!);
                return View("SinhVienDashboard");
            }
            else
            {
                ViewBag.SinhVien = SinhVienBLL.Instance.GetAllSinhVien();
                ViewBag.Lop = KhoaLopBLL.Instance.GetAllLop();
                return View();
            }
        }

        [HttpPost]
        public IActionResult Insert(string maSV, string ho, string ten, DateTime ngaySinh, string maLop, string password)
        {
            try
            {
                bool result = SinhVienBLL.Instance.InsertSinhVien(maSV, ho, ten, ngaySinh, maLop, password);
                if (result)
                    TempData["Success"] = "Thêm sinh viên thành công!";
                else
                    TempData["Error"] = "Thêm sinh viên thất bại!";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Lỗi: " + ex.Message;
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Update(string maSV, string ho, string ten, DateTime ngaySinh, string maLop, string password)
        {
            try
            {
                bool result = SinhVienBLL.Instance.UpdateSinhVien(maSV, ho, ten, ngaySinh, maLop, password);
                if (result)
                    TempData["Success"] = "Cập nhật sinh viên thành công!";
                else
                    TempData["Error"] = "Cập nhật sinh viên thất bại!";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Lỗi: " + ex.Message;
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Delete(string maSV)
        {
            try
            {
                bool result = SinhVienBLL.Instance.DeleteSinhVien(maSV);
                if (result)
                    TempData["Success"] = "Xóa sinh viên thành công!";
                else
                    TempData["Error"] = "Xóa sinh viên thất bại!";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Lỗi: " + ex.Message;
            }
            return RedirectToAction("Index");
        }

        [HttpGet]
        public JsonResult GetSinhVienByLop(string maLop)
        {
            DataTable dt = SinhVienBLL.Instance.GetSinhVienByLop(maLop);
            var list = new List<object>();
            foreach (DataRow row in dt.Rows)
            {
                list.Add(new
                {
                    MASV = row["MASV"],
                    HO = row["HO"],
                    TEN = row["TEN"],
                    NGAYSINH = row["NGAYSINH"],
                    MALOP = row["MALOP"]
                });
            }
            return Json(list);
        }
    }
}
