using System.ComponentModel;

namespace WinFormsApp1;
using System;
using System.Data;
using ContactsBusinessLayer;

public partial class MangeUsers : Form
{
    DataTable dt;
    private string _selectedPersonId = "";
    private string _selectedUserId = "";
    public MangeUsers()
    {
        InitializeComponent();
    }

    private void _RefreshContactsList()
    {
        
        dt = clsUsers.GetAllContacts();
        dataGridView1.DataSource = dt;
        if (dataGridView1.Columns.Contains("PassWord"))
        {
            dataGridView1.Columns["PassWord"].Visible = false;
        }
       
    }
    
    private void AddNewUser_Load(object sender, EventArgs e)
    {
        _RefreshContactsList();
    }

    private void pictureBox2_Click(object sender, EventArgs e)
    {
        Form f = new AddNewsUser();
        f.ShowDialog();
    }

    private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
    {
        throw new System.NotImplementedException();
    }
    private void FilterData()
    {
        if (dt == null || comboBox1.SelectedItem == null)
            return;

        string ColumName = comboBox1.SelectedItem.ToString();
        string TextBoxString = textBox1.Text.Trim();

        if (string.IsNullOrEmpty(TextBoxString) || string.IsNullOrEmpty(ColumName) || !dt.Columns.Contains(ColumName))
        {
            dt.DefaultView.RowFilter = string.Empty;
            return;
        }

        Type columnType = dt.Columns[ColumName].DataType;

        if (columnType == typeof(int) || columnType == typeof(long) || columnType == typeof(short))
        {
            if (int.TryParse(TextBoxString, out int id))
                dt.DefaultView.RowFilter = $"{ColumName} = {id}";
            else
                dt.DefaultView.RowFilter = $"{ColumName} = 0";
        }
        else
        {
            dt.DefaultView.RowFilter = $"{ColumName} LIKE '%{TextBoxString.Replace("'", "''")}%'";
        }
    }

    private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
    {
        FilterData();
        
    }

    private void textBox1_TextChanged(object sender, EventArgs e)
    {
        FilterData();
    }
    
    private void dataGridView1_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
    {
        if (e.Button != MouseButtons.Left || e.RowIndex < 0)
        {
            var cellValue = dataGridView1.Rows[e.RowIndex].Cells["PersoneID"].Value;
            _selectedPersonId = cellValue?.ToString();
            contextMenuStrip1.Show(Cursor.Position);
            
            var cellUserIdValue = dataGridView1.Rows[e.RowIndex].Cells["UserID"].Value;
            _selectedUserId = cellUserIdValue?.ToString();
            contextMenuStrip1.Show(Cursor.Position);

        }


    }

    private void showDetailsToolStripMenuItem_Click(object sender, EventArgs e)
    {
        UserControl1 User1 = new UserControl1();
        User1.Dock = DockStyle.Fill;
        Form frm = new Form();
        frm.Text = "User Details";
        frm.StartPosition = FormStartPosition.CenterParent;
        frm.ClientSize = User1.Size;
        frm.Controls.Add(User1);
        User1.FilterData(_selectedPersonId);
        User1.FilterDataUsers(_selectedUserId);
        frm.ShowDialog(this);
    }

    private void contextMenuStrip1_Opening(object sender, CancelEventArgs e)
    {
        throw new System.NotImplementedException();
    }
}