using System.Data;
using System.Data.SqlClient;

namespace THITN.DAL
{
    public class GiaoVien_DangKyDAL
    {
        private static GiaoVien_DangKyDAL? instance;

        public static GiaoVien_DangKyDAL Instance
        {
            get
            {
                if (instance == null)
                    instance = new GiaoVien_DangKyDAL();
                return instance;
            }
        }

        private GiaoVien_DangKyDAL() { }

        public DataTable GetAllDangKy()
        {
            string query = "SELECT * FROM GIAOVIEN_DANGKY";
            return DataProvider.Instance.ExecuteQuery(query);
        }

        public DataTable GetDangKyByLop(string maLop)
        {
            string query = "SELECT * FROM GIAOVIEN_DANGKY WHERE MALOP = @maLop";
            return DataProvider.Instance.ExecuteQuery(query, new object[] { maLop });
        }

        public DataTable GetDangKyByGiangVien(string maGV)
        {
            string query = "SELECT * FROM GIAOVIEN_DANGKY WHERE MAGV = @maGV";
            return DataProvider.Instance.ExecuteQuery(query, new object[] { maGV });
        }

        public DataTable GetDangKyByMonHocLop(string maMH, string maLop)
        {
            string query = "SELECT * FROM GIAOVIEN_DANGKY WHERE MAMH = @maMH AND MALOP = @maLop";
            return DataProvider.Instance.ExecuteQuery(query, new object[] { maMH, maLop });
        }

        public bool InsertDangKy(string maGV, string maLop, string maMH, string trinhDo, DateTime ngayThi, int lanThi, int soCau, int thoiGian)
        {
            string query = "INSERT INTO GIAOVIEN_DANGKY(MAGV, MALOP, MAMH, TRINHDO, NGAYTHI, LAN, SOCAUTHI, THOIGIAN) VALUES (@maGV , @maLop , @maMH , @trinhDo , @ngayThi , @lanThi , @soCau , @thoiGian)";
            int result = DataProvider.Instance.ExecuteNonQuery(query, new object[] { maGV, maLop, maMH, trinhDo, ngayThi, lanThi, soCau, thoiGian });
            return result > 0;
        }

        public bool UpdateDangKy(string maGV, string maLop, string maMH, string trinhDo, DateTime ngayThi, int lanThi, int soCau, int thoiGian)
        {
            string query = "UPDATE GIAOVIEN_DANGKY SET TRINHDO = @trinhDo , NGAYTHI = @ngayThi , SOCAUTHI = @soCau , THOIGIAN = @thoiGian WHERE MAGV = @maGV AND MALOP = @maLop AND MAMH = @maMH AND LAN = @lanThi";
            int result = DataProvider.Instance.ExecuteNonQuery(query, new object[] { trinhDo, ngayThi, soCau, thoiGian, maGV, maLop, maMH, lanThi });
            return result > 0;
        }

        public bool DeleteDangKy(string maGV, string maLop, string maMH, int lanThi)
        {
            string query = "DELETE FROM GIAOVIEN_DANGKY WHERE MAGV = @maGV AND MALOP = @maLop AND MAMH = @maMH AND LAN = @lanThi";
            int result = DataProvider.Instance.ExecuteNonQuery(query, new object[] { maGV, maLop, maMH, lanThi });
            return result > 0;
        }

        public DataTable GetBaoCaoDangKy(DateTime tuNgay, DateTime denNgay, string coSo)
        {
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@TUNGAY", tuNgay),
                new SqlParameter("@DENNGAY", denNgay),
                new SqlParameter("@COSO", coSo)
            };
            return DataProvider.Instance.ExecuteStoredProcedure("SP_BAO_CAO_DANG_KY_THI", parameters);
        }
    }
}
