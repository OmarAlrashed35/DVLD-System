using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace clsData
{
    static public class clsLocalApplications_Data
    {

        static public DataTable GetAll_LocalApplications()
        {
            DataTable result = new DataTable();
            SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString);
            string query = @"select * From LocalDrivingLicenseApplications_View Order By ApplicationDate desc";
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
        static public bool Find_ByLocalID(int ID,ref int appID,ref int licenseClassID)
        {
            SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString);
            string query = "select * from LocalDrivingLicenseApplications where LocalDrivingLicenseApplicationID = @nNo";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@nNo", ID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    appID = (int)reader["ApplicationID"];
                    licenseClassID = (int)reader["LicenseClassID"];
                    reader.Close();
                    return true;
                }

            }
            catch (Exception ex) { }
            finally { connection.Close(); }


            return false;
        }
        static public int Get_PassedTests(int LocalApp_ID)
        {
            SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString);
            string query = "select PassedTests from LocalDrivingLicenseApplications_View where LDL_AppID = @localAppId";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@localAppId", LocalApp_ID);

            try
            {
                connection.Open();
                object result = command.ExecuteScalar();
                if (result != null && int.TryParse(result.ToString(),out int passTest))
                {
                    return passTest;
                }

            }
            catch (Exception ex) { Debug.WriteLine("Error Data = " + ex.Message); }
            finally { connection.Close(); }


            return 0;
        }
        static public int AddNew_LocalLicenseApp(int licenseClassesID, int applicationID)
        {
            SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString);
            string query = @"insert into LocalDrivingLicenseApplications (ApplicationID,LicenseClassID)
                                        values (@App_ID,@LicenseCLasses_ID);select SCOPE_IDENTITY();";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@App_ID", applicationID);
            command.Parameters.AddWithValue("@LicenseCLasses_ID", licenseClassesID);

            try
            {
                connection.Open();
                object newID = command.ExecuteScalar();
                if (newID != null && int.TryParse(newID.ToString(), out int insertedID))
                    return insertedID;
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Error Data = " + ex.Message);
            }
            finally { connection.Close(); }


            return -1;
        }
        static public bool Update_LocalLicenseApp(int LocalapplicationID, int NewLicenseClassID)
        {

            SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString);
            string query = @"Update LocalDrivingLicenseApplications set LicenseClassID = @NewLicenseID Where LocalDrivingLicenseApplicationID = @id";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@id", LocalapplicationID);
            command.Parameters.AddWithValue("@NewLicenseID", NewLicenseClassID);

            try
            {
                connection.Open();
                int EffectedRows = command.ExecuteNonQuery();
                if (EffectedRows > 0)
                    return true;
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Error in Update_LDL_Data = " + ex.Message);
            }
            finally { connection.Close(); }


            return false;
        }
        static public string IsHaveSameApplication(string NationalNo,string ClassName)
        {
            SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString);
            string query = @"select App_Status = Status from LocalDrivingLicenseApplications_View 
            Where NationalNo = @nationalNo
               And ClassName = @className 
               And Status in ('completed','new')";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@nationalNo", NationalNo);
            command.Parameters.AddWithValue("@className", ClassName);

            try
            {
                connection.Open();
                object reader = command.ExecuteScalar();
                if (reader != null)
                    return reader.ToString();

            }
            catch (Exception ex) { }
            finally { connection.Close(); }


            return "";
        }

    }
}
