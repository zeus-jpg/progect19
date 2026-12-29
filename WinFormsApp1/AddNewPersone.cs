namespace WinFormsApp1;
using System.Data;
using ContactsBusinessLayer;
using ContactsDataAccessLayer;


public partial class AddNewPersone : Form
{
    public enum enMode
    {
        AddNew = 0,
        update = 1
    };

    private enMode Mode;
    private int PersoneId=-1;
    private clsContact _Contact;
    public AddNewPersone()
    {
        InitializeComponent();
        Mode = enMode.AddNew;
    }
    public AddNewPersone(int Persone)
    {
        InitializeComponent();
        Mode = enMode.update;
        PersoneId = Persone;
    }

    private void SelectImage()
    {
     
        if (radioButton1.Checked)
        {
            pictureBox1.Image = Properties.Resources.Male_48;
        }
        else if (radioButton2.Checked)
        {
            pictureBox1.Image = Properties.Resources.Female_48;
        }
    }
    private void AddNewPersone_Load(object sender, EventArgs e)
    {
        _FillCountriesInComboBox();
        radioButton1.Checked = true;
        SelectImage();
    }

    private void radioButton1_CheckedChanged(object sender, EventArgs e)
    {
        SelectImage();
    }

    private void radioButton2_CheckedChanged(object sender, EventArgs e)
    {
        SelectImage();
    }

    private void textBox5_TextChanged(object sender, EventArgs e)
    {
        clsContact Contact1 = clsContact.FindByNationl(BoxNational.Text);

        if (Contact1 != null)
        {
            errorProvider1.SetError(BoxNational, "National Number is used for another person!");
        }
        else 
        {
            errorProvider1.Clear();
        }
    }

    private void button3_Click(object sender, EventArgs e)
    {
        this.Close();
    }
    private void _FillCountriesInComboBox()
    {
        DataTable dtCountries = clsContry.GetAllContacts();

        
        foreach (DataRow  row in dtCountries.Rows)
        {
            BoxContry.Items.Add(row["ContryName"]);
        }
    }
    private void ButSave_Click(object sender, EventArgs e)
    {
        clsContact Contact1 = new clsContact();
        Contact1.NationalNo = BoxNational.Text;
        Contact1.FirstName = BoxFirstname.Text;
        Contact1.SecondName = BoxSecond.Text;
        Contact1.ThirdName = BoxThird.Text;
        Contact1.LastName = BoxLast.Text;
        if (radioButton1.Checked)
        {
            Contact1.Gender = "Male";
        }
        else if(radioButton2.Checked)
        {
            Contact1.Gender = "Female";
        }

        Contact1.DateOfBirth = new DateTime(1977, 11, 6, 10, 30, 0);
        clsContry country = clsContry.Find(BoxContry.Text);
        if (country != null)
        {
            Contact1.Nationality = country.ID;
        }
        Contact1.Email = BoxEmail.Text;
        Contact1.Phone = BoxPhone.Text;
 
          
        if (Contact1.Save())
        {

            MessageBox.Show("Persone Added Successfully!");
        }
    }
}