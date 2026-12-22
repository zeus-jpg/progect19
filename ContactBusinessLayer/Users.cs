using System;
using System.Data;
using ContactsDataAccessLayer;

namespace ContactsBusinessLayer;

public class clsUsers
{
    public enum enMode
    {
        AddNew = 0,
        Update = 1
    };
    public enMode Mode = enMode.AddNew;
    public int ID { set;get ; }
    public string username { set;get ;}
    public string password { set;get ;}

    public clsUsers()
    {
        this.ID = -1;
        this.username = "";
        this.password = "";
        Mode=enMode.AddNew;
    }

    private clsUsers(int ID, string username, string password)
    {
        this.ID = ID;
        this.username = username;
        this.password = password;
        Mode=enMode.Update;
    }

    private bool _AddNewUser()
    {
        this.ID = clsUsersData.AddNewUser(this.username, this.password);
        return (this.ID != -1);
    }
    
    
    public static clsUsers FindUser(string User,string Password)
    {
        int ID = 0;

        if (clsUsersData.FindUser(ref ID,User,Password))

            return new clsUsers(ID, User,Password);
        else
            return null;

    }
    
    public static DataTable GetAllContacts()
    {
        return  clsUsersData.GetAllContacts();
    }
    
    public bool Save()
    {


        switch (Mode)
        {
            case enMode.AddNew:
                if (_AddNewUser())
                {

                    Mode = enMode.Update;
                    return true;
                }
                else
                {
                    return false;
                }


        }

        return false;
    }
}