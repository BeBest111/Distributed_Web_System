using System.Data;

namespace THITN.DAL
{
    public class QuanTriDAL
    {
        private static QuanTriDAL? instance;

        public static QuanTriDAL Instance
        {
            get
            {
                if (instance == null)
                    instance = new QuanTriDAL();
                return instance;
            }
        }

        private QuanTriDAL() { }

        public DataTable GetQuanTriByUsername(string username)
        {
            string query = "SELECT * FROM QUANTRI WHERE TENDN = @username";
            return DataProvider.Instance.ExecuteQuery(query, new object[] { username });
        }

        public bool CheckLogin(string username, string password)
        {
            string query = "SELECT COUNT(*) FROM QUANTRI WHERE TENDN = @username AND MATKHAU = @password";
            DataTable result = DataProvider.Instance.ExecuteQuery(query, new object[] { username, password });
            
            if (result.Rows.Count > 0)
            {
                return Convert.ToInt32(result.Rows[0][0]) > 0;
            }
            return false;
        }
    }
}
