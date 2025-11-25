using System.Data;
using System.Data.SqlClient;

namespace THITN.DAL
{
    public class BangDiemDAL
    {
        private static BangDiemDAL? instance;

        public static BangDiemDAL Instance
        {
            get
            {
                if (instance == null)
                    instance = new BangDiemDAL();
                return instance;
            }
        }

        private BangDiemDAL() { }

        public DataTable GetAllBangDiem()
        {
            string query = "SELECT * FROM BANGDIEM";
            return DataProvider.Instance.ExecuteQuery(query);
        }

        public DataTable GetBangDiemBySinhVien(string maSV)
        {
            string query = "SELECT * FROM BANGDIEM WHERE MASV = @maSV";
            return DataProvider.Instance.ExecuteQuery(query, new object[] { maSV });
        }

        public DataTable GetBangDiemByLopMonHoc(string maLop, string maMH, int lanThi)
        {
            string query = @"SELECT BD.MASV, SV.HO, SV.TEN, BD.DIEM, 
                            CASE 
                                WHEN BD.DIEM >= 9 THEN 'A+'
                                WHEN BD.DIEM >= 8.5 THEN 'A'
                                WHEN BD.DIEM >= 8 THEN 'B+'
                                WHEN BD.DIEM >= 7 THEN 'B'
                                WHEN BD.DIEM >= 6.5 THEN 'C+'
                                WHEN BD.DIEM >= 5.5 THEN 'C'
                                WHEN BD.DIEM >= 5 THEN 'D+'
                                WHEN BD.DIEM >= 4 THEN 'D'
                                ELSE 'F'
                            END AS DIEMCHU
                            FROM BANGDIEM BD
                            INNER JOIN SINHVIEN SV ON BD.MASV = SV.MASV
                            WHERE SV.MALOP = @maLop AND BD.MAMH = @maMH AND BD.LAN = @lanThi
                            ORDER BY BD.DIEM DESC";
            return DataProvider.Instance.ExecuteQuery(query, new object[] { maLop, maMH, lanThi });
        }

        public bool InsertBangDiem(string maSV, string maMH, int lanThi, DateTime ngayThi, float diem)
        {
            string query = "INSERT INTO BANGDIEM(MASV, MAMH, LAN, NGAYTHI, DIEM) VALUES (@maSV , @maMH , @lanThi , @ngayThi , @diem)";
            int result = DataProvider.Instance.ExecuteNonQuery(query, new object[] { maSV, maMH, lanThi, ngayThi, diem });
            return result > 0;
        }

        public bool UpdateBangDiem(string maSV, string maMH, int lanThi, float diem)
        {
            string query = "UPDATE BANGDIEM SET DIEM = @diem WHERE MASV = @maSV AND MAMH = @maMH AND LAN = @lanThi";
            int result = DataProvider.Instance.ExecuteNonQuery(query, new object[] { diem, maSV, maMH, lanThi });
            return result > 0;
        }
    }
}
