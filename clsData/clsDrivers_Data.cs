using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace clsData
{
    public class clsDrivers_Data
    {
        static public DataTable GetAllDrivers()
        {
            DataTable result = new DataTable();
            SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString);
            string query = @"select * from DriversInfo_View";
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
            catch (Exception ex)
            {
                Debug.WriteLine("Error in existsData = " + ex.Message);
            }
            finally { connection.Close(); }

            return result;
        }
        static public int AddNewDriver(int person_ID, int C_B_U_id, DateTime Created_Date)
        {
            SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString);
            string query = @"insert into Drivers (PersonID,CreatedByUserID,CreatedDate)
            values(@personID,@createdByUserID,@createdDate);select SCOPE_IDENTITY();";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@personID", person_ID);
            command.Parameters.AddWithValue("@createdByUserID", C_B_U_id);
            command.Parameters.AddWithValue("@createdDate", Created_Date);

            try
            {
                connection.Open();
                object newID = command.ExecuteScalar();
                if (newID != null && int.TryParse(newID.ToString(), out int insertedID))
                    return insertedID;
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Error in AddNewData = " + ex.Message);
            }
            finally { connection.Close(); }

            return -1;
        }
        static public int GetDriverID(int PersonID)
        {
            SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString);
            string query = @"select DriverID from Drivers Where PersonID = @perID";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@perID", PersonID);
            try
            {
                connection.Open();
                object Result = command.ExecuteScalar();
                if (Result != null && int.TryParse(Result.ToString(),out int DriverID))
                {
                    return DriverID;
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Error in existsData = " + ex.Message);
            }
            finally { connection.Close(); }

            return -1;
        }

    }
}
