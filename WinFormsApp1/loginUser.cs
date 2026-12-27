using System.ComponentModel;
using ContactsBusinessLayer;

namespace WinFormsApp1;

public partial class loginUser : Form
{
    public loginUser()
    {
        InitializeComponent();
    }

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string Username
    {
        get => textBox1.Text;
        set => textBox1.Text = value;
    }

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string Password
    {
        get => textBox2.Text;
        set => textBox2.Text = value;
    }

    private void loginUser_Load(object sender, EventArgs e)
    {
        throw new NotImplementedException();
    }

    public void PutSaveinfoInLofinScreen()
    {
        var save = new RemaberMe();
        var Frm = new loginUser();
        save.InputFromFile(Frm);
        Frm.ShowDialog();
    }

    private void button1_Click(object sender, EventArgs e)
    {
        var User1 = clsUsers.FindUser(textBox1.Text, textBox2.Text);

        if (User1 != null)
        {
            var save = new RemaberMe();
            if (checkBox1.Checked)
                save.SaveInFile(this);
            else if (!checkBox1.Checked) save.SaveFileEmptay(this);

            var Frm = new Form1();
            Frm.ShowDialog();
            Hide();
            Close();
        }
        else
        {
            MessageBox.Show("User [" + textBox1.Text + "] Not found!");
        }
    }


}