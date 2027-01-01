namespace WinFormsApp1.PersonalInfo;

public partial class frmShowPersonInfo : Form
{
    public frmShowPersonInfo()
    {
        InitializeComponent();
    }

    public frmShowPersonInfo(int Id)
    {
        InitializeComponent();
        userControl11.LoadPersonInfo(Id);
    }

    private void frmShowPersonInfo_Load(object sender, EventArgs e)
    {
        
        
    }

    private void userControl11_Load(object sender, EventArgs e)
    {
        
    }

    private void button1_Click(object sender, EventArgs e)
    {
        this.Close();
    }
}