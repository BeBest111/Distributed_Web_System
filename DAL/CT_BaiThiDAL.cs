using System.Data;
using System.Data.SqlClient;

namespace THITN.DAL
{
    public class CT_BaiThiDAL
    {
        private static CT_BaiThiDAL? instance;

        public static CT_BaiThiDAL Instance
        {
            get
            {
                if (instance == null)
                    instance = new CT_BaiThiDAL();
                return instance;
            }
        }

        private CT_BaiThiDAL() { }

        public DataTable GetChiTietBaiThi(string maSV, string maMH, int lanThi)
        {
            string query = @"SELECT CT.*, BD.NOIDUNG, BD.A, BD.B, BD.C, BD.D, BD.DAP_AN
                            FROM CT_BAITHI CT
                            INNER JOIN BODE BD ON CT.CATH = BD.CATH
                            WHERE CT.MASV = @maSV AND CT.MAMH = @maMH AND CT.LANTHI = @lanThi
                            ORDER BY CT.CATH";
            return DataProvider.Instance.ExecuteQuery(query, new object[] { maSV, maMH, lanThi });
        }

        public bool InsertChiTietBaiThi(string maSV, string maMH, int lanThi, int caTH, string daDung)
        {
            string query = "INSERT INTO CT_BAITHI(MASV, MAMH, LANTHI, CATH, DADUNG) VALUES (@maSV , @maMH , @lanThi , @caTH , @daDung)";
            int result = DataProvider.Instance.ExecuteNonQuery(query, new object[] { maSV, maMH, lanThi, caTH, daDung });
            return result > 0;
        }

        public bool UpdateChiTietBaiThi(string maSV, string maMH, int lanThi, int caTH, string daDung)
        {
            string query = "UPDATE CT_BAITHI SET DADUNG = @daDung WHERE MASV = @maSV AND MAMH = @maMH AND LANTHI = @lanThi AND CATH = @caTH";
            int result = DataProvider.Instance.ExecuteNonQuery(query, new object[] { daDung, maSV, maMH, lanThi, caTH });
            return result > 0;
        }

        public bool DeleteChiTietBaiThi(string maSV, string maMH, int lanThi)
        {
            string query = "DELETE FROM CT_BAITHI WHERE MASV = @maSV AND MAMH = @maMH AND LANTHI = @lanThi";
            int result = DataProvider.Instance.ExecuteNonQuery(query, new object[] { maSV, maMH, lanThi });
            return result > 0;
        }
    }
}
