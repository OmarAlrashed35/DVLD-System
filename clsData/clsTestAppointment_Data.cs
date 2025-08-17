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
    static public class clsTestAppointment_Data
    {
        static public DataTable GetAllAppointments(int LDL_AppID,int TestType_ID)
        {
            SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString);
            string query = @"select * From TestAppointments_View Where LocalDrivingLicenseApplicationID = @ldlID and TestTypeID = @ttID";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@ldlID", LDL_AppID);
            command.Parameters.AddWithValue("@ttID", TestType_ID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.HasRows)
                {
                    DataTable result = new DataTable();
                    result.Load(reader);
                    reader.Close();
                    return result;
                }
                
            }
            catch (Exception ex) { }
            finally { connection.Close(); }

            return null;
        }
        static public bool LastTestAppointmentIsPassed(int LDL_AppID, int TestType_ID)
        {
            SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString);
            string query = @"select Result = 1 From TestsResult where TestsResult.TestAppointmentID = 
                            (select top 1 TestAppointmentID From TestAppointments_View 
                            Where LocalDrivingLicenseApplicationID = @ldlID
                            and TestTypeID = @ttID
                            and IsLocked = 1 order by AppointmentDate desc)
                            and TestResult = 1";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@ldlID", LDL_AppID);
            command.Parameters.AddWithValue("@ttID", TestType_ID);

            try
            {
                connection.Open();
                object Result = command.ExecuteScalar();
                if (Result != null)
                {
                    return true;
                }

            }
            catch (Exception ex) { }
            finally { connection.Close(); }

            return false;
        }
        static public int AddNewAppointment(int testType_ID, int LDL_AppID, DateTime appointment_Date,
                                   decimal paidFees, int createdByUserID, bool isLocked, int retakeTestApp_ID)
        {
            SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString);
            string query = @"Insert Into TestAppointments
            (TestTypeID,LocalDrivingLicenseApplicationID,AppointmentDate,PaidFees,CreatedByUserID,IsLocked,RetakeTestApp_ID)
            Values(@testT_ID,@LDL_id,@Appoi_date,@pFee,@C_B_U_id,@is_locked,@RetakeID);select SCOPE_IDENTITY();";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@testT_ID", testType_ID);
            command.Parameters.AddWithValue("@LDL_id", LDL_AppID);
            command.Parameters.AddWithValue("@Appoi_date", appointment_Date);
            command.Parameters.AddWithValue("@pFee", paidFees);
            command.Parameters.AddWithValue("@C_B_U_id", createdByUserID);
            command.Parameters.AddWithValue("@is_locked", isLocked);
            if(retakeTestApp_ID > 0)
                command.Parameters.AddWithValue("@RetakeID", retakeTestApp_ID);
            else
                command.Parameters.AddWithValue("@RetakeID", DBNull.Value);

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
        static public bool UpdateAppointment(int Appointment_ID,DateTime Appointment_Date,int createdByUserID,bool isLocked)
        {

            SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString);
            string query = @"Update TestAppointments set AppointmentDate = @appoiDate,CreatedByUserID = @c_b_uID,IsLocked = @is_Locked Where TestAppointmentID = @id";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@id", Appointment_ID);
            command.Parameters.AddWithValue("@appoiDate", Appointment_Date);
            command.Parameters.AddWithValue("@c_b_uID", createdByUserID);
            command.Parameters.AddWithValue("@is_Locked", isLocked);

            try
            {
                connection.Open();
                int EffectedRows = command.ExecuteNonQuery();
                if (EffectedRows > 0)
                    return true;
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Error in UpdateData = " + ex.Message);
            }
            finally { connection.Close(); }


            return false;
        }
        static public bool Find(int Appointment_ID,ref int testType_ID,ref int LDL_AppID,ref DateTime appointment_Date,
                              ref decimal paidFees,ref int createdByUserID,ref bool isLocked,ref int retakeTestApp_ID)
        {
            SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString);
            string query = @" select * from TestAppointments where TestAppointmentID = @id";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@id", Appointment_ID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    testType_ID = (int)reader["TestTypeID"];
                    LDL_AppID = (int)reader["LocalDrivingLicenseApplicationID"];
                    appointment_Date = (DateTime)reader["AppointmentDate"];
                    paidFees = Convert.ToDecimal(reader["PaidFees"]);
                    createdByUserID = (int)reader["CreatedByUserID"];
                    isLocked = Convert.ToBoolean(reader["IsLocked"]);
                    if(reader["RetakeTestApp_ID"] != DBNull.Value)
                        retakeTestApp_ID = (int)reader["RetakeTestApp_ID"];
                    else
                        retakeTestApp_ID = -1;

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
