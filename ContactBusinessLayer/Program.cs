using System;
using System.Data;
using ContactsDataAccessLayer;


namespace ContactsBusinessLayer
{
    public class clsContact
    {

        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode = enMode.AddNew;

        public int ID { set; get; }
        public string NationalNo { set; get; }
        public string FirstName { set; get; }
        
        public string SecondName { set; get; }
        
        public string ThirdName { set; get; }
        
        public string LastName { set; get; }
        
        public string Gender { set; get; }
        public DateTime DateOfBirth { set; get; }
        
        public int Nationality { set; get; }
        public string Email { set; get; }
        public string Phone { set; get; }
        public clsContry ContryInfo;


        public clsContact()

        {
            this.ID = -1;
            this.NationalNo = "";
            this.FirstName = "";
            this.SecondName = "";
            this.ThirdName = "";
            this.LastName = "";
            this.Gender = "";
            this.DateOfBirth = DateTime.Now;
            this.Nationality =1 ;
            this.Email = "";
            this.Phone = "";
            Mode = enMode.AddNew;

        }

        private clsContact(int ID,string NationalNo, string FirstName, string SecondName, string ThirdName, string LastName,
            string Gender,DateTime DateOfBirth,int Nationality, string Email, string Phone)

        {
            this.ID = ID;
            this.NationalNo = NationalNo;
            this.FirstName = FirstName;
            this.SecondName = SecondName;
            this.ThirdName = ThirdName;
            this.LastName = LastName;
            this.Gender = Gender;
            this.DateOfBirth = DateOfBirth;
            this.Nationality = Nationality;
            this.Email = Email;
            this.Phone = Phone;
            this.ContryInfo = clsContry.Find(Nationality);
            Mode = enMode.Update;

        }
        public static clsContact Find(int ID)
        {
            string NationalNo = "", SecondName = "", ThirdName = "", Gender = "";
            int Nationality = 1;
                
            string FirstName="", LastName="", Email="", Phone=""; 
            DateTime DateOfBirth=DateTime.Now;

            if (clsContactDataAccess.GetContactInfoByID(ID,ref NationalNo, ref FirstName, ref SecondName, ref ThirdName, ref LastName,
                    ref Gender,ref DateOfBirth,ref Nationality, ref Email, ref Phone))

                return new clsContact( ID, NationalNo,  FirstName,  SecondName,  ThirdName,  LastName,
                    Gender , DateOfBirth, Nationality,  Email,  Phone);
            else
                return null;

        }
        
        public static clsContact FindByNationl(string Nationl)
        {
            int ID = 0;
            string NationalNo = "", SecondName = "", ThirdName = "", Gender = "";
                int Nationality=1 ;
            
                
            string FirstName="", LastName="", Email="", Phone=""; 
            DateTime DateOfBirth=DateTime.Now;

            if (clsContactDataAccess.GetContactInfoByNationl(ref ID,Nationl, ref FirstName, ref SecondName, ref ThirdName, ref LastName,
                    ref Gender,ref DateOfBirth,ref Nationality, ref Email, ref Phone))

                return new clsContact(  ID, NationalNo,  FirstName,  SecondName,  ThirdName,  LastName,
                    Gender , DateOfBirth, Nationality,  Email,  Phone);
            else
                return null;

        }
        
        public static DataTable GetAllContacts()
        {
            return  clsContactDataAccess.GetAllContacts();
        }
        
        private bool _AddNewPersone()
        {
            //call DataAccess Layer 

            this.ID= clsContactDataAccess.AddNewPersone(this.NationalNo, this.FirstName, this.SecondName, this.ThirdName, this.LastName,
                this.Gender,this.DateOfBirth,this.Nationality,this.Email,this.Phone);
           
            return (this.ID != -1);
        }

        public bool Save()
        {


            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewPersone())
                    {

                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.Update:


                    return true;
            }
            return false;
        }
    }
}
