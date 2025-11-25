using Microsoft.AspNetCore.Mvc;
using THITN.BLL;
using System.Data;

namespace THITN.Controllers
{
    public class KhoaLopController : BaseController
    {
        public IActionResult Index()
        {
            ViewBag.Khoa = KhoaLopBLL.Instance.GetAllKhoa();
            ViewBag.Lop = KhoaLopBLL.Instance.GetAllLop();
            return View();
        }

        // Khoa Actions
        [HttpPost]
        public IActionResult InsertKhoa(string maKhoa, string tenKhoa, string? maCS)
        {
            try
            {
                // Nếu admin không chọn cơ sở, lấy từ session
                if (string.IsNullOrEmpty(maCS))
                {
                    maCS = HttpContext.Session.GetString("CoSo");
                }
                
                bool result = KhoaLopBLL.Instance.InsertKhoa(maKhoa, tenKhoa, maCS!);
                if (result)
                    TempData["Success"] = "Thêm khoa thành công!";
                else
                    TempData["Error"] = "Thêm khoa thất bại!";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Lỗi: " + ex.Message;
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult UpdateKhoa(string maKhoa, string tenKhoa)
        {
            try
            {
                bool result = KhoaLopBLL.Instance.UpdateKhoa(maKhoa, tenKhoa);
                if (result)
                    TempData["Success"] = "Cập nhật khoa thành công!";
                else
                    TempData["Error"] = "Cập nhật khoa thất bại!";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Lỗi: " + ex.Message;
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult DeleteKhoa(string maKhoa)
        {
            try
            {
                bool result = KhoaLopBLL.Instance.DeleteKhoa(maKhoa);
                if (result)
                    TempData["Success"] = "Xóa khoa thành công!";
                else
                    TempData["Error"] = "Xóa khoa thất bại!";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Lỗi: " + ex.Message;
            }
            return RedirectToAction("Index");
        }

        // Lop Actions
        [HttpPost]
        public IActionResult InsertLop(string maLop, string tenLop, string maKhoa)
        {
            try
            {
                bool result = KhoaLopBLL.Instance.InsertLop(maLop, tenLop, maKhoa);
                if (result)
                    TempData["Success"] = "Thêm lớp thành công!";
                else
                    TempData["Error"] = "Thêm lớp thất bại!";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Lỗi: " + ex.Message;
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult UpdateLop(string maLop, string tenLop, string maKhoa)
        {
            try
            {
                bool result = KhoaLopBLL.Instance.UpdateLop(maLop, tenLop, maKhoa);
                if (result)
                    TempData["Success"] = "Cập nhật lớp thành công!";
                else
                    TempData["Error"] = "Cập nhật lớp thất bại!";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Lỗi: " + ex.Message;
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult DeleteLop(string maLop)
        {
            try
            {
                bool result = KhoaLopBLL.Instance.DeleteLop(maLop);
                if (result)
                    TempData["Success"] = "Xóa lớp thành công!";
                else
                    TempData["Error"] = "Xóa lớp thất bại!";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Lỗi: " + ex.Message;
            }
            return RedirectToAction("Index");
        }

        [HttpGet]
        public JsonResult GetLopByKhoa(string maKhoa)
        {
            DataTable dt = KhoaLopBLL.Instance.GetLopByKhoa(maKhoa);
            var list = new List<object>();
            foreach (DataRow row in dt.Rows)
            {
                list.Add(new
                {
                    MALOP = row["MALOP"],
                    TENLOP = row["TENLOP"],
                    MAKH = row["MAKH"]
                });
            }
            return Json(list);
        }
    }
}
