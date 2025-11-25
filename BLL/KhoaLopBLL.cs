using System.Data;
using THITN.DAL;

namespace THITN.BLL
{
    public class KhoaLopBLL
    {
        private static KhoaLopBLL? instance;

        public static KhoaLopBLL Instance
        {
            get
            {
                if (instance == null)
                    instance = new KhoaLopBLL();
                return instance;
            }
        }

        private KhoaLopBLL() { }

        // Khoa methods
        public DataTable GetAllKhoa()
        {
            return KhoaDAL.Instance.GetAllKhoa();
        }

        public bool InsertKhoa(string maKhoa, string tenKhoa, string maCS)
        {
            if (string.IsNullOrWhiteSpace(maKhoa) || string.IsNullOrWhiteSpace(tenKhoa) || string.IsNullOrWhiteSpace(maCS))
                return false;

            return KhoaDAL.Instance.InsertKhoa(maKhoa, tenKhoa, maCS);
        }

        public bool UpdateKhoa(string maKhoa, string tenKhoa)
        {
            if (string.IsNullOrWhiteSpace(maKhoa) || string.IsNullOrWhiteSpace(tenKhoa))
                return false;

            return KhoaDAL.Instance.UpdateKhoa(maKhoa, tenKhoa);
        }

        public bool DeleteKhoa(string maKhoa)
        {
            if (string.IsNullOrWhiteSpace(maKhoa))
                return false;

            return KhoaDAL.Instance.DeleteKhoa(maKhoa);
        }

        // Lop methods
        public DataTable GetAllLop()
        {
            return LopDAL.Instance.GetAllLop();
        }

        public DataTable GetLopByKhoa(string maKhoa)
        {
            return LopDAL.Instance.GetLopByKhoa(maKhoa);
        }

        public bool InsertLop(string maLop, string tenLop, string maKhoa)
        {
            if (string.IsNullOrWhiteSpace(maLop) || string.IsNullOrWhiteSpace(tenLop) || string.IsNullOrWhiteSpace(maKhoa))
                return false;

            return LopDAL.Instance.InsertLop(maLop, tenLop, maKhoa);
        }

        public bool UpdateLop(string maLop, string tenLop, string maKhoa)
        {
            if (string.IsNullOrWhiteSpace(maLop) || string.IsNullOrWhiteSpace(tenLop) || string.IsNullOrWhiteSpace(maKhoa))
                return false;

            return LopDAL.Instance.UpdateLop(maLop, tenLop, maKhoa);
        }

        public bool DeleteLop(string maLop)
        {
            if (string.IsNullOrWhiteSpace(maLop))
                return false;

            return LopDAL.Instance.DeleteLop(maLop);
        }
    }
}
