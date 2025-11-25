using System.Data;
using THITN.DAL;

namespace THITN.BLL
{
    public class MonHocBLL
    {
        private static MonHocBLL? instance;

        public static MonHocBLL Instance
        {
            get
            {
                if (instance == null)
                    instance = new MonHocBLL();
                return instance;
            }
        }

        private MonHocBLL() { }

        public DataTable GetAllMonHoc()
        {
            return MonHocDAL.Instance.GetAllMonHoc();
        }

        public bool InsertMonHoc(string maMH, string tenMH)
        {
            if (string.IsNullOrWhiteSpace(maMH) || string.IsNullOrWhiteSpace(tenMH))
                return false;

            return MonHocDAL.Instance.InsertMonHoc(maMH, tenMH);
        }

        public bool UpdateMonHoc(string maMH, string tenMH)
        {
            if (string.IsNullOrWhiteSpace(maMH) || string.IsNullOrWhiteSpace(tenMH))
                return false;

            return MonHocDAL.Instance.UpdateMonHoc(maMH, tenMH);
        }

        public bool DeleteMonHoc(string maMH)
        {
            if (string.IsNullOrWhiteSpace(maMH))
                return false;

            return MonHocDAL.Instance.DeleteMonHoc(maMH);
        }

        public bool IsMonHocUsedInBoDe(string maMH)
        {
            return MonHocDAL.Instance.IsMonHocUsedInBoDe(maMH);
        }
    }
}
