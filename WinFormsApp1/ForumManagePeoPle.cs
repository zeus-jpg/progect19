using System.Data;
using WinFormsApp1.PersonalInfo;

namespace WinFormsApp1;
using ContactsBusinessLayer;
using ContactsConsolApp;

public partial class ForumManagePeoPle : Form
{
     DataTable dt;
    public ForumManagePeoPle()
    {
        InitializeComponent();
    }

    private void _RefreshContactsList()
    {
        dt = clsContact.GetAllContacts();
        
        dataGridView1.DataSource = dt;
    }

    private void ForumManagePeoPle_Load(object sender, EventArgs e)
    {
        _RefreshContactsList();
        comboBox1.SelectedIndex = 1; 
    
    }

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
    private void textBox1_TextChanged(object sender, EventArgs e)
    {
        FilterData();
    }

    private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
    {
        FilterData();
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

    private void pictureBox2_Click(object sender, EventArgs e)
    {
        AddNewPersone Fm3=new AddNewPersone();
        Fm3.ShowDialog();
    }


    private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
    {
        throw new System.NotImplementedException();
    }

    private void showDetailsToolStripMenuItem_Click(object sender, EventArgs e)
    {
        int PersoneId = (int)dataGridView1.CurrentRow.Cells[0].Value;
        frmShowPersonInfo frm = new frmShowPersonInfo(PersoneId);
        frm.ShowDialog();
    }

    private void addNewPersonToolStripMenuItem_Click(object sender, EventArgs e)
    {
        AddNewPersone frm = new AddNewPersone();
        frm.ShowDialog();
        _RefreshContactsList();
    }

    private void editToolStripMenuItem_Click(object sender, EventArgs e)
    {
        int personeId = (int)dataGridView1.CurrentRow.Cells[0].Value;
        AddNewPersone frm = new AddNewPersone(personeId);
        frm.ShowDialog();
        _RefreshContactsList();
    }
}