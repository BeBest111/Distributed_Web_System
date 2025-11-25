using System.Data;
using System.Data.SqlClient;
using System.Configuration;

namespace THITN.DAL
{
    public class DataProvider
    {
        private static DataProvider? instance;
        private string currentCoSo = "CS1";

        public static DataProvider Instance
        {
            get
            {
                if (instance == null)
                    instance = new DataProvider();
                return instance;
            }
        }

        private DataProvider() { }

        public string CurrentCoSo
        {
            get { return currentCoSo; }
            set { currentCoSo = value; }
        }

        private string GetConnectionString()
        {
            return currentCoSo switch
            {
                "CS1" => "Data Source=.\\CSDLPT_NHOM11;Initial Catalog=TN_CSDLPT;User ID=sa;Password=123456;TrustServerCertificate=True",
                "CS2" => "Data Source=.\\CSDLPT_NHOM11;Initial Catalog=TN_CSDLPT;User ID=sa;Password=123456;TrustServerCertificate=True",
                _ => "Data Source=.\\CSDLPT_NHOM11;Initial Catalog=TN_CSDLPT;User ID=sa;Password=123456;TrustServerCertificate=True"
            };
        }

        public DataTable ExecuteQuery(string query, object[]? parameters = null)
        {
            DataTable data = new DataTable();
            using (SqlConnection connection = new SqlConnection(GetConnectionString()))
            {
                connection.Open();
                SqlCommand command = new SqlCommand(query, connection);
                
                if (parameters != null)
                {
                    string[] listPara = query.Split(' ');
                    int i = 0;
                    foreach (string item in listPara)
                    {
                        if (item.Contains('@'))
                        {
                            string paramName = item.Trim();
                            // Extract only the parameter name, remove special characters
                            int startIndex = paramName.IndexOf('@');
                            string cleanParam = "@";
                            for (int j = startIndex + 1; j < paramName.Length; j++)
                            {
                                if (char.IsLetterOrDigit(paramName[j]) || paramName[j] == '_')
                                    cleanParam += paramName[j];
                                else
                                    break;
                            }
                            command.Parameters.AddWithValue(cleanParam, parameters[i]);
                            i++;
                        }
                    }
                }

                SqlDataAdapter adapter = new SqlDataAdapter(command);
                adapter.Fill(data);
                connection.Close();
            }
            return data;
        }

        public int ExecuteNonQuery(string query, object[]? parameters = null)
        {
            int data = 0;
            using (SqlConnection connection = new SqlConnection(GetConnectionString()))
            {
                connection.Open();
                SqlCommand command = new SqlCommand(query, connection);
                
                if (parameters != null)
                {
                    string[] listPara = query.Split(' ');
                    int i = 0;
                    foreach (string item in listPara)
                    {
                        if (item.Contains('@'))
                        {
                            string paramName = item.Trim();
                            // Extract only the parameter name, remove special characters
                            int startIndex = paramName.IndexOf('@');
                            string cleanParam = "@";
                            for (int j = startIndex + 1; j < paramName.Length; j++)
                            {
                                if (char.IsLetterOrDigit(paramName[j]) || paramName[j] == '_')
                                    cleanParam += paramName[j];
                                else
                                    break;
                            }
                            command.Parameters.AddWithValue(cleanParam, parameters[i]);
                            i++;
                        }
                    }
                }

                data = command.ExecuteNonQuery();
                connection.Close();
            }
            return data;
        }

        public object ExecuteScalar(string query, object[]? parameters = null)
        {
            object data = 0;
            using (SqlConnection connection = new SqlConnection(GetConnectionString()))
            {
                connection.Open();
                SqlCommand command = new SqlCommand(query, connection);
                
                if (parameters != null)
                {
                    string[] listPara = query.Split(' ');
                    int i = 0;
                    foreach (string item in listPara)
                    {
                        if (item.Contains('@'))
                        {
                            string paramName = item.Trim();
                            // Extract only the parameter name, remove special characters
                            int startIndex = paramName.IndexOf('@');
                            string cleanParam = "@";
                            for (int j = startIndex + 1; j < paramName.Length; j++)
                            {
                                if (char.IsLetterOrDigit(paramName[j]) || paramName[j] == '_')
                                    cleanParam += paramName[j];
                                else
                                    break;
                            }
                            command.Parameters.AddWithValue(cleanParam, parameters[i]);
                            i++;
                        }
                    }
                }

                data = command.ExecuteScalar();
                connection.Close();
            }
            return data;
        }

        public DataTable ExecuteStoredProcedure(string storedProcName, SqlParameter[]? parameters = null)
        {
            DataTable data = new DataTable();
            using (SqlConnection connection = new SqlConnection(GetConnectionString()))
            {
                connection.Open();
                SqlCommand command = new SqlCommand(storedProcName, connection);
                command.CommandType = CommandType.StoredProcedure;
                
                if (parameters != null)
                {
                    command.Parameters.AddRange(parameters);
                }

                SqlDataAdapter adapter = new SqlDataAdapter(command);
                adapter.Fill(data);
                connection.Close();
            }
            return data;
        }

        public int ExecuteStoredProcedureNonQuery(string storedProcName, SqlParameter[]? parameters = null)
        {
            int result = 0;
            using (SqlConnection connection = new SqlConnection(GetConnectionString()))
            {
                connection.Open();
                SqlCommand command = new SqlCommand(storedProcName, connection);
                command.CommandType = CommandType.StoredProcedure;
                
                if (parameters != null)
                {
                    command.Parameters.AddRange(parameters);
                }

                result = command.ExecuteNonQuery();
                connection.Close();
            }
            return result;
        }
    }
}
