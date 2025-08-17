using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;
using System.Diagnostics;

namespace clsData
{
    static public class clsTestResult_Data
    {
        static public int AddNew (int TestAppointmentID, bool TestResult,
                                  string Notes, int CreatedByUserID)
        {
            SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString);
            string query = @"insert into TestsResult (TestAppointmentID,TestResult,Notes,CreatedByUserID)
				  values(@testApoi_ID,@Test_Result,@TestNotes,@C_B_U_ID);select SCOPE_IDENTITY();";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@testApoi_ID", TestAppointmentID);
            command.Parameters.AddWithValue("@Test_Result", TestResult);
            if(Notes == string.Empty || string.IsNullOrWhiteSpace(Notes))
                command.Parameters.AddWithValue("@TestNotes", DBNull.Value);
            else
                command.Parameters.AddWithValue("@TestNotes", Notes);
            command.Parameters.AddWithValue("@C_B_U_ID", CreatedByUserID);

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
        static public bool Find(int Id,ref int TestAppointmentID,ref bool TestResult,
                                 ref string Notes,ref int CreatedByUserID)
        {
            SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString);
            string query = "select * from TestsResult where TestResult_ID = @nNo";
            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@nNo", Id);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    TestAppointmentID = (int)reader["TestAppointmentID"];
                    TestResult = (bool)reader["TestResult"];
                    Notes = (string)reader["Notes"];
                    CreatedByUserID = (int)reader["CreatedByUserID"];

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
