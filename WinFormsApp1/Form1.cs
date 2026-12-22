namespace WinFormsApp1;

public partial class Form1 : Form
{
    public Form1()
    {
   
        InitializeComponent();
        panel1.Visible = false;
    }

    public void ForumManagePeoPle()
    {
        ForumManagePeoPle f1 = new ForumManagePeoPle();
        f1.ShowDialog(this);
    }
    private void label1_Click(object sender, EventArgs e)
    {
        
    }

    private void pictureBox1_Click(object sender, EventArgs e)
    {
        
    }

    private void pictureBox2_Click(object sender, EventArgs e)
    {
        ForumManagePeoPle();
    }

    private void label2_Click(object sender, EventArgs e)
    {
        ForumManagePeoPle();
    }

    private void label3_Click(object sender, EventArgs e)
    {
        panel1.Visible = !panel1.Visible;
    }

    private void button2_Click(object sender, EventArgs e)
    {
        this.Hide();
        
        loginUser f1 = new loginUser();
        f1.PutSaveinfoInLofinScreen();
        
        
        this.Close();
    }

    private void button1_Click(object sender, EventArgs e)
    {
        MangeUsers f1 = new MangeUsers();
        f1.ShowDialog(this);
    }
}