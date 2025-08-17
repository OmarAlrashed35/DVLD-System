using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace clsData
{
    public class clsInternationalLicense_Data
    {
        static public int AddNew_InternationalLicense(int ApplicationID, int Driver_ID,
            int IssuedUsingLocalLicenseID, DateTime Issue_Date, DateTime Expiration_Date, bool Is_Active, int CreatedBy_UserID)
        {
            SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString);
            string query = @"insert into InternationalLicenses 
            (ApplicationID,DriverID,IssuedUsingLocalLicenseID,IssueDate,ExpirationDate,IsActive,CreatedByUserID) Values 
            (@AppID,@DriverID,@LocalLicenseID,@IssueDate,@ExpirationDate,@IsActive,@CreatedByUserID);select SCOPE_IDENTITY();";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@AppID", ApplicationID);
            command.Parameters.AddWithValue("@DriverID", Driver_ID);
            command.Parameters.AddWithValue("@LocalLicenseID", IssuedUsingLocalLicenseID);
            command.Parameters.AddWithValue("@IssueDate", Issue_Date);
            command.Parameters.AddWithValue("@ExpirationDate", Expiration_Date);
            command.Parameters.AddWithValue("@IsActive", Is_Active);
            command.Parameters.AddWithValue("@CreatedByUserID", CreatedBy_UserID);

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

        static public bool Find(int Inter_License_ID,ref int ApplicationID,ref int Driver_ID,
           ref int IssuedUsingLocalLicenseID,ref DateTime Issue_Date,ref DateTime Expiration_Date,ref bool Is_Active,ref int CreatedBy_UserID)
        {
            bool result = false;
            SqlConnection Connection = new SqlConnection(clsDataSettings.ConnectionString);
            string Query = @"select * from InternationalLicenses Where InternationalLicenseID = @InterLicenseID";
            SqlCommand Command = new SqlCommand(Query, Connection);
            Command.Parameters.AddWithValue("@InterLicenseID", Inter_License_ID);
            try
            {
                Connection.Open();
                SqlDataReader reader = Command.ExecuteReader();
                if(reader.Read())
                {
                    ApplicationID = (int)reader["ApplicationID"];
                    Driver_ID = (int)reader["DriverID"];
                    IssuedUsingLocalLicenseID = (int)reader["IssuedUsingLocalLicenseID"];
                    Issue_Date = (DateTime)reader["IssueDate"];
                    Expiration_Date = (DateTime)reader["ExpirationDate"];
                    Is_Active = (bool)reader["IsActive"];
                    CreatedBy_UserID = (int)reader["CreatedByUserID"];
                    result = true;
                }
                reader.Close();
            }catch (Exception ex) { }
            finally { Connection.Close(); }
            return result;
        }
    }
}
