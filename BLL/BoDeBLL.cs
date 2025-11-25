using System.Data;
using THITN.DAL;

namespace THITN.BLL
{
    public class BoDeBLL
    {
        private static BoDeBLL? instance;

        public static BoDeBLL Instance
        {
            get
            {
                if (instance == null)
                    instance = new BoDeBLL();
                return instance;
            }
        }

        private BoDeBLL() { }

        public DataTable GetAllBoDe()
        {
            return BoDeDAL.Instance.GetAllBoDe();
        }

        public DataTable GetBoDeByGiangVien(string maGV)
        {
            return BoDeDAL.Instance.GetBoDeByGiangVien(maGV);
        }

        public DataTable GetBoDeByMonHoc(string maMH)
        {
            return BoDeDAL.Instance.GetBoDeByMonHoc(maMH);
        }

        public bool InsertBoDe(string maMH, string maGV, string trinhDo, string noiDung, string a, string b, string c, string d, string dapAn)
        {
            if (string.IsNullOrWhiteSpace(noiDung) || string.IsNullOrWhiteSpace(dapAn))
                return false;

            return BoDeDAL.Instance.InsertBoDe(maMH, maGV, trinhDo, noiDung, a, b, c, d, dapAn);
        }

        public bool UpdateBoDe(int caTH, string maMH, string maGV, string trinhDo, string noiDung, string a, string b, string c, string d, string dapAn)
        {
            if (string.IsNullOrWhiteSpace(noiDung) || string.IsNullOrWhiteSpace(dapAn))
                return false;

            return BoDeDAL.Instance.UpdateBoDe(caTH, maMH, maGV, trinhDo, noiDung, a, b, c, d, dapAn);
        }

        public bool DeleteBoDe(int caTH)
        {
            return BoDeDAL.Instance.DeleteBoDe(caTH);
        }

        public DataTable GetRandomQuestions(string maMH, string trinhDo, int soCau, string coSo)
        {
            return BoDeDAL.Instance.GetRandomQuestions(maMH, trinhDo, soCau, coSo);
        }
    }
}
