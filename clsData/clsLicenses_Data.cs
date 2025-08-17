using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading;
using System.Data.SqlClient;
using System.Diagnostics;
using static System.Net.Mime.MediaTypeNames;
using System.ComponentModel;
using System.Data;

namespace clsData
{
    public class clsLicenses_Data
    {
        static public int AddNewLicense(int ApplicationID, int DriverID, int LicenseClassID,
            DateTime issueDate, DateTime expirationDate, string notes, decimal paidFee, bool Isactive
            , byte IssueReason, int CreatedByUserID)
        {
            SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString);
            string query = @"insert into Licenses (ApplicationID,DriverID,LicenseClass,IssueDate,ExpirationDate,Notes,PaidFees,IsActive,IssueReason,CreatedByUserID)
            values (@application_id,@driver_id,@LicenseClass_id,@issue_Date,@expiration_Date,@notes,@paid_Fees,@is_Active,@issue_Reason,@C_B_UserID);select SCOPE_IDENTITY();";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@application_id", ApplicationID);
            command.Parameters.AddWithValue("@driver_id", DriverID);
            command.Parameters.AddWithValue("@LicenseClass_id", LicenseClassID);
            command.Parameters.AddWithValue("@issue_Date", issueDate);
            command.Parameters.AddWithValue("@expiration_Date", expirationDate);
            if (notes == "")
                command.Parameters.AddWithValue("@notes", DBNull.Value);
            else
                command.Parameters.AddWithValue("@notes", notes);
            command.Parameters.AddWithValue("@paid_Fees", paidFee);
            command.Parameters.AddWithValue("@is_Active", Isactive);
            command.Parameters.AddWithValue("@issue_Reason", IssueReason);
            command.Parameters.AddWithValue("@C_B_UserID", CreatedByUserID);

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

        

        //static public bool UpdateLicense(int ApplicationID, int DriverID, int LicenseClassID,
        //    DateTime issueDate, DateTime expirationDate, string notes, decimal paidFee, bool Isactive
        //    , int IssueReason, int CreatedByUserID)
        //{
        //    SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString);
        //    string query = @"";
        //    SqlCommand command = new SqlCommand(query, connection);
        //    command.Parameters.AddWithValue("@application_id", ApplicationID);
        //    command.Parameters.AddWithValue("@driver_id", DriverID);
        //    command.Parameters.AddWithValue("@LicenseClass_id", LicenseClassID);
        //    command.Parameters.AddWithValue("@issue_Date", issueDate);
        //    command.Parameters.AddWithValue("@expiration_Date", expirationDate);
        //    command.Parameters.AddWithValue("@notes", notes);
        //    command.Parameters.AddWithValue("@paid_Fees", paidFee);
        //    command.Parameters.AddWithValue("@is_Active", Isactive);
        //    command.Parameters.AddWithValue("@issue_Reason", IssueReason);
        //    command.Parameters.AddWithValue("@C_B_UserID", CreatedByUserID);


