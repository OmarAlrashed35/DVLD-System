using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace clsData
{
    public class ClsDetainedLicenses_Data
    {
        static public DataTable GetAllLicenses()
        {
            DataTable Licenses = new DataTable();
            SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString);
            string query = @"select * from DetainedLicenses_View Order By DetainDate asc";
            SqlCommand command = new SqlCommand(query, connection);
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.HasRows)
                {
                    Licenses.Load(reader);
                }
                reader.Close();
            }
            catch (Exception ex) { }
            finally { connection.Close(); }

            return Licenses;
        }
        static public int AddNew(int License_ID, DateTime Detain_Date,
            decimal Fine_Fees, int CreatedByUser_ID, bool Is_Released, DateTime Release_Date,
            int ReleasedByUser_ID, int ReleaseApplication_ID)
        {
            SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString);
            string query = @"insert into DetainedLicenses 
            (LicenseID,DetainDate,FineFees,CreatedByUserID,IsReleased,ReleaseDate,ReleasedByUserID,ReleaseApplicationID)
            values
            (@LicenseID,@DetainDate,@FineFees,@CreatedByUserID,@IsReleased,
            @ReleaseDate,@ReleasedByUserID,@ReleaseApplicationID);select SCOPE_IDENTITY();";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@LicenseID", License_ID);
            command.Parameters.AddWithValue("@DetainDate", Detain_Date);
            command.Parameters.AddWithValue("@FineFees", Fine_Fees);
            command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUser_ID);
            command.Parameters.AddWithValue("@IsReleased", Is_Released);
            if (Release_Date < DateTime.Now)
                command.Parameters.AddWithValue("@ReleaseDate",DBNull.Value);
            else
                command.Parameters.AddWithValue("@ReleaseDate", Release_Date);

            if (ReleasedByUser_ID == -1)
                command.Parameters.AddWithValue("@ReleasedByUserID", DBNull.Value);
            else
                command.Parameters.AddWithValue("@ReleasedByUserID", ReleasedByUser_ID);

            if (ReleaseApplication_ID == -1)
                command.Parameters.AddWithValue("@ReleaseApplicationID", DBNull.Value);
            else
                command.Parameters.AddWithValue("@ReleaseApplicationID", ReleaseApplication_ID);
            try
            {
                connection.Open();
                object result = command.ExecuteScalar();
                if (result != null && int.TryParse(result.ToString(), out int ID)) 
                {
                    return ID;
                }
            }
            catch (Exception ex) { Debug.WriteLine("Error in AddNewData = " + ex.Message); }
            finally { connection.Close(); }
            return -1;
        }
        static public bool Find_ByLicenseID(ref int DetainID, int LicenseID,ref DateTime DetainDate,
            ref decimal FineFees,ref int CreatedByUserID,ref bool IsReleased,ref DateTime ReleaseDate,
            ref int ReleasedByUserID,ref int ReleaseApplicationID)
        {
            SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString);
            string query = "select * from DetainedLicenses where LicenseID = @L_ID";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@L_ID", LicenseID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    DetainID = (int)reader["DetainID"];
                    DetainDate = (DateTime)reader["DetainDate"];
                    FineFees = (decimal)reader["FineFees"];
                    CreatedByUserID = (int)reader["CreatedByUserID"];
                    IsReleased = (bool)reader["IsReleased"];
                    ReleaseDate = (reader["ReleaseDate"] == DBNull.Value) ? Convert.ToDateTime("01/01/0001"):(DateTime)reader["ReleaseDate"];
                    ReleasedByUserID = (reader["ReleasedByUserID"] == DBNull.Value) ? -1:(int)reader["ReleasedByUserID"];
                    ReleaseApplicationID = (reader["ReleaseApplicationID"] == DBNull.Value) ? -1:(int)reader["ReleaseApplicationID"];
                    return true;
                }
                reader.Close();
            }
            catch (Exception ex) { }
            finally { connection.Close(); }


            return false;
        }
        static public bool IsDetained(int LicenseID)
        {
            SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString);
            string query = @"select DetainID from DetainedLicenses Where IsReleased = 0 And LicenseID = @License_ID";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@License_ID", LicenseID);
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
        static public bool Release(int DetainID, DateTime ReleaseDate,int ReleasedUserID,int ReleaseAppID)
        {
            SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString);
            string query = @"Update DetainedLicenses set 
            IsReleased = 1,
            ReleaseDate = @Release_Date,
            ReleasedByUserID = @ReleasedByUser_ID,
            ReleaseApplicationID = @ReleaseApplication_ID
            Where DetainID = @Detain_ID";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@Detain_ID", DetainID);
            command.Parameters.AddWithValue("@Release_Date", ReleaseDate);
            command.Parameters.AddWithValue("@ReleasedByUser_ID", ReleasedUserID);
            command.Parameters.AddWithValue("@ReleaseApplication_ID", ReleaseAppID);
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
    }
}
