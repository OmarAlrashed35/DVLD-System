using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Diagnostics;
using System.Net;
using System.Security.Policy;
using System.Xml.Linq;

namespace clsData
{
    static public class clsUserData
    {
        static public DataTable GetAllUsers()
        {
            DataTable result = new DataTable();
            SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString);
            string query = @"select * from UsersInfo";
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
        static public bool IsExists(int ID)
        {
            bool result = false;
            SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString);
            string query = "select UserID from Users Where UserID = @nNo";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@nNo", ID);

            try
            {
                connection.Open();
                object reader = command.ExecuteScalar();

                result = (reader != null);
            }
            catch (Exception ex) { }
            finally { connection.Close(); }

            return result;
        }
        static public bool IsExists(string UserName)
        {
            bool result = false;
            SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString);
            string query = "select UserID from Users Where UserName = @nNo";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@nNo", UserName);

            try
            {
                connection.Open();
                object reader = command.ExecuteScalar();

                result = (reader != null);
            }
            catch (Exception ex) { }
            finally { connection.Close(); }

            return result;
        }

        static public int AddNewUserData(int PersonId,string UserName,string Password,bool isActive)
        {
            SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString);
            string query = @"insert into Users (PersonID,UserName,Password,IsActive)
                                        values (@personId,@userName,@password,@isActive);select SCOPE_IDENTITY();";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@personId", PersonId);
            command.Parameters.AddWithValue("@userName", UserName);
            command.Parameters.AddWithValue("@password", Password);
            command.Parameters.AddWithValue("@isActive", isActive);

            try
            {
                connection.Open();
                object newID = command.ExecuteScalar();
                if (newID != null && int.TryParse(newID.ToString(), out int insertedID))
                    return insertedID;
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Error in AddNewUserData = " + ex.Message);
            }
            finally { connection.Close(); }


            return -1;
        }
        static public bool UpdateUserData(int UserId,string UserName, string Password, bool isActive)
        {

            SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString);
            string query = @"Update Users set UserName=@userName,Password=@password,IsActive=@isActive Where UserID = @id";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@id", UserId);
            command.Parameters.AddWithValue("@userName", UserName);
            command.Parameters.AddWithValue("@password", Password);
            command.Parameters.AddWithValue("@isActive", isActive);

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
        static public bool DeleteUserData(int UserId)
        {
            SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString);
            string query = "delete Users where UserID = @nNo";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@nNo", UserId);

            try
            {
                connection.Open();
                return command.ExecuteNonQuery() > 0;

            }
            catch (Exception ex) { }
            finally { connection.Close(); }

            return false;
        }


        static public bool Find_ByUserID(int id, ref int personID, ref string userName, ref string password, ref bool isActive)
        {
            SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString);
            string query = "select * from Users where UserID = @nNo";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@nNo", id);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    personID = (int)reader["PersonID"];
                    userName = (string)reader["UserName"];
                    password = (string)reader["Password"];
                    isActive = (bool)reader["IsActive"];
                    return true;
                }
                reader.Close();
            }
            catch (Exception ex) { }
            finally { connection.Close(); }


            return false;
        }
        static public bool Find_ByPersonID(ref int id, int personID, ref string userName, ref string password, ref bool isActive)
        {
            SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString);
            string query = "select * from Users where PersonID = @nNo";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@nNo", personID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    id = (int)reader["UserID"];
                    userName = (string)reader["UserName"];
                    password = (string)reader["Password"];
                    isActive = (bool)reader["IsActive"];
                    return true;
                }

            }
            catch (Exception ex) { }
            finally { connection.Close(); }


            return false;
        }
        static public bool Find_ByUserName(ref int id, ref int personID, string userName, ref string password, ref bool isActive)
        {
            SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString);
            string query = "select * from Users where UserName = @nNo";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@nNo", userName);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    id = (int)reader["UserID"];
                    personID = (int)reader["PersonID"];
                    password = (string)reader["Password"];
                    isActive = (bool)reader["IsActive"];
                    return true;
                }

            }
            catch (Exception ex) { }
            finally { connection.Close(); }


            return false;
        }

    }
}