        //    return false;
        //}
        static public bool GetLicenseInfo(int LicenseID,ref Dictionary<string, string> DriverLicenseInfo)
        {
            bool result = false;
            SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString);
            string query = @"select * from LicenseInfo_View Where LicenseID = @License_id";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@License_id", LicenseID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    DriverLicenseInfo.Add("ClassName", (string)reader["ClassName"]);
                    DriverLicenseInfo.Add("FullName", (string)reader["FullName"]);
                    DriverLicenseInfo.Add("LicenseID", ((int)reader["LicenseID"]).ToString());
                    DriverLicenseInfo.Add("NationalNo", (string)reader["NationalNo"]);
                    DriverLicenseInfo.Add("Gendor", ((bool)reader["Gendor"]) ?"Female":"Male");
                    DriverLicenseInfo.Add("IssueDate", ((DateTime)reader["IssueDate"]).ToString());
                    switch ((byte)reader["IssueReason"])
                    {
                        case 1:
                            DriverLicenseInfo.Add("IssueReason", "First Time");
                            break;
                        case 2:
                            DriverLicenseInfo.Add("IssueReason", "Renew");
                            break;
                        case 3:
                            DriverLicenseInfo.Add("IssueReason", "Replacement For Damaged");
                            break;
                        case 4:
                            DriverLicenseInfo.Add("IssueReason", "Replacement For Lost");
                            break;
                    }
                    DriverLicenseInfo.Add("Notes",(reader["Notes"]==DBNull.Value)?"":(string)reader["Notes"]);
                    DriverLicenseInfo.Add("IsActive", ((bool)reader["IsActive"])?"Yes":"No");
                    DriverLicenseInfo.Add("DateOfBirth", ((DateTime)reader["DateOfBirth"]).ToString());
                    DriverLicenseInfo.Add("DriverID", ((int)reader["DriverID"]).ToString());
                    DriverLicenseInfo.Add("ExpirationDate", ((DateTime)reader["ExpirationDate"]).ToString());
                    if(Convert.ToBoolean(reader["IsDetained"]))
                        DriverLicenseInfo.Add("IsDetained","Yes");
                    else
                        DriverLicenseInfo.Add("IsDetained", "No");
                    DriverLicenseInfo.Add("ImagePath",(reader["ImagePath"] == DBNull.Value) ? "" : (string)reader["ImagePath"]);
                    
