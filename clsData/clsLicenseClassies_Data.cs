using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace clsData
{
    static public class clsLicenseClassies_Data
    {
        static public DataTable GetAll_LicenseClasses()
        {
            DataTable result = new DataTable();
            SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString);
            string query = @"select * from LicenseClasses";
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

        static public bool Find(int Id,ref string className,ref string classDescription,
                                  ref int minAllowedAge,ref int defaultValidityLength,ref decimal classFee)
        {
            SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString);
            string query = "select * from LicenseClasses where LicenseClassID = @nNo";
            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@nNo", Id);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    className = (string)reader["ClassName"];
                    classDescription = (string)reader["ClassDescription"];
                    minAllowedAge = (byte)reader["MinimumAllowedAge"];
                    defaultValidityLength = (byte)reader["DefaultValidityLength"];
                    classFee = (decimal)reader["ClassFees"];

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
