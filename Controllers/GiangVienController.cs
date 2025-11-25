using Microsoft.AspNetCore.Mvc;
using THITN.BLL;
using System.Data;

namespace THITN.Controllers
{
    public class GiangVienController : BaseController
    {
        public IActionResult Index()
        {
            var role = HttpContext.Session.GetString("Role");

            if (role == "GiangVien")
            {
                var username = HttpContext.Session.GetString("Username");
                ViewBag.GiangVien = GiangVienBLL.Instance.GetGiangVienByMaGV(username!);
                return View("GiangVienDashboard");
            }
            else
            {
                ViewBag.GiangVien = GiangVienBLL.Instance.GetAllGiangVien();
                ViewBag.Khoa = KhoaLopBLL.Instance.GetAllKhoa();
                return View();
            }
        }

        [HttpPost]
        public IActionResult Insert(string maGV, string ho, string ten, string maKhoa, string password)
        {
            try
            {
                bool result = GiangVienBLL.Instance.InsertGiangVien(maGV, ho, ten, maKhoa, password);
                if (result)
                    TempData["Success"] = "Thêm giảng viên thành công!";
                else
                    TempData["Error"] = "Thêm giảng viên thất bại!";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Lỗi: " + ex.Message;
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Update(string maGV, string ho, string ten, string maKhoa, string password)
        {
            try
            {
                bool result = GiangVienBLL.Instance.UpdateGiangVien(maGV, ho, ten, maKhoa, password);
                if (result)
                    TempData["Success"] = "Cập nhật giảng viên thành công!";
                else
                    TempData["Error"] = "Cập nhật giảng viên thất bại!";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Lỗi: " + ex.Message;
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Delete(string maGV)
        {
            try
            {
                bool result = GiangVienBLL.Instance.DeleteGiangVien(maGV);
                if (result)
                    TempData["Success"] = "Xóa giảng viên thành công!";
                else
                    TempData["Error"] = "Xóa giảng viên thất bại!";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Lỗi: " + ex.Message;
            }
            return RedirectToAction("Index");
        }

        [HttpGet]
        public JsonResult GetGiangVienByKhoa(string maKhoa)
        {
            DataTable dt = GiangVienBLL.Instance.GetGiangVienByKhoa(maKhoa);
            var list = new List<object>();
            foreach (DataRow row in dt.Rows)
            {
                list.Add(new
                {
                    MAGV = row["MAGV"],
                    HO = row["HO"],
                    TEN = row["TEN"],
                    MAKH = row["MAKH"]
                });
            }
            return Json(list);
        }
    }
}
