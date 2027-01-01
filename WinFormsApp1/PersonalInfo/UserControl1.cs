using System;
using System.Data;
using ContactsBusinessLayer;

namespace WinFormsApp1;

public partial class UserControl1 : UserControl
{
    private clsContact _Contact;
    private int _PersonID = -1;

    public int PersonID
    {
        get { return _PersonID; }
    }
    
    public clsContact SelectedPersonInfo
    {
        get { return _Contact; }
    }
    public UserControl1()
    {
        InitializeComponent();
    }

    DataTable dt;
    DataTable dtUser;

    public void LoadPersonInfo(int personId)
    {
        _Contact = clsContact.Find(personId);
        if (_Contact == null)
        {
            ResetPersonInfo();
            MessageBox.Show("No Person with PersonID = " + personId);
            return;
        }

        _FillPersonInfo();
    }
    public void ResetPersonInfo()
    {
        _PersonID = -1;
        _Contact = null;
        label2.Text = "[????]";
        label3.Text = "[????]";
        label4.Text = "[????]";
        label5.Text = "[????]";
        label6.Text = "[????]";
        label7.Text = "[????]";
        label8.Text = "[????]";
        label9.Text = "[????]";
        label10.Text = "[????]";
    }
    private void _FillPersonInfo()
    {
        _PersonID = _Contact!.ID;
        label2.Text = _Contact.ID.ToString();
        label3.Text = $"{_Contact.FirstName} {_Contact.LastName}".Trim();
        label4.Text = _Contact.NationalNo;
        label5.Text = _Contact.Gender;
        label6.Text = _Contact.Email;
        label7.Text = _Contact.ContryInfo?.ContryName ?? "";
        label8.Text = _Contact.DateOfBirth.ToShortDateString();
        label9.Text = _Contact.Phone;
        label10.Text = _Contact.ContryInfo?.ContryName ?? "";
        pictureBox1.ImageLocation = _Contact.ImagePath;
    }
    public void _RefreshContactsList()
    {
        dt = clsContact.GetAllContacts();
    }
    public void _RefreshUsers()
    {
         dtUser = clsUsers.GetAllContacts();

          
    }
    public void FilterData(string personId)
    {
        _RefreshContactsList();
        if (dt == null || !dt.Columns.Contains("PersoneID"))
        {
            MessageBox.Show("DataTable or PersoneID column is missing!");
            return;
        }

        DataRow[] result = dt.Select($"[PersoneID] = {personId}");

        if (result.Length > 0)
        {
            DataRow row = result[0];

            label2.Text = row["PersoneID"]?.ToString() ?? "";
            label3.Text = $"{row["FistName"]} {row["LastName"]}".Trim();
            label4.Text = row["NationalNo"]?.ToString() ?? "";
            label5.Text = row["Gender"]?.ToString() ?? "";
            label6.Text = row["Email"]?.ToString() ?? "";
            label7.Text = row["Nationality"]?.ToString() ?? "";

            if (row["DateOfBirth"] != DBNull.Value)
                label8.Text = Convert.ToDateTime(row["DateOfBirth"]).ToShortDateString();
            else
                label8.Text = "";

            label9.Text = row["Phone"]?.ToString() ?? "";
            label10.Text = row["Nationality"]?.ToString() ?? "";
        }
        else
        {
            MessageBox.Show("NOT FOUND");
        }
    }
    public void FilterDataUsers(string UserID)
    {
        _RefreshUsers();
        if (dtUser == null || !dtUser.Columns.Contains("UserID"))
        {
            MessageBox.Show("DataTable or UserID column is missing!");
            return;
        }

        DataRow[] result = dtUser.Select($"[UserID] = {UserID}");

        if (result.Length > 0)
        {
            DataRow row = result[0];

            label1.Text = row["UserID"]?.ToString() ?? "";
            label11.Text = row["UserName"]?.ToString();
            label12.Text = row["PassWord"]?.ToString() ?? "";
        }
        else
        {
            MessageBox.Show("NOT FOUND");
        }
    }


    private void UserControl1_Load(object sender, EventArgs e)
    {
        
    }

    private void textBox5_TextChanged(object sender, EventArgs e)
    {
    }

    private void button2_Click(object sender, EventArgs e)
    {
    }

    private void groupBox1_Enter(object sender, EventArgs e)
    {
       
    }

    private void groupBox2_Enter(object sender, EventArgs e)
    {
        
    }


}