using System;
using System.Data;
using ContactsBusinessLayer;
using System.Windows.Forms;

namespace WinFormsApp1;

public partial class UserControl1 : UserControl
{
    public UserControl1()
    {
        InitializeComponent();
    }

    DataTable dt;
    DataTable dtUser;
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
        _RefreshContactsList();
    }

    private void textBox5_TextChanged(object sender, EventArgs e)
    {
    }

    private void button2_Click(object sender, EventArgs e)
    {
        throw new System.NotImplementedException();
    }

    private void groupBox1_Enter(object sender, EventArgs e)
    {
        throw new System.NotImplementedException();
    }
}