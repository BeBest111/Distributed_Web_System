using System.Data;
using System.Data.SqlClient;

namespace THITN.DAL
{
    public class MonHocDAL
    {
        private static MonHocDAL? instance;

        public static MonHocDAL Instance
        {
            get
            {
                if (instance == null)
                    instance = new MonHocDAL();
                return instance;
            }
        }

        private MonHocDAL() { }

        public DataTable GetAllMonHoc()
        {
            string query = "SELECT * FROM MONHOC";
            return DataProvider.Instance.ExecuteQuery(query);
        }

        public bool InsertMonHoc(string maMH, string tenMH)
        {
            string query = "INSERT INTO MONHOC(MAMH, TENMH) VALUES (@maMH , @tenMH)";
            int result = DataProvider.Instance.ExecuteNonQuery(query, new object[] { maMH, tenMH });
            return result > 0;
        }

        public bool UpdateMonHoc(string maMH, string tenMH)
        {
            string query = "UPDATE MONHOC SET TENMH = @tenMH WHERE MAMH = @maMH";
            int result = DataProvider.Instance.ExecuteNonQuery(query, new object[] { tenMH, maMH });
            return result > 0;
        }

        public bool DeleteMonHoc(string maMH)
        {
            string query = "DELETE FROM MONHOC WHERE MAMH = @maMH";
            int result = DataProvider.Instance.ExecuteNonQuery(query, new object[] { maMH });
            return result > 0;
        }

        public bool IsMonHocUsedInBoDe(string maMH)
        {
            string query = "SELECT COUNT(*) FROM BODE WHERE MAMH = @maMH";
            object result = DataProvider.Instance.ExecuteScalar(query, new object[] { maMH });
            return Convert.ToInt32(result) > 0;
        }
    }
}
