using System.Data;
using System.Data.SqlClient;

namespace THITN.DAL
{
    public class GiangVienDAL
    {
        private static GiangVienDAL? instance;

        public static GiangVienDAL Instance
        {
            get
            {
                if (instance == null)
                    instance = new GiangVienDAL();
                return instance;
            }
        }

        private GiangVienDAL() { }

        public DataTable GetAllGiangVien()
        {
            string query = "SELECT * FROM GIAOVIEN";
            return DataProvider.Instance.ExecuteQuery(query);
        }

        public DataTable GetGiangVienByKhoa(string maKhoa)
        {
            string query = "SELECT * FROM GIAOVIEN WHERE MAKH = @maKhoa";
            return DataProvider.Instance.ExecuteQuery(query, new object[] { maKhoa });
        }

        public DataTable GetGiangVienByMaGV(string maGV)
        {
            string query = "SELECT * FROM GIAOVIEN WHERE MAGV = @maGV";
            return DataProvider.Instance.ExecuteQuery(query, new object[] { maGV });
        }

        public bool InsertGiangVien(string maGV, string ho, string ten, string maKhoa, string password)
        {
            string query = "INSERT INTO GIAOVIEN(MAGV, HO, TEN, MAKH, PASSWORD) VALUES (@maGV , @ho , @ten , @maKhoa , @password)";
            int result = DataProvider.Instance.ExecuteNonQuery(query, new object[] { maGV, ho, ten, maKhoa, password });
            return result > 0;
        }

        public bool UpdateGiangVien(string maGV, string ho, string ten, string maKhoa, string password)
        {
            string query = "UPDATE GIAOVIEN SET HO = @ho , TEN = @ten , MAKH = @maKhoa , PASSWORD = @password WHERE MAGV = @maGV";
            int result = DataProvider.Instance.ExecuteNonQuery(query, new object[] { ho, ten, maKhoa, password, maGV });
            return result > 0;
        }

        public bool DeleteGiangVien(string maGV)
        {
            string query = "DELETE FROM GIAOVIEN WHERE MAGV = @maGV";
            int result = DataProvider.Instance.ExecuteNonQuery(query, new object[] { maGV });
            return result > 0;
        }
    }
}
