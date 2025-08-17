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
    static public class clsApplications_Data
    {
        //static public DataTable GetAll_Applications()
        //{
        //    DataTable result = new DataTable();
        //    SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString);
        //    string query = @"select * from Servises";
        //    SqlCommand command = new SqlCommand(query, connection);

        //    try
        //    {
        //        connection.Open();
        //        SqlDataReader reader = command.ExecuteReader();
        //        if (reader.HasRows)
        //        {
        //            result.Load(reader);
        //        }
        //        reader.Close();
        //    }
        //    catch (Exception ex) { }
        //    finally { connection.Close(); }

        //    return result;
        //}
        static public int AddNew(int personId, DateTime date, int ServisID, int status,
                                DateTime lastStatusDate, decimal Fee, int CreatedUserId)
        {
            SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString);
            string query = @"insert into Requists (ApplicantPersonID,Date,Servis_ID,Status,LastStatusDate,PaidFees,CreatedByUserID)
              values (@person_ID,@date,@servisId,@statusId,@lastStatusId,@fees,@createdUserId);select SCOPE_IDENTITY();";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@person_ID", personId);
            command.Parameters.AddWithValue("@date", date);
            command.Parameters.AddWithValue("@servisId", ServisID);
            command.Parameters.AddWithValue("@statusId", status);
            command.Parameters.AddWithValue("@lastStatusId", lastStatusDate);
            command.Parameters.AddWithValue("@fees", Fee);
            command.Parameters.AddWithValue("@createdUserId", CreatedUserId);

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
        static public bool Update(int AppID,int Status,DateTime LastAppDate,int CreatedUserID)
        {

            SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString);
            string query = @"Update Requists set Status=@stat,LastStatusDate=@Last_Status_Date,CreatedByUserID=@C_B_UserId Where RequistID = @id";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@id", AppID);
            command.Parameters.AddWithValue("@stat", Status);
            command.Parameters.AddWithValue("@Last_Status_Date", LastAppDate);
            command.Parameters.AddWithValue("@C_B_UserId", CreatedUserID);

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
        
        static public bool Find(int ID,ref int personId, ref DateTime date,ref int ServisID,ref string status,
                              ref DateTime lastStatusDate,ref decimal Fee,ref int CreatedUserId)
        {
            SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString);
            string query = @"select RequistID,ApplicantPersonID,Date,Servis_ID, Status = case 
						When Requists.Status = 1 then 'New'
						when Requists.Status = 2 then 'Canceled'
						when Requists.Status = 3 then 'Completed'
						end ,
                        LastStatusDate,PaidFees,CreatedByUserID
                        from Requists Where RequistID = @nNo";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@nNo", ID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    personId = (int)reader["ApplicantPersonID"];
                    date = (DateTime)reader["Date"];
                    ServisID = (int)reader["Servis_ID"];
                    status = (string)reader["Status"];
                    lastStatusDate = (DateTime)reader["LastStatusDate"];
                    Fee = Convert.ToDecimal(reader["PaidFees"]);
                    CreatedUserId = (int)reader["CreatedByUserID"];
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
