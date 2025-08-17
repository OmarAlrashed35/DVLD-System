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
    static public class clsPeopleData
    {
        static public DataTable GetAllPeople()
        {
            DataTable result = new DataTable();
            SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString);
            string query = @"select * from PersonList";
            SqlCommand command = new SqlCommand(query, connection);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if(reader.Read())
                {
                    result.Load(reader);
                }
                reader.Close();
            }
            catch (Exception ex) { }
            finally { connection.Close(); }

            return result;
        }
        static public bool IsExists(string NationalNo)
        {
            bool result = false;
            SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString);
            string query = "select PersonID from Persons Where NationalNo = @nNo";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@nNo", NationalNo);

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
        static public bool IsExists(int ID)
        {
            bool result = false;
            SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString);
            string query = "select PersonID from Persons Where PersonID = @nNo";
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
        static public int AddNewPersonData(string NationalNo, string FName, string sName, string thiName, string lName,
            DateTime DateOfBirth,bool Gendor, string Address, string Phone, string Email, int Country, string ImagePath)
        {

            SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString);
            string query = @"insert into Persons (NationalNo,FirstName,SecondName,ThirdName
                                                 ,LastName,DateOfBirth
                                                 ,Gendor,Address,Phone
                                                 ,Email,NationalityCountryID,ImagePath)
                            values (@nationalNo,@fname,@sname,@thiname,@lname,@dateofbirth,
                                    @gendor,@address,@phone,@email
                                    ,@country,@imagePath);select SCOPE_IDENTITY();";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@nationalNo", NationalNo);
            command.Parameters.AddWithValue("@fname", FName);
            command.Parameters.AddWithValue("@sname", sName);
            if (thiName == string.Empty)
                command.Parameters.AddWithValue("@thiname", DBNull.Value);
            else
                command.Parameters.AddWithValue("@thiname", thiName);
            
            command.Parameters.AddWithValue("@lname", lName);
            command.Parameters.AddWithValue("@dateofbirth", DateOfBirth);
            if (Email == string.Empty)
                command.Parameters.AddWithValue("@email", DBNull.Value);
            else
                command.Parameters.AddWithValue("@email", Email);
            
            command.Parameters.AddWithValue("@phone", Phone);
            command.Parameters.AddWithValue("@address", Address);
            command.Parameters.AddWithValue("@gendor", Gendor);
            command.Parameters.AddWithValue("@country", Country);
            if(string.IsNullOrEmpty(ImagePath))
                command.Parameters.AddWithValue("@imagePath", DBNull.Value);
            else
                command.Parameters.AddWithValue("@imagePath", ImagePath);

            try
            {
                connection.Open();
                object newID = command.ExecuteScalar();
                if(newID != null && int.TryParse(newID.ToString(), out int insertedID))
                    return insertedID;
            }
            catch (Exception ex) 
            {
                Debug.WriteLine("Error in AddNewPersonData = " + ex.Message); 
            }
            finally { connection.Close(); }


            return -1;
        }


        static public bool UpdatePersonData(int ID,string NationalNo, string FName, string sName, string thiName, string lName,
            DateTime DateOfBirth, bool Gendor, string Address, string Phone, string Email, int Country, string ImagePath)
        {

            SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString);
            string query = @"Update Persons set 
                                     NationalNo=@nationalNo,FirstName=@fname,SecondName=@sname,
                                    ThirdName=@thiname,LastName=@lname,DateOfBirth=@dateofbirth,
                                    Gendor=@gendor,Address=@address,Phone=@phone,Email=@email
                                    ,NationalityCountryID=@country,ImagePath=@imagePath  Where PersonID = @id";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@id", ID);
            command.Parameters.AddWithValue("@nationalNo", NationalNo);
            command.Parameters.AddWithValue("@fname", FName);
            command.Parameters.AddWithValue("@sname", sName);
            if (thiName == string.Empty)
                command.Parameters.AddWithValue("@thiname", DBNull.Value);
            else
                command.Parameters.AddWithValue("@thiname", thiName);

            command.Parameters.AddWithValue("@lname", lName);
            command.Parameters.AddWithValue("@dateofbirth", DateOfBirth);
            if (Email == string.Empty)
                command.Parameters.AddWithValue("@email", DBNull.Value);
            else
                command.Parameters.AddWithValue("@email", Email);

            command.Parameters.AddWithValue("@phone", Phone);
            command.Parameters.AddWithValue("@address", Address);
            command.Parameters.AddWithValue("@gendor", Gendor);
            command.Parameters.AddWithValue("@country", Country);
            if (string.IsNullOrEmpty(ImagePath))
                command.Parameters.AddWithValue("@imagePath", DBNull.Value);
            else
                command.Parameters.AddWithValue("@imagePath", ImagePath);

            try
            {
                connection.Open();
                int EffectedRows = command.ExecuteNonQuery();
                if (EffectedRows > 0)
                    return true;
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Error in UpdatePersonData = " + ex.Message);
            }
            finally { connection.Close(); }


            return false;
        }


        static public bool Find(int id,ref string NationalNo,ref string FName,ref string sName,ref string thiName,ref string lName,
            ref DateTime DateOfBirth,ref bool Gendor,ref string Address,ref string Phone,ref string Email,ref int Country,ref string ImagePath)
        {
            SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString);
            string query = "select * from Persons where PersonID = @nNo";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@nNo", id);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if(reader.Read())
                {
                    NationalNo = (string)reader["NationalNo"];
                    FName = (string)reader["FirstName"];
                    sName = (string)reader["SecondName"];
                    thiName = (reader["ThirdName"] != DBNull.Value) ? (string)reader["ThirdName"]:string.Empty;
                    lName = (string)reader["LastName"];
                    DateOfBirth = (DateTime)reader["DateOfBirth"];
                    Gendor = (bool)reader["Gendor"];
                    Address = (string)reader["Address"];
                    Phone = (string)reader["Phone"];
                    Email = (reader["Email"] != DBNull.Value) ? (string)reader["Email"] : string.Empty;
                    Country = Convert.ToInt32(reader["NationalityCountryID"]);
                    ImagePath = (reader["ImagePath"] != DBNull.Value) ? (string)reader["ImagePath"]:string.Empty;
                    reader.Close();
                    return true;
                }
                
            }
            catch (Exception ex) { }
            finally { connection.Close(); }


            return false;
        }

        static public bool Find(ref int id,string NationalNo, ref string FName, ref string sName, ref string thiName, ref string lName,
            ref DateTime DateOfBirth, ref bool Gendor, ref string Address, ref string Phone, ref string Email, ref int Country, ref string ImagePath)
        {
            SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString);
            string query = "select * from Persons where NationalNo = @nNo";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@nNo", NationalNo);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    id = (int)reader["PersonID"];
                    FName = (string)reader["FirstName"];
                    sName = (string)reader["SecondName"];
                    thiName = (reader["ThirdName"] != DBNull.Value) ? (string)reader["ThirdName"] : string.Empty;
                    lName = (string)reader["LastName"];
                    DateOfBirth = (DateTime)reader["DateOfBirth"];
                    Gendor = (bool)reader["Gendor"];
                    Address = (string)reader["Address"];
                    Phone = (string)reader["Phone"];
                    Email = (reader["Email"] != DBNull.Value) ? (string)reader["Email"] : string.Empty;
                    Country = Convert.ToInt32(reader["NationalityCountryID"]);
                    ImagePath = (reader["ImagePath"] != DBNull.Value) ? (string)reader["ImagePath"] : string.Empty;
                    reader.Close();
                    return true;
                }

            }
            catch (Exception ex) { }
            finally { connection.Close(); }


            return false;
        }

        static public bool Delete(int id)
        {
            SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString);
            string query = "delete Persons where PersonID = @nNo";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@nNo", id);

            try
            {
                connection.Open();
                return command.ExecuteNonQuery() > 0;

            }
            catch (Exception ex) { }
            finally { connection.Close(); }

            return false;
        }


    }
}
