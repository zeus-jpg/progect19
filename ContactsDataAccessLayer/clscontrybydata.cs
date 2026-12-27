using System;
using System.Data;
using System.Data.SqlClient;

namespace ContactsDataAccessLayer;

public class clscontrydata
{
    public static bool GetContryInfoById(int Id, ref string ContryName)
    {
        bool isFound = false;

        SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

        string query = "SELECT * FROM Countries WHERE CoutryId = @CoutryId";

        SqlCommand command = new SqlCommand(query, connection);

        command.Parameters.AddWithValue("@CoutryId", Id);
        
        try
        {
            connection.Open();
            SqlDataReader reader = command.ExecuteReader();

            if (reader.Read())
            {
                isFound = true;
                  
                ContryName = (string)reader["ContryName"];

      

            }
            else
            {
                // The record was not found
                isFound = false;
            }

            reader.Close();
               

        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
            isFound = false;
        }
        finally
        { 
            connection.Close(); 
        }

        return isFound;
    }

    public static bool GetContryInfoByName(string ContryName,ref int Id )
    {
        bool isFound = false;

        SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

        string query = "SELECT * FROM Countries WHERE ContryName = @ContryName";

        SqlCommand command = new SqlCommand(query, connection);

        command.Parameters.AddWithValue("@ContryName", ContryName);
        
        try
        {
            connection.Open();
            SqlDataReader reader = command.ExecuteReader();

            if (reader.Read())
            {
                isFound = true;
                  
                Id = (int)reader["CoutryId"];

      

            }
            else
            {
                // The record was not found
                isFound = false;
            }

            reader.Close();
               

        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
            isFound = false;
        }
        finally
        { 
            connection.Close(); 
        }

        return isFound;
    }

        public static DataTable GetAllContrys()
        {
            DataTable dt = new DataTable();
            SqlConnection connection=new SqlConnection(clsDataAccessSettings.ConnectionString);
            string query = @"SELECT * FROM Countries";
            SqlCommand command = new SqlCommand(query, connection);
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.HasRows)
                {
                    dt.Load(reader);
                }
                reader.Close();
                connection.Close();
            }
            catch (Exception e)
            {
                
            }
            finally
            {
                connection.Close();
            }

            return dt;
        }
}