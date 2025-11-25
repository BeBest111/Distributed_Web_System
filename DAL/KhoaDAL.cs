using System.Data;
using System.Data.SqlClient;

namespace THITN.DAL
{
    public class KhoaDAL
    {
        private static KhoaDAL? instance;

        public static KhoaDAL Instance
        {
            get
            {
                if (instance == null)
                    instance = new KhoaDAL();
                return instance;
            }
        }

        private KhoaDAL() { }

        public DataTable GetAllKhoa()
        {
            string query = "SELECT * FROM KHOA";
            return DataProvider.Instance.ExecuteQuery(query);
        }

        public bool InsertKhoa(string maKhoa, string tenKhoa, string maCS)
        {
            string query = "INSERT INTO KHOA(MAKH, TENKH, MACS) VALUES (@maKhoa , @tenKhoa , @maCS)";
            int result = DataProvider.Instance.ExecuteNonQuery(query, new object[] { maKhoa, tenKhoa, maCS });
            return result > 0;
        }

        public bool UpdateKhoa(string maKhoa, string tenKhoa)
        {
            string query = "UPDATE KHOA SET TENKH = @tenKhoa WHERE MAKH = @maKhoa";
            int result = DataProvider.Instance.ExecuteNonQuery(query, new object[] { tenKhoa, maKhoa });
            return result > 0;
        }

        public bool DeleteKhoa(string maKhoa)
        {
            string query = "DELETE FROM KHOA WHERE MAKH = @maKhoa";
            int result = DataProvider.Instance.ExecuteNonQuery(query, new object[] { maKhoa });
            return result > 0;
        }
    }
}
