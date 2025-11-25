using Microsoft.AspNetCore.Mvc;
using THITN.BLL;
using System.Data;

namespace THITN.Controllers
{
    public class MonHocController : BaseController
    {
        public IActionResult Index()
        {
            ViewBag.MonHoc = MonHocBLL.Instance.GetAllMonHoc();
            return View();
        }

        [HttpPost]
        public IActionResult Insert(string maMH, string tenMH)
        {
            try
            {
                bool result = MonHocBLL.Instance.InsertMonHoc(maMH, tenMH);
                if (result)
                    TempData["Success"] = "Thêm môn học thành công!";
                else
                    TempData["Error"] = "Thêm môn học thất bại!";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Lỗi: " + ex.Message;
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Update(string maMH, string tenMH)
        {
            try
            {
                bool result = MonHocBLL.Instance.UpdateMonHoc(maMH, tenMH);
                if (result)
                    TempData["Success"] = "Cập nhật môn học thành công!";
                else
                    TempData["Error"] = "Cập nhật môn học thất bại!";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Lỗi: " + ex.Message;
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Delete(string maMH)
        {
            try
            {
                // Kiểm tra xem môn học có đang được sử dụng trong bộ đề không
                if (MonHocBLL.Instance.IsMonHocUsedInBoDe(maMH))
                {
                    TempData["Error"] = "Không thể xóa môn học này vì đang có đề thi sử dụng. Vui lòng xóa các đề thi liên quan trước!";
                    return RedirectToAction("Index");
                }

                bool result = MonHocBLL.Instance.DeleteMonHoc(maMH);
                if (result)
                    TempData["Success"] = "Xóa môn học thành công!";
                else
                    TempData["Error"] = "Xóa môn học thất bại!";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Lỗi: " + ex.Message;
            }
            return RedirectToAction("Index");
        }
    }
}
