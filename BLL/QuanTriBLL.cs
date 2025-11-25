using System.Data;
using THITN.DAL;

namespace THITN.BLL
{
    public class QuanTriBLL
    {
        private static QuanTriBLL? instance;

        public static QuanTriBLL Instance
        {
            get
            {
                if (instance == null)
                    instance = new QuanTriBLL();
                return instance;
            }
        }

        private QuanTriBLL() { }

        public bool Login(string username, string password)
        {
            return QuanTriDAL.Instance.CheckLogin(username, password);
        }

        public DataTable GetQuanTriInfo(string username)
        {
            return QuanTriDAL.Instance.GetQuanTriByUsername(username);
        }
    }
}
