using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace clsData
{
    static public class clsManageTestTypes_Data
    {
        static public DataTable GetAll_TestTypes()
        {
            DataTable result = new DataTable();
            SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString);
            string query = @"SELECT TestTypeID as ID, TestTypeTitle as Title, TestTypeDescription as Description, TestTypeFees as Fee
                             FROM TestTypes";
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

        static public bool Find(int id, ref string title, ref string desc, ref decimal fee)
        {
            SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString);
            string query = @"select * From TestTypes where TestTypeID = @tt_ID";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@tt_ID", id);
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    title = (string)reader["TestTypeTitle"];
                    desc = (string)reader["TestTypeDescription"];
                    fee = (decimal)reader["TestTypeFees"];
                    reader.Close();
                    return true;
                }

            }
            catch (Exception ex) { }
            finally { connection.Close(); }

            return false;
        }
        static public bool Update(int ID, string Title, string Desc, decimal Fee)
        {
            SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString);
            string query = @"Update TestTypes set 
                           TestTypeTitle = @TestTitle,TestTypeDescription = @TestDesc, TestTypeFees = @TestFee
                           Where TestTypeID = @id";
            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@id", ID);
            command.Parameters.AddWithValue("@TestTitle", Title);
            command.Parameters.AddWithValue("@TestDesc", Desc);
            command.Parameters.AddWithValue("@TestFee", Fee);

            try
            {
                connection.Open();
                int EffectedRows = command.ExecuteNonQuery();
                if (EffectedRows > 0)
                    return true;
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Error = " + ex.Message);
            }
            finally { connection.Close(); }


            return false;
        }


    }
}
