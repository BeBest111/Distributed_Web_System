using Microsoft.AspNetCore.Mvc;
using THITN.BLL;

namespace THITN.Controllers
{
    public class LoginController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string userType, string coSo, string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                ViewBag.Error = "Vui lòng nhập đầy đủ thông tin!";
                return View("Index");
            }

            bool loginSuccess = false;
            string role = "";

            if (userType == "QuanTri")
            {
                // Đăng nhập Quản trị
                loginSuccess = QuanTriBLL.Instance.Login(username, password);
                role = "QuanTri";
                
                // Lấy thông tin quản trị để xác định vai trò và cơ sở
                if (loginSuccess)
                {
                    var qtInfo = QuanTriBLL.Instance.GetQuanTriInfo(username);
                    if (qtInfo.Rows.Count > 0)
                    {
                        string vaiTro = qtInfo.Rows[0]["VAITRO"].ToString();
                        string maCoSo = qtInfo.Rows[0]["MACOSO"].ToString();
                        
                        // Nếu là Trụ sở chính, set cơ sở mặc định là CS1
                        if (vaiTro == "TRUSOCHINH")
                        {
                            coSo = string.IsNullOrEmpty(coSo) ? "CS1" : coSo;
                        }
                        else
                        {
                            // Quản lý cơ sở chỉ truy cập cơ sở của mình
                            coSo = maCoSo;
                        }
                        
                        HttpContext.Session.SetString("VaiTro", vaiTro);
                    }
                }
            }
            else
            {
                // Set cơ sở hiện tại cho Giảng viên/Sinh viên
                if (string.IsNullOrWhiteSpace(coSo))
                {
                    ViewBag.Error = "Vui lòng chọn cơ sở!";
                    return View("Index");
                }
                
                DAL.DataProvider.Instance.CurrentCoSo = coSo;

                if (userType == "GiangVien")
                {
                    loginSuccess = GiangVienBLL.Instance.Login(username, password);
                    role = "GiangVien";
                }
                else if (userType == "SinhVien")
                {
                    loginSuccess = SinhVienBLL.Instance.Login(username, password);
                    role = "SinhVien";
                }
            }

            if (loginSuccess)
            {
                HttpContext.Session.SetString("Username", username);
                HttpContext.Session.SetString("Role", role);
                HttpContext.Session.SetString("CoSo", coSo);

                if (role == "QuanTri")
                {
                    return RedirectToAction("Index", "QuanTri");
                }
                else if (role == "GiangVien")
                {
                    return RedirectToAction("Index", "GiangVien");
                }
                else
                {
                    return RedirectToAction("Index", "SinhVien");
                }
            }
            else
            {
                ViewBag.Error = "Tên đăng nhập hoặc mật khẩu không đúng!";
                return View("Index");
            }
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index");
        }
    }
}
