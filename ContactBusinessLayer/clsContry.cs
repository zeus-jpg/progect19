using System;
using System.Data;
using ContactsDataAccessLayer;

namespace ContactsBusinessLayer;

public class clsContry
{

    public int ID { set;get ; }
    public string ContryName { set;get ;}

    public clsContry()
    {
        this.ID = -1;
        this.ContryName = "";
    }

    private clsContry(int ID, string ContryName)
    {
        this.ID = ID;
        this.ContryName = ContryName;
   
    }

  
    
    public static clsContry Find(string ContryName)
    {
        int ID = 0;

        if (clscontrydata.GetContryInfoByName(ContryName,ref ID))

            return new clsContry(ID,ContryName);
        else
            return null;

    }
    public static clsContry Find(int Id)
    {
        string ContryName = "";

        if (clscontrydata.GetContryInfoById(Id,ref ContryName))

            return new clsContry(Id,ContryName);
        else
            return null;

    }
    public static DataTable GetAllContacts()
    {
        return  clscontrydata.GetAllContrys();
    }
    
}