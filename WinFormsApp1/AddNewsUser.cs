using WinFormsApp1.PersonalInfo;
using ContactsBusinessLayer;

namespace WinFormsApp1;
using ContactsBusinessLayer;
public partial class AddNewsUser : Form
{
    public AddNewsUser()
    {
        InitializeComponent();
    }

    private void AddNewsUser_Load(object sender, EventArgs e)
    {
        PesonalINdo uc = new PesonalINdo
        {
            TopLevel = false,
            FormBorderStyle = FormBorderStyle.None,
            Dock = DockStyle.Fill
        };

        tabPage1.Controls.Add(uc);
        uc.Show();
    }

    private void tabPage1_Click(object sender, EventArgs e)
    {

    }

    private void button3_Click(object sender, EventArgs e)
    {
        tabControl1.SelectedIndex = 1;
    }




    private void button4_Click_1(object sender, EventArgs e)
    {
        if (textBox3.Text.ToString() != textBox4.Text.ToString())
        {
            errorProvider1.SetError(textBox4, "not the same password");
        }
        else
        {


            clsUsers User1 = new clsUsers();

            User1.username = textBox2.Text.ToString();
            User1.password = textBox3.Text.ToString();



            if (User1.Save())
            {

                MessageBox.Show("has been saved successfully");
            }
        }

    }
}