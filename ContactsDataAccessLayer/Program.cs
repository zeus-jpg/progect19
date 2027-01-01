using System;
using System.Data;
using System.Data.SqlClient;

namespace ContactsDataAccessLayer
{
    public class clsContactDataAccess
    {
        public static bool GetContactInfoByID(int ID,ref string NationalNo, ref string FirstName, ref string SecondName, ref string ThirdName, ref string LastName,
            ref string Gender,ref DateTime DateOfBirth,ref int Nationality, ref string Email, ref string Phone, ref string ImagePath)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = "SELECT * FROM Persone WHERE PersoneID = @PersoneID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@PersoneID", ID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {

                    // The record was found
                    isFound = true;

                    NationalNo = (string)reader["NationalNo"];
                    FirstName = (string)reader["FistName"];
                    SecondName = (string)reader["SecondName"];
                    ThirdName = (string)reader["ThirdName"];
                    LastName = (string)reader["LastName"];
                    Gender = (string)reader["Gender"];
                    DateOfBirth = (DateTime)reader["DateOfBirth"];
                    Nationality = (int)reader["Nationality"];
                    Email = (string)reader["Email"];
                    Phone = (string)reader["Phone"];
                    if (reader["ImagePath"] != DBNull.Value)
                        ImagePath = (string)reader["ImagePath"];
                    else
                        ImagePath = "";
                    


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
        
        
        public static bool GetContactInfoByNationl(ref int ID,string NationalNo, ref string FirstName, ref string SecondName, ref string ThirdName, ref string LastName,
            ref string Gender,ref DateTime DateOfBirth,ref int Nationality, ref string Email, ref string Phone, ref string ImagePath)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = "SELECT * FROM Persone WHERE NationalNo = @NationalNo";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@NationalNo", NationalNo);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {

                    // The record was found
                    isFound = true;
                    ID = (int)reader["PersoneID"];
                    FirstName = (string)reader["FistName"];
                    SecondName = (string)reader["SecondName"];
                    ThirdName = (string)reader["ThirdName"];
                    LastName = (string)reader["LastName"];
                    Gender = (string)reader["Gender"];
                    DateOfBirth = (DateTime)reader["DateOfBirth"];
                    Nationality = (int)reader["Nationality"];
                    Email = (string)reader["Email"];
                    Phone = (string)reader["Phone"];
                    if (reader["ImagePath"] != DBNull.Value)
                        ImagePath = (string)reader["ImagePath"];
                    else
                        ImagePath = "";
                    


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
            string query = @"
    SELECT Persone.PersoneID,
           Persone.NationalNo,
           Persone.FistName,
           Persone.SecondName,
           Persone.ThirdName,
           Persone.LastName,
           Persone.Gender,
           Persone.DateOfBirth,
           Countries.ContryName AS Nationality,
           Persone.Phone,
           Persone.Email
    FROM Persone
    INNER JOIN Countries
        ON Persone.Nationality = Countries.CoutryId";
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
        
        public static int AddNewPersone(string NationalNo,  string FistName,  string SecondName,  string ThirdName,  string LastName,
             string Gender, DateTime DateOfBirth, int Nationality,  string Email,  string Phone, string ImagePath)
        {
            //this function will return the new contact id if succeeded and -1 if not.

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"INSERT INTO Persone (NationalNo,FistName,SecondName,ThirdName,LastName,
    Gender,DateOfBirth,Nationality,Email,Phone,ImagePath)
    VALUES (@NationalNo,@FistName,@SecondName,@ThirdName,@LastName,
    @Gender,@DateOfBirth,@Nationality,@Email,@Phone,@ImagePath);
    SELECT SCOPE_IDENTITY();";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@NationalNo", NationalNo);
            command.Parameters.AddWithValue("@FistName", FistName);
            command.Parameters.AddWithValue("@SecondName", SecondName);
            command.Parameters.AddWithValue("@ThirdName", ThirdName);
            command.Parameters.AddWithValue("@LastName", LastName);
            command.Parameters.AddWithValue("@Gender", Gender);
            command.Parameters.AddWithValue("@DateOfBirth", DateOfBirth);
            command.Parameters.AddWithValue("@Nationality", Nationality);
            command.Parameters.AddWithValue("@Email", Email);
            command.Parameters.AddWithValue("@Phone", Phone);

            if (!string.IsNullOrEmpty(ImagePath))
                command.Parameters.AddWithValue("@ImagePath", ImagePath);
            else
                command.Parameters.AddWithValue("@ImagePath", DBNull.Value);

            try
            {
                connection.Open();

                object result = command.ExecuteScalar();
                connection.Close();

                if (result != null && int.TryParse(result.ToString(), out int insertedID))
                {
                    return insertedID;
                }
                else
                {
                    return -1;
                }
            }

            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
               
            }

            return -1;
        }

        
        
        
        
        public static bool _UpdatePersone(int ID,string NationalNo,  string FistName,  string SecondName,  string ThirdName,  string LastName,
             string Gender, DateTime DateOfBirth, int Nationality,  string Email,  string Phone, string ImagePath)
        {
            //this function will return the new contact id if succeeded and -1 if not.
            int rowsAffected = 0;
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"UPDATE Persone
                     SET NationalNo = @NationalNo,
                         FistName = @FistName,
                         SecondName = @SecondName,
                         ThirdName = @ThirdName,
                         LastName = @LastName,
                         Gender = @Gender,
                         DateOfBirth = @DateOfBirth,
                         Nationality = @Nationality,
                         Email = @Email,
                         Phone = @Phone,
                         ImagePath = @ImagePath
                     WHERE PersoneID = @PersoneID";
            

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@PersoneID", ID);
            command.Parameters.AddWithValue("@NationalNo", NationalNo);
            command.Parameters.AddWithValue("@FistName", FistName);
            command.Parameters.AddWithValue("@SecondName", SecondName);
            command.Parameters.AddWithValue("@ThirdName", ThirdName);
            command.Parameters.AddWithValue("@LastName", LastName);
            command.Parameters.AddWithValue("@Gender", Gender);
            command.Parameters.AddWithValue("@DateOfBirth", DateOfBirth);
            command.Parameters.AddWithValue("@Nationality", Nationality);
            command.Parameters.AddWithValue("@Email", Email);
            command.Parameters.AddWithValue("@Phone", Phone);

            if (!string.IsNullOrEmpty(ImagePath))
                command.Parameters.AddWithValue("@ImagePath", ImagePath);
            else
                command.Parameters.AddWithValue("@ImagePath", DBNull.Value);

            try
            {
                connection.Open();

                rowsAffected =command.ExecuteNonQuery();
                connection.Close();

    
            }

            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
               
            }
            finally
            {
                connection.Close();
            }
            return (rowsAffected > 0);
        }
    }
}