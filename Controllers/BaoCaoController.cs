using Microsoft.AspNetCore.Mvc;
using THITN.BLL;
using System.Data;

namespace THITN.Controllers
{
    public class BaoCaoController : BaseController
    {
        public IActionResult Index()
        {
            // Redirect to DanhSachDangKy as default
            return RedirectToAction("DanhSachDangKy");
        }

        public IActionResult XemKetQua()
        {
            var username = HttpContext.Session.GetString("Username");
            
            ViewBag.MonHoc = MonHocBLL.Instance.GetAllMonHoc();
            ViewBag.Username = username;
            
            return View();
        }

        [HttpGet]
        public JsonResult GetChiTietBaiThi(string maMH, int lanThi)
        {
            try
            {
                // Tính năng xem chi tiết câu trả lời cần bảng CT_BAITHI
                // Hiện tại database chỉ có bảng BANGDIEM lưu điểm tổng
                return Json(new { success = false, message = "Chức năng xem chi tiết bài thi đang được phát triển. Hiện tại chỉ lưu điểm tổng trong bảng điểm." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        public IActionResult BangDiem()
        {
            ViewBag.Lop = KhoaLopBLL.Instance.GetAllLop();
            ViewBag.MonHoc = MonHocBLL.Instance.GetAllMonHoc();
            
            return View();
        }

        [HttpGet]
        public JsonResult GetBangDiem(string maLop, string maMH, int lanThi)
        {
            try
            {
                DataTable dt = ThiBLL.Instance.GetBangDiemByLopMonHoc(maLop, maMH, lanThi);
                
                var list = new List<object>();
                int stt = 1;
                foreach (DataRow row in dt.Rows)
                {
                    list.Add(new
                    {
                        STT = stt++,
                        MASV = row["MASV"],
                        HO = row["HO"],
                        TEN = row["TEN"],
                        DIEM = row["DIEM"],
                        DIEMCHU = row["DIEMCHU"]
                    });
                }

                return Json(new { success = true, data = list });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        public IActionResult DanhSachDangKy()
        {
            return View();
        }

        [HttpGet]
        public JsonResult GetDanhSachDangKy(DateTime tuNgay, DateTime denNgay)
        {
            try
            {
                var coSo = HttpContext.Session.GetString("CoSo");
                var vaiTro = HttpContext.Session.GetString("VaiTro");
                
                List<object> allData = new List<object>();
                
                // Nếu là TRUSOCHINH (admin) thì xem cả 2 cơ sở
                if (vaiTro == "TRUSOCHINH")
                {
                    // Lấy dữ liệu CS1
                    DataTable dtCS1 = ThiBLL.Instance.GetBaoCaoDangKy(tuNgay, denNgay, "CS1");
                    var listCS1 = new List<object>();
                    foreach (DataRow row in dtCS1.Rows)
                    {
                        listCS1.Add(new
                        {
                            CoSo = "CS1",
                            STT = row["STT"],
                            TENLOP = row["TENLOP"],
                            TENMH = row["TENMH"],
                            GIANGVIEN = row["GIANGVIEN"],
                            SOCAUTHI = row["SOCAUTHI"],
                            NGAYTHI = Convert.ToDateTime(row["NGAYTHI"]).ToString("dd/MM/yyyy"),
                            NgayThiSort = Convert.ToDateTime(row["NGAYTHI"]),
                            LAN = row["LAN"],
                            DATHI = row["DATHI"],
                            GHICHU = row["GHICHU"]
                        });
                    }
                    
                    // Lấy dữ liệu CS2
                    DataTable dtCS2 = ThiBLL.Instance.GetBaoCaoDangKy(tuNgay, denNgay, "CS2");
                    var listCS2 = new List<object>();
                    foreach (DataRow row in dtCS2.Rows)
                    {
                        listCS2.Add(new
                        {
                            CoSo = "CS2",
                            STT = row["STT"],
                            TENLOP = row["TENLOP"],
                            TENMH = row["TENMH"],
                            GIANGVIEN = row["GIANGVIEN"],
                            SOCAUTHI = row["SOCAUTHI"],
                            NGAYTHI = Convert.ToDateTime(row["NGAYTHI"]).ToString("dd/MM/yyyy"),
                            NgayThiSort = Convert.ToDateTime(row["NGAYTHI"]),
                            LAN = row["LAN"],
                            DATHI = row["DATHI"],
                            GHICHU = row["GHICHU"]
                        });
                    }
                    
                    // Gộp 2 danh sách và nhóm theo cơ sở, sắp xếp theo ngày thi
                    return Json(new { success = true, dataCS1 = listCS1, dataCS2 = listCS2, isAdmin = true });
                }
                else
                {
                    // Chỉ xem cơ sở của mình
                    DataTable dt = ThiBLL.Instance.GetBaoCaoDangKy(tuNgay, denNgay, coSo!);
                    
                    var list = new List<object>();
                    foreach (DataRow row in dt.Rows)
                    {
                        list.Add(new
                        {
                            STT = row["STT"],
                            TENLOP = row["TENLOP"],
                            TENMH = row["TENMH"],
                            GIANGVIEN = row["GIANGVIEN"],
                            SOCAUTHI = row["SOCAUTHI"],
                            NGAYTHI = Convert.ToDateTime(row["NGAYTHI"]).ToString("dd/MM/yyyy"),
                            LAN = row["LAN"],
                            DATHI = row["DATHI"],
                            GHICHU = row["GHICHU"]
                        });
                    }

                    return Json(new { success = true, data = list, coSo = coSo, isAdmin = false });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }
    }
}
