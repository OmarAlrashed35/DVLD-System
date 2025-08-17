using System;
using System.Data.SqlClient;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Diagnostics;

namespace clsData
{
    static public class clsManageApplicationTypes_Data
    {
        static public DataTable GetAllServises()
        {
            DataTable result = new DataTable();
            SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString);
            string query = @"SELECT Servis_ID as ID, Servis_Title as Title, Servis_Fees as Fee
                                FROM Servises";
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

        static public bool Update(int ID,string Title,decimal Fee)
        {
            SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString);
            string query = @"Update Servises set Servis_Title=@title,Servis_Fees=@fee Where Servis_ID = @id";
            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@id", ID);
            command.Parameters.AddWithValue("@title", Title);
            command.Parameters.AddWithValue("@fee", Fee);

            try
            {
                connection.Open();
                int EffectedRows = command.ExecuteNonQuery();
                if (EffectedRows > 0)
                    return true;
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Error in UpdateUserData = " + ex.Message);
            }
            finally { connection.Close(); }


            return false;
        }


    }
}
