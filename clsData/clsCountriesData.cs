using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace clsData
{
    static public class clsCountriesData
    {
        static public DataTable GetCountris()
        {
            DataTable result = new DataTable();
            SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString);
            string query = "select * from Countries";
            SqlCommand command = new SqlCommand(query, connection);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    result.Load(reader);
                }
                reader.Close();
            }
            catch (Exception ex) { }
            finally { connection.Close(); }

            return result;
        }

        static public string Find(int CountryId)
        {
            SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString);
            string query = "select CountryName from Countries where CountryID = @nNo";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@nNo", CountryId);

            try
            {
                connection.Open();
                object result = command.ExecuteScalar();
                if (result != null)
                {
                    return result.ToString();
                }

            }
            catch (Exception ex) { }
            finally { connection.Close(); }


            return string.Empty;
        }

    }
}
