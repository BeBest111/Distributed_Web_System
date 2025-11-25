using System.Data;
using System.Data.SqlClient;

namespace THITN.DAL
{
    public class BoDeDAL
    {
        private static BoDeDAL? instance;

        public static BoDeDAL Instance
        {
            get
            {
                if (instance == null)
                    instance = new BoDeDAL();
                return instance;
            }
        }

        private BoDeDAL() { }

        public DataTable GetAllBoDe()
        {
            string query = "SELECT * FROM BODE";
            return DataProvider.Instance.ExecuteQuery(query);
        }

        public DataTable GetBoDeByGiangVien(string maGV)
        {
            string query = "SELECT * FROM BODE WHERE MAGV = @maGV";
            return DataProvider.Instance.ExecuteQuery(query, new object[] { maGV });
        }

        public DataTable GetBoDeByMonHoc(string maMH)
        {
            string query = "SELECT * FROM BODE WHERE MAMH = @maMH";
            return DataProvider.Instance.ExecuteQuery(query, new object[] { maMH });
        }

        public DataTable GetBoDeByTrinhDo(string trinhDo)
        {
            string query = "SELECT * FROM BODE WHERE TRINHDO = @trinhDo";
            return DataProvider.Instance.ExecuteQuery(query, new object[] { trinhDo });
        }

        public bool InsertBoDe(string maMH, string maGV, string trinhDo, string noiDung, string a, string b, string c, string d, string dapAn)
        {
            string query = "INSERT INTO BODE(MAMH, MAGV, TRINHDO, NOIDUNG, A, B, C, D, DAP_AN) VALUES (@maMH , @maGV , @trinhDo , @noiDung , @a , @b , @c , @d , @dapAn)";
            int result = DataProvider.Instance.ExecuteNonQuery(query, new object[] { maMH, maGV, trinhDo, noiDung, a, b, c, d, dapAn });
            return result > 0;
        }

        public bool UpdateBoDe(int caTH, string maMH, string maGV, string trinhDo, string noiDung, string a, string b, string c, string d, string dapAn)
        {
            string query = "UPDATE BODE SET MAMH = @maMH , MAGV = @maGV , TRINHDO = @trinhDo , NOIDUNG = @noiDung , A = @a , B = @b , C = @c , D = @d , DAP_AN = @dapAn WHERE CAUHOI = @caTH";
            int result = DataProvider.Instance.ExecuteNonQuery(query, new object[] { maMH, maGV, trinhDo, noiDung, a, b, c, d, dapAn, caTH });
            return result > 0;
        }

        public bool DeleteBoDe(int caTH)
        {
            string query = "DELETE FROM BODE WHERE CAUHOI = @caTH";
            int result = DataProvider.Instance.ExecuteNonQuery(query, new object[] { caTH });
            return result > 0;
        }

        public DataTable GetRandomQuestions(string maMH, string trinhDo, int soCau, string coSo)
        {
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@MAMH", maMH),
                new SqlParameter("@TRINHDO", trinhDo),
                new SqlParameter("@SOCAU", soCau),
                new SqlParameter("@COSO", coSo)
            };
            return DataProvider.Instance.ExecuteStoredProcedure("SP_LAY_CAU_THI_NGAU_NHIEN", parameters);
        }
    }
}
