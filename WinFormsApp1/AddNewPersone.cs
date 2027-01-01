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
        if (pictureBox1.ImageLocation != null) return;
     
        if (radioButton1.Checked)
        {
            pictureBox1.Image = Properties.Resources.Male_48;
        }
        else if (radioButton2.Checked)
        {
            pictureBox1.Image = Properties.Resources.Female_48;
        }
    }

    private void _LoadData()
    {

        _Contact=clsContact.Find(PersoneId);
        if (_Contact == null)
        {
            MessageBox.Show("No Persone with this ID "+PersoneId);
            this.Close();
            return;
        }
        BoxNational.Text = _Contact.NationalNo;
        BoxFirstname.Text = _Contact.FirstName;
        BoxSecond.Text = _Contact.SecondName;
        BoxThird.Text = _Contact.ThirdName;
        BoxLast.Text = _Contact.LastName;
        BoxEmail.Text = _Contact.Email;
        BoxPhone.Text = _Contact.Phone;

        if (_Contact.Gender == "Male")
        
            radioButton1.Checked=true;
        
        else 
        {radioButton2.Checked=true;}

        if (_Contact.ContryInfo != null)
        {
            BoxContry.SelectedIndex=BoxContry.FindString(_Contact.ContryInfo.ContryName);
        }
        if (!string.IsNullOrEmpty(_Contact.ImagePath))
        {
            pictureBox1.ImageLocation=_Contact.ImagePath;
            linkLabelRemove.Visible=!string.IsNullOrEmpty(_Contact.ImagePath);
        }
    }
    private void AddNewPersone_Load(object sender, EventArgs e)
    {
        _FillCountriesInComboBox();
        radioButton1.Checked = true;
        SelectImage();

        if (Mode == enMode.AddNew)
        {
            _Contact=new clsContact();
        }
        else
        {
            _LoadData();
        }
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
        if (_Contact != null && BoxNational.Text.Trim() == _Contact.NationalNo)
        {
            errorProvider1.Clear();
            return;
        }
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

    private bool _HandelePersoneImage()
    {
        if (_Contact.ImagePath != pictureBox1.ImageLocation)
        {
            if (!string.IsNullOrEmpty(_Contact.ImagePath))
            {
                try
                {
                File.Delete(_Contact.ImagePath);
                }
                catch (Exception e)
                {
                    Console.WriteLine(e);
                    throw;
                }
            }
        

        if (pictureBox1.ImageLocation != null)
        {
            string sourceImagFile = pictureBox1.ImageLocation;
            if (clsUtil.CopyImageToProjectImageFolder(ref sourceImagFile))
            {
                pictureBox1.ImageLocation = sourceImagFile;
                return true;
            }

            return false;
        }
    }

        return true;
    }
    
    private void ButSave_Click(object sender, EventArgs e)
    {
        if (!_HandelePersoneImage()) return;
        _Contact.NationalNo = BoxNational.Text;
        _Contact.FirstName = BoxFirstname.Text;
        _Contact.SecondName = BoxSecond.Text;
        _Contact.ThirdName = BoxThird.Text;
        _Contact.LastName = BoxLast.Text;
        if (radioButton1.Checked)
        {
            _Contact.Gender = "Male";
        }
        else if(radioButton2.Checked)
        {
            _Contact.Gender = "Female";
        }

        _Contact.DateOfBirth = new DateTime(1977, 11, 6, 10, 30, 0);
        clsContry country = clsContry.Find(BoxContry.Text);
        if (country != null)
        {
            _Contact.Nationality = country.ID;
        }
        _Contact.Email = BoxEmail.Text;
        _Contact.Phone = BoxPhone.Text;
        _Contact.ImagePath = pictureBox1.ImageLocation ?? "";
          
        if (_Contact.Save())
        {

            MessageBox.Show("Persone Added Successfully!");
            Mode = enMode.update;
        }
    }

    private void SetImage()
    {
        openFileDialog1.Filter="Image Files|*.jpg;*.jpeg;*.png";
        if (openFileDialog1.ShowDialog() == DialogResult.OK)
        {
            pictureBox1.Load(openFileDialog1.FileName);
            linkLabelRemove.Visible = true;
        }
    }
    private void label16_Click(object sender, EventArgs e)
    {
        SetImage();
    }

    private void pictureBox1_Click(object sender, EventArgs e)
    {
        SetImage();
    }

    private void linkLabelRemove_Click(object sender, EventArgs e)
    {
        pictureBox1.ImageLocation = null;
        SelectImage();
        linkLabelRemove.Visible = false;
    }
}