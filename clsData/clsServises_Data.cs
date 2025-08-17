using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace clsData
{
    static public class clsServises_Data
    {

        static public DataTable GetAll_Servises()
        {
            DataTable result = new DataTable();
            SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString);
            string query = @"select * from Servises";
            SqlCommand command = new SqlCommand(query, connection);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.HasRows)
                {
                    result.Load(reader);
                }
                reader.Close();
            }
            catch (Exception ex) { }
            finally { connection.Close(); }

            return result;
        }
        static public bool Find(int ID, ref string ServisTitle, ref int ServisFee)
        {
            SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString);
            string query = "select * from Servises where Servis_ID = @nNo";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@nNo", ID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    ServisTitle = (string)reader["Servis_Title"];
                    ServisFee = Convert.ToInt32(reader["Servis_Fees"]);
                    reader.Close();
                    return true;
                }

            }
            catch (Exception ex) { }
            finally { connection.Close(); }


            return false;
        }
        static public bool Find(ref int ID, string ServisTitle, ref int ServisFee)
        {
            SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString);
            string query = "select * from Servises where Servis_Title = @nNo";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@nNo", ServisTitle);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    ID = (int)reader["Servis_ID"];
                    ServisFee = Convert.ToInt32(reader["Servis_Fees"]);
                    reader.Close();
                    return true;
                }

            }
            catch (Exception ex) { }
            finally { connection.Close(); }


            return false;
        }


    }
}