                    result = true;
                }
                reader.Close();
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Error in FindData = " + ex.Message);
            }
            finally { connection.Close(); }
            return result;
        }
        static public int GetLicenseID_ByAppID(int AppID)
        {
            SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString);
            string query = @"select LicenseID from Licenses Where ApplicationID = @App_id";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@App_id", AppID);

            try
            {
                connection.Open();
                object result = command.ExecuteScalar();
                if (result != null && int.TryParse(result.ToString(),out int LicenseID))
                    return LicenseID;
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Error in FindData = " + ex.Message);
            }
            finally { connection.Close(); }
            return -1;
        }
        static public bool Find(int LicenseID,ref int ApplicationID,ref int DriverID,ref int LicenseClassID,
           ref DateTime issueDate,ref DateTime expirationDate,ref string notes,ref decimal paidFee,ref bool Isactive
            ,ref byte IssueReason,ref int CreatedByUserID)
        {
            SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString);
            string query = @"select * from Licenses Where LicenseID = @License_id";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@License_id", LicenseID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if(reader.Read())
                {
                    ApplicationID = (int)reader["ApplicationID"];
                    DriverID = (int)reader["DriverID"];
                    LicenseClassID = (int)reader["LicenseClass"];
                    issueDate = (DateTime)reader["IssueDate"];
                    expirationDate = (DateTime)reader["ExpirationDate"];
                    if (reader["Notes"] == DBNull.Value)
                        notes = "";
                    else
                        notes = (string)reader["Notes"];
                    paidFee = Convert.ToDecimal(reader["PaidFees"]);
                    Isactive = (bool)reader["IsActive"];
                    IssueReason = (byte)reader["IssueReason"];
                    CreatedByUserID = (int)reader["CreatedByUserID"];
                }
                reader.Close();
                return true;
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Error in FindData = " + ex.Message);
            }
            finally { connection.Close(); }

            return false;
        }
        
        static public DataTable GetAllLicenses(int Person_ID)
        {
            DataTable Result = new DataTable();
            SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString);
            string query = @"select LicenseID as 'Lic_ID',ApplicationID as 'App_ID',ClassName,IssueDate,ExpirationDate,IsActive from Licenses join LicenseClasses on Licenses.LicenseClass = LicenseClasses.LicenseClassID
            join Drivers on Licenses.DriverID = Drivers.DriverID where PersonID =  @PersonID";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@PersonID", Person_ID);
            try
            {
                connection.Open();
                SqlDataReader Reader = command.ExecuteReader();
                if(Reader.HasRows)
                {
                    Result.Load(Reader);
                }
                Reader.Close();
            }
            catch (Exception ex) { }
            finally { connection.Close(); }

            return Result;
        }

        static public DataTable GetAll_InternationalLicenses()
        {
            DataTable Result = new DataTable();
            SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString);
            string query = @"select InternationalLicenses.*,PersonID from InternationalLicenses join Drivers on InternationalLicenses.DriverID = Drivers.DriverID";
            SqlCommand command = new SqlCommand(query, connection);
            try
            {
                connection.Open();
                SqlDataReader Reader = command.ExecuteReader();
                if (Reader.HasRows)
                {
                    Result.Load(Reader);
                }
                Reader.Close();
            }
            catch (Exception ex) { }
            finally { connection.Close(); }

            return Result;
        }
        static public bool IsExists(int LicenseID)
        {
            SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString);
            string query = @"select LicenseID from Licenses Where LicenseID = @Lic_ID";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@Lic_ID", LicenseID);
            try
            {
                connection.Open();
                object result = command.ExecuteScalar();
                if (result != null)
                {
                    return true;
                }
            }
            catch (Exception ex) { }
            finally { connection.Close(); }

            return false;
        }
        static public bool IsActive(int LicenseID)
        {
            SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString);
            string query = @"select LicenseID from Licenses Where LicenseID = @Lic_ID And IsActive =1";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@Lic_ID", LicenseID);
            try
            {
                connection.Open();
                object result = command.ExecuteScalar();
                if (result != null)
                {
                    return true;
                }
            }
            catch (Exception ex) { }
            finally { connection.Close(); }

            return false;
        }
        static public bool Deactive(int LicenseID)
        {
            SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString);
            string query = @"Update Licenses set IsActive = 0 Where LicenseID = @Lic_ID";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@Lic_ID", LicenseID);
            try
            {
                connection.Open();
                int result = command.ExecuteNonQuery();
                if (result > 0)
                {
                    return true;
                }
            }
            catch (Exception ex) { }
            finally { connection.Close(); }
            return false;
        }
        static public bool Activate(int LicenseID)
        {
            SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString);
            string query = @"Update Licenses set IsActive = 1 Where LicenseID = @Lic_ID";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@Lic_ID", LicenseID);
            try
            {
                connection.Open();
                int result = command.ExecuteNonQuery();
                if (result > 0)
                {
                    return true;
                }
            }
            catch (Exception ex) { }
            finally { connection.Close(); }
            return false;
        }
        static public bool Is_Has_InternationalLicense_ByLocalLicense_ID(int LocalLicense_ID)
        {
            SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString);
            string query = @"select Found=1 from InternationalLicenses 
                            where IsActive = 1 And IssuedUsingLocalLicenseID = @LocalLicenseID";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@LocalLicenseID", LocalLicense_ID);
            try
            {
                connection.Open();
                object result = command.ExecuteScalar();
                if (result != null)
                {
                    return true;
                }
            }
            catch (Exception ex) { }
            finally { connection.Close(); }
            return false;
        }
        //static public bool Is_Has_InternationalLicense_ByDriverID(int Driver_ID)
        //{
        //    SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString);
        //    string query = @"select RequistID from 
        //                    Requists join Drivers on Drivers.PersonID = Requists.ApplicantPersonID
        //                    where Servis_ID = 6 And Drivers.DriverID = @DriverID";
        //    SqlCommand command = new SqlCommand(query, connection);
        //    command.Parameters.AddWithValue("@DriverID", Driver_ID);
        //    try
        //    {
        //        connection.Open();
        //        object result = command.ExecuteScalar();
        //        if (result != null)
        //        {
        //            return true;
        //        }
        //    }
        //    catch (Exception ex) { }
        //    finally { connection.Close(); }
        //    return false;
        //}
        static public int Get_InterLicenseID_ByDriverID(int Driver_ID)
        {
            SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString);
            string query = @"select InternationalLicenses.InternationalLicenseID 
            from InternationalLicenses Where IsActive = 1 and DriverID = @DriverID";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@DriverID", Driver_ID);
            try
            {
                connection.Open();
                object result = command.ExecuteScalar();
                if (result != null && int.TryParse(result.ToString(),out int ID))
                {
                    return ID;
                }
            }
            catch (Exception ex) { }
            finally { connection.Close(); }
            return -1;
        }
    }
}
