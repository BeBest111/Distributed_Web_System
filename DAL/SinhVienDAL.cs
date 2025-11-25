using System.Data;
using System.Data.SqlClient;

namespace THITN.DAL
{
    public class SinhVienDAL
    {
        private static SinhVienDAL? instance;

        public static SinhVienDAL Instance
        {
            get
            {
                if (instance == null)
                    instance = new SinhVienDAL();
                return instance;
            }
        }

        private SinhVienDAL() { }

        public DataTable GetAllSinhVien()
        {
            string query = "SELECT * FROM SINHVIEN";
            return DataProvider.Instance.ExecuteQuery(query);
        }

        public DataTable GetSinhVienByLop(string maLop)
        {
            string query = "SELECT * FROM SINHVIEN WHERE MALOP = @maLop";
            return DataProvider.Instance.ExecuteQuery(query, new object[] { maLop });
        }

        public DataTable GetSinhVienByMaSV(string maSV)
        {
            string query = "SELECT * FROM SINHVIEN WHERE MASV = @maSV";
            return DataProvider.Instance.ExecuteQuery(query, new object[] { maSV });
        }

        public bool InsertSinhVien(string maSV, string ho, string ten, DateTime ngaySinh, string maLop, string password)
        {
            string query = "INSERT INTO SINHVIEN(MASV, HO, TEN, NGAYSINH, MALOP, PASSWORD) VALUES (@maSV , @ho , @ten , @ngaySinh , @maLop , @password)";
            int result = DataProvider.Instance.ExecuteNonQuery(query, new object[] { maSV, ho, ten, ngaySinh, maLop, password });
            return result > 0;
        }

        public bool UpdateSinhVien(string maSV, string ho, string ten, DateTime ngaySinh, string maLop, string password)
        {
            string query = "UPDATE SINHVIEN SET HO = @ho , TEN = @ten , NGAYSINH = @ngaySinh , MALOP = @maLop , PASSWORD = @password WHERE MASV = @maSV";
            int result = DataProvider.Instance.ExecuteNonQuery(query, new object[] { ho, ten, ngaySinh, maLop, password, maSV });
            return result > 0;
        }

        public bool DeleteSinhVien(string maSV)
        {
            string query = "DELETE FROM SINHVIEN WHERE MASV = @maSV";
            int result = DataProvider.Instance.ExecuteNonQuery(query, new object[] { maSV });
            return result > 0;
        }
    }
}
