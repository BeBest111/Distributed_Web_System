using System.Data;
using System.Data.SqlClient;

namespace THITN.DAL
{
    public class LopDAL
    {
        private static LopDAL? instance;

        public static LopDAL Instance
        {
            get
            {
                if (instance == null)
                    instance = new LopDAL();
                return instance;
            }
        }

        private LopDAL() { }

        public DataTable GetAllLop()
        {
            string query = "SELECT * FROM LOP";
            return DataProvider.Instance.ExecuteQuery(query);
        }

        public DataTable GetLopByKhoa(string maKhoa)
        {
            string query = "SELECT * FROM LOP WHERE MAKH = @maKhoa";
            return DataProvider.Instance.ExecuteQuery(query, new object[] { maKhoa });
        }

        public bool InsertLop(string maLop, string tenLop, string maKhoa)
        {
            string query = "INSERT INTO LOP(MALOP, TENLOP, MAKH) VALUES (@maLop , @tenLop , @maKhoa)";
            int result = DataProvider.Instance.ExecuteNonQuery(query, new object[] { maLop, tenLop, maKhoa });
            return result > 0;
        }

        public bool UpdateLop(string maLop, string tenLop, string maKhoa)
        {
            string query = "UPDATE LOP SET TENLOP = @tenLop , MAKH = @maKhoa WHERE MALOP = @maLop";
            int result = DataProvider.Instance.ExecuteNonQuery(query, new object[] { tenLop, maKhoa, maLop });
            return result > 0;
        }

        public bool DeleteLop(string maLop)
        {
            string query = "DELETE FROM LOP WHERE MALOP = @maLop";
            int result = DataProvider.Instance.ExecuteNonQuery(query, new object[] { maLop });
            return result > 0;
        }
    }
}
