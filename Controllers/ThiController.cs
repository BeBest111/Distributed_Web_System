using Microsoft.AspNetCore.Mvc;
using THITN.BLL;
using System.Data;

namespace THITN.Controllers
{
    public class ThiController : BaseController
    {
        public IActionResult Index()
        {
            var username = HttpContext.Session.GetString("Username");
            
            ViewBag.SinhVien = SinhVienBLL.Instance.GetSinhVienByMaSV(username!);
            ViewBag.MonHoc = MonHocBLL.Instance.GetAllMonHoc();
            
            return View();
        }

        [HttpGet]
        public JsonResult GetThongTinThi(string maMH, DateTime ngayThi)
        {
            try
            {
                var username = HttpContext.Session.GetString("Username");
                
                // Lấy thông tin sinh viên
                DataTable dtSV = SinhVienBLL.Instance.GetSinhVienByMaSV(username!);
                if (dtSV.Rows.Count == 0)
                    return Json(new { success = false, message = "Không tìm thấy thông tin sinh viên!" });

                string maLop = dtSV.Rows[0]["MALOP"].ToString()!;

                // Lấy thông tin đăng ký thi
                DataTable dtDK = ThiBLL.Instance.GetDangKyByMonHocLop(maMH, maLop);
                if (dtDK.Rows.Count == 0)
                    return Json(new { success = false, message = "Lớp chưa được đăng ký thi môn này!" });

                var list = new List<object>();
                foreach (DataRow row in dtDK.Rows)
                {
                    DateTime ngayThiDK = Convert.ToDateTime(row["NGAYTHI"]);
                    if (ngayThiDK.Date == ngayThi.Date)
                    {
                        list.Add(new
                        {
                            TRINHDO = row["TRINHDO"],
                            LAN = row["LAN"],
                            SOCAUTHI = row["SOCAUTHI"],
                            THOIGIAN = row["THOIGIAN"]
                        });
                    }
                }

                return Json(new { success = true, data = list });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        public JsonResult BatDauThi(string maMH, string trinhDo, int lanThi, int soCau)
        {
            try
            {
                var coSo = HttpContext.Session.GetString("CoSo");
                
                // Lấy câu hỏi ngẫu nhiên
                DataTable dtCauHoi = BoDeBLL.Instance.GetRandomQuestions(maMH, trinhDo, soCau, coSo!);
                
                var list = new List<object>();
                foreach (DataRow row in dtCauHoi.Rows)
                {
                    list.Add(new
                    {
                        CAUHOI = row["CAUHOI"],
                        NOIDUNG = row["NOIDUNG"],
                        A = row["A"],
                        B = row["B"],
                        C = row["C"],
                        D = row["D"]
                    });
                }

                return Json(new { success = true, data = list });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        public JsonResult NopBai(string maMH, int lanThi, string cauTraLoi)
        {
            try
            {
                var username = HttpContext.Session.GetString("Username");
                
                // Parse câu trả lời (format: cauHoi1:A,cauHoi2:B,...)
                string[] answers = cauTraLoi.Split(',');
                int soCauDung = 0;
                int tongSoCau = answers.Length;

                // Lấy tất cả câu hỏi để check đáp án
                DataTable dtBoDe = BoDeBLL.Instance.GetAllBoDe();

                foreach (string answer in answers)
                {
                    if (string.IsNullOrEmpty(answer)) continue;
                    
                    string[] parts = answer.Split(':');
                    if (parts.Length < 2) continue;
                    
                    int cauHoi = int.Parse(parts[0]);
                    string daDung = parts[1];

                    // Kiểm tra đáp án
                    foreach (DataRow row in dtBoDe.Rows)
                    {
                        if (Convert.ToInt32(row["CAUHOI"]) == cauHoi)
                        {
                            if (row["DAP_AN"].ToString() == daDung)
                            {
                                soCauDung++;
                            }
                            break;
                        }
                    }
                }

                // Tính điểm
                float diem = tongSoCau > 0 ? (float)soCauDung / tongSoCau * 10 : 0;
                diem = (float)Math.Round(diem, 2);

                // Lưu điểm vào BANGDIEM
                ThiBLL.Instance.LuuKetQuaThi(username!, maMH, lanThi, DateTime.Now, diem);

                return Json(new { success = true, diem = diem, soCauDung = soCauDung, tongSoCau = tongSoCau });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        private void CheckLogin()
        {
            var username = HttpContext.Session.GetString("Username");
            var role = HttpContext.Session.GetString("Role");
            if (string.IsNullOrEmpty(username) || role != "SinhVien")
            {
                Response.Redirect("/Login");
            }
        }
    }
}
