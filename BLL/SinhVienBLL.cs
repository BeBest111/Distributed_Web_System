using System.Data;
using THITN.DAL;

namespace THITN.BLL
{
    public class SinhVienBLL
    {
        private static SinhVienBLL? instance;

        public static SinhVienBLL Instance
        {
            get
            {
                if (instance == null)
                    instance = new SinhVienBLL();
                return instance;
            }
        }

        private SinhVienBLL() { }

        public DataTable GetAllSinhVien()
        {
            return SinhVienDAL.Instance.GetAllSinhVien();
        }

        public DataTable GetSinhVienByLop(string maLop)
        {
            return SinhVienDAL.Instance.GetSinhVienByLop(maLop);
        }

        public DataTable GetSinhVienByMaSV(string maSV)
        {
            return SinhVienDAL.Instance.GetSinhVienByMaSV(maSV);
        }

        public bool InsertSinhVien(string maSV, string ho, string ten, DateTime ngaySinh, string maLop, string password)
        {
            if (string.IsNullOrWhiteSpace(maSV) || string.IsNullOrWhiteSpace(ho) || string.IsNullOrWhiteSpace(ten))
                return false;

            return SinhVienDAL.Instance.InsertSinhVien(maSV, ho, ten, ngaySinh, maLop, password);
        }

        public bool UpdateSinhVien(string maSV, string ho, string ten, DateTime ngaySinh, string maLop, string password)
        {
            if (string.IsNullOrWhiteSpace(maSV) || string.IsNullOrWhiteSpace(ho) || string.IsNullOrWhiteSpace(ten))
                return false;

            return SinhVienDAL.Instance.UpdateSinhVien(maSV, ho, ten, ngaySinh, maLop, password);
        }

        public bool DeleteSinhVien(string maSV)
        {
            if (string.IsNullOrWhiteSpace(maSV))
                return false;

            return SinhVienDAL.Instance.DeleteSinhVien(maSV);
        }

        public bool Login(string username, string password)
        {
            DataTable dt = SinhVienDAL.Instance.GetSinhVienByMaSV(username);
            if (dt.Rows.Count > 0)
            {
                return dt.Rows[0]["PASSWORD"].ToString() == password;
            }
            return false;
        }
    }
}
