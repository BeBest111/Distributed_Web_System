using System.Data;
using THITN.DAL;

namespace THITN.BLL
{
    public class ThiBLL
    {
        private static ThiBLL? instance;

        public static ThiBLL Instance
        {
            get
            {
                if (instance == null)
                    instance = new ThiBLL();
                return instance;
            }
        }

        private ThiBLL() { }

        // GiaoVien_DangKy methods
        public DataTable GetAllDangKy()
        {
            return GiaoVien_DangKyDAL.Instance.GetAllDangKy();
        }

        public DataTable GetDangKyByLop(string maLop)
        {
            return GiaoVien_DangKyDAL.Instance.GetDangKyByLop(maLop);
        }

        public DataTable GetDangKyByMonHocLop(string maMH, string maLop)
        {
            return GiaoVien_DangKyDAL.Instance.GetDangKyByMonHocLop(maMH, maLop);
        }

        public bool DangKyThi(string maGV, string maLop, string maMH, string trinhDo, DateTime ngayThi, int lanThi, int soCau, int thoiGian)
        {
            if (string.IsNullOrWhiteSpace(maGV) || string.IsNullOrWhiteSpace(maLop) || string.IsNullOrWhiteSpace(maMH))
                return false;

            if (soCau <= 0 || thoiGian <= 0)
                return false;

            return GiaoVien_DangKyDAL.Instance.InsertDangKy(maGV, maLop, maMH, trinhDo, ngayThi, lanThi, soCau, thoiGian);
        }

        public bool DeleteDangKy(string maGV, string maLop, string maMH, int lanThi)
        {
            if (string.IsNullOrWhiteSpace(maGV) || string.IsNullOrWhiteSpace(maLop) || string.IsNullOrWhiteSpace(maMH))
                return false;

            return GiaoVien_DangKyDAL.Instance.DeleteDangKy(maGV, maLop, maMH, lanThi);
        }

        public DataTable GetBaoCaoDangKy(DateTime tuNgay, DateTime denNgay, string coSo)
        {
            return GiaoVien_DangKyDAL.Instance.GetBaoCaoDangKy(tuNgay, denNgay, coSo);
        }

        // BangDiem methods
        public DataTable GetBangDiemBySinhVien(string maSV)
        {
            return BangDiemDAL.Instance.GetBangDiemBySinhVien(maSV);
        }

        public DataTable GetBangDiemByLopMonHoc(string maLop, string maMH, int lanThi)
        {
            return BangDiemDAL.Instance.GetBangDiemByLopMonHoc(maLop, maMH, lanThi);
        }

        public bool LuuKetQuaThi(string maSV, string maMH, int lanThi, DateTime ngayThi, float diem)
        {
            return BangDiemDAL.Instance.InsertBangDiem(maSV, maMH, lanThi, ngayThi, diem);
        }

        // CT_BaiThi methods
        public DataTable GetChiTietBaiThi(string maSV, string maMH, int lanThi)
        {
            return CT_BaiThiDAL.Instance.GetChiTietBaiThi(maSV, maMH, lanThi);
        }

        public bool LuuChiTietBaiThi(string maSV, string maMH, int lanThi, int caTH, string daDung)
        {
            return CT_BaiThiDAL.Instance.InsertChiTietBaiThi(maSV, maMH, lanThi, caTH, daDung);
        }

        public bool DeleteChiTietBaiThi(string maSV, string maMH, int lanThi)
        {
            return CT_BaiThiDAL.Instance.DeleteChiTietBaiThi(maSV, maMH, lanThi);
        }
    }
}
