using System;
using System.Data;
using ContactsBusinessLayer;

namespace ContactsConsolApp
{
    internal class Program
    {
        public static void testFindPersone(int ID)

        {
            clsContact Contact1 = clsContact.Find(ID);

            if (Contact1 != null)
            {
                Console.WriteLine(Contact1.FirstName+ " " + Contact1.LastName);
                Console.WriteLine(Contact1.Gender);
                Console.WriteLine(Contact1.Nationality);
                Console.WriteLine(Contact1.Phone);
            }
            else 
            {
                Console.WriteLine("Contact [" + ID + "] Not found!");   
            }
        }
        
        public static void FindPersone(string Nationl)

        {
            clsContact Contact1 = clsContact.FindByNationl(Nationl);

            if (Contact1 != null)
            {
                Console.WriteLine(Contact1.FirstName+ " " + Contact1.LastName);
                Console.WriteLine(Contact1.Gender);
                Console.WriteLine(Contact1.Nationality);
                Console.WriteLine(Contact1.Phone);
            }
            else 
            {
                Console.WriteLine("Contact [" + Nationl + "] Not found!");   
            }
        }
        static void ListContacts()
        {
            DataTable dataTable = clsContact.GetAllContacts();
            Console.WriteLine("contact Data: ");

            foreach (DataRow row in dataTable.Rows)
            {
                Console.WriteLine($"{row["PersoneID"]},  {row["FistName"]} {row["LastName"]}");
            }
        }
        
        static void testAddNewContact()


        {
            clsContact Contact1 = new clsContact();
            Contact1.NationalNo = "N7";
            Contact1.FirstName = "Fadi";
            Contact1.SecondName = "Fadi";
            Contact1.ThirdName = "Fadi";
            Contact1.LastName = "Maher";
            Contact1.Gender = "Male";
            Contact1.DateOfBirth = new DateTime(1977, 11, 6, 10, 30, 0);
            Contact1.Nationality = 1;
            Contact1.Email = "A@a.com";
            Contact1.Phone = "010010";
 
          
            if (Contact1.Save())
            {

                Console.WriteLine("Contact Added Successfully with id=" + Contact1.ID);
            }

        }
        
        static void testAddNewUser()


        {
            clsUsers User1 = new clsUsers();

            User1.username = "youness";
            User1.password = "12345";



            if (User1.Save())
            {

                Console.WriteLine("Country Added Successfully with id=" + User1.ID);
            }

        }
        
        
        public static void testFindUser(string UserName,string Password)

        {
            clsUsers User1 = clsUsers.FindUser(UserName,Password);

            if (User1 != null)
            {
                Console.WriteLine(User1.ID);
                Console.WriteLine(User1.username);
                Console.WriteLine(User1.password);

            }
            else 
            {
                Console.WriteLine("User [" + UserName + "] Not found!");   
            }
        }
        
        static void ListUsers()
        {
            DataTable dataTable = clsUsers.GetAllContacts();
            Console.WriteLine("Users Data: ");

            foreach (DataRow row in dataTable.Rows)
            {
                Console.WriteLine($"{row["UserID"]},  {row["UserName"]} {row["PassWord"]}");
            }
        }

        static void testContrys()
        {
            clsContry contry = clsContry.Find(1);
            Console.WriteLine(contry.ContryName);
            
        }
        static void Main(string[] args)
        {
            
            //testFindPersone(1);
               // ListContacts();
              // testAddNewContact();
              //testFindUser("youness","12345");
              //ListUsers();
              testContrys();
        }
    }
}