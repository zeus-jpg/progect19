using System;
using System.Data;
using System.Data.SqlClient;

namespace ContactsDataAccessLayer;

public class clsUsersData
{
    public static bool GetUserInfoById(int Id, string UserName, string PassWord)
    {
        bool isFound = false;

        SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

        string query = "SELECT * FROM Users WHERE UserID = @UserID";

        SqlCommand command = new SqlCommand(query, connection);

        command.Parameters.AddWithValue("@UserID", Id);
        
        try
        {
            connection.Open();
            SqlDataReader reader = command.ExecuteReader();

            if (reader.Read())
            {
                isFound = true;
                  
                UserName = (string)reader["UserName"];

                if (reader["PassWord"] != DBNull.Value)
                {
                    PassWord = (string)reader["PassWord"];
                }
                else
                {
                    PassWord = "";
                }
                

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
    
    
    
    public static int AddNewUser(string UserName,string PassWord)
    {
        //this function will return the new contact id if succeeded and -1 if not.
        int UserID = -1;

        SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

        string query = @"INSERT INTO Users (UserName,PassWord)
                             VALUES (@UserName,@PassWord);
                             SELECT SCOPE_IDENTITY();";

        SqlCommand command = new SqlCommand(query, connection);

        command.Parameters.AddWithValue("@UserName", UserName);

        if (PassWord != "")
            command.Parameters.AddWithValue("@PassWord", PassWord);
        else
            command.Parameters.AddWithValue("@PassWord", System.DBNull.Value);

        try
        {
            connection.Open();

            object result = command.ExecuteScalar();
            

            if (result != null && int.TryParse(result.ToString(), out int insertedID))
            {
                UserID = insertedID;
            }
        }

        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
               
        }

        finally 
        { 
            connection.Close(); 
        }


        return UserID;
    }
public static bool FindUser(ref int ID,string Username,string Password)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

        
            string query = "SELECT * FROM Users WHERE UserName = @UserName AND PassWord = @PassWord";

     
            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@UserName", Username);
            command.Parameters.AddWithValue("@PassWord", Password);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {

                    // The record was found
                    isFound = true;
                    ID = (int)reader["UserID"];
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

        public static DataTable GetAllContacts()
        {
            DataTable dt = new DataTable();
            SqlConnection connection=new SqlConnection(clsDataAccessSettings.ConnectionString);
            string query = @"SELECT * FROM Users";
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