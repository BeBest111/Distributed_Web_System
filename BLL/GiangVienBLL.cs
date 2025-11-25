using System.Data;
using THITN.DAL;

namespace THITN.BLL
{
    public class GiangVienBLL
    {
        private static GiangVienBLL? instance;

        public static GiangVienBLL Instance
        {
            get
            {
                if (instance == null)
                    instance = new GiangVienBLL();
                return instance;
            }
        }

        private GiangVienBLL() { }

        public DataTable GetAllGiangVien()
        {
            return GiangVienDAL.Instance.GetAllGiangVien();
        }

        public DataTable GetGiangVienByKhoa(string maKhoa)
        {
            return GiangVienDAL.Instance.GetGiangVienByKhoa(maKhoa);
        }

        public DataTable GetGiangVienByMaGV(string maGV)
        {
            return GiangVienDAL.Instance.GetGiangVienByMaGV(maGV);
        }

        public bool InsertGiangVien(string maGV, string ho, string ten, string maKhoa, string password)
        {
            if (string.IsNullOrWhiteSpace(maGV) || string.IsNullOrWhiteSpace(ho) || string.IsNullOrWhiteSpace(ten))
                return false;

            return GiangVienDAL.Instance.InsertGiangVien(maGV, ho, ten, maKhoa, password);
        }

        public bool UpdateGiangVien(string maGV, string ho, string ten, string maKhoa, string password)
        {
            if (string.IsNullOrWhiteSpace(maGV) || string.IsNullOrWhiteSpace(ho) || string.IsNullOrWhiteSpace(ten))
                return false;

            return GiangVienDAL.Instance.UpdateGiangVien(maGV, ho, ten, maKhoa, password);
        }

        public bool DeleteGiangVien(string maGV)
        {
            if (string.IsNullOrWhiteSpace(maGV))
                return false;

            return GiangVienDAL.Instance.DeleteGiangVien(maGV);
        }

        public bool Login(string username, string password)
        {
            DataTable dt = GiangVienDAL.Instance.GetGiangVienByMaGV(username);
            if (dt.Rows.Count > 0)
            {
                return dt.Rows[0]["PASSWORD"].ToString() == password;
            }
            return false;
        }
    }
}
