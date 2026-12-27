namespace WinFormsApp1.PersonalInfo;
using System.Data;

using ContactsBusinessLayer;
using ContactsConsolApp;

public partial class PesonalINdo : Form
{
    public PesonalINdo()
    {
        InitializeComponent();
    }

    /// <summary>
    /// Required method for Designer support - do not modify
    /// the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PesonalINdo));
        groupBox1 = new System.Windows.Forms.GroupBox();
        button2 = new System.Windows.Forms.Button();
        button1 = new System.Windows.Forms.Button();
        textBox1 = new System.Windows.Forms.TextBox();
        comboBox1 = new System.Windows.Forms.ComboBox();
        label1 = new System.Windows.Forms.Label();
        groupBox2 = new System.Windows.Forms.GroupBox();
        label10 = new System.Windows.Forms.Label();
        label9 = new System.Windows.Forms.Label();
        label8 = new System.Windows.Forms.Label();
        label7 = new System.Windows.Forms.Label();
        label6 = new System.Windows.Forms.Label();
        label5 = new System.Windows.Forms.Label();
        label4 = new System.Windows.Forms.Label();
        label3 = new System.Windows.Forms.Label();
        label2 = new System.Windows.Forms.Label();
        textBox10 = new System.Windows.Forms.TextBox();
        textBox9 = new System.Windows.Forms.TextBox();
        textBox8 = new System.Windows.Forms.TextBox();
        textBox7 = new System.Windows.Forms.TextBox();
        textBox6 = new System.Windows.Forms.TextBox();
        textBox5 = new System.Windows.Forms.TextBox();
        textBox4 = new System.Windows.Forms.TextBox();
        textBox3 = new System.Windows.Forms.TextBox();
        textBox2 = new System.Windows.Forms.TextBox();
        groupBox1.SuspendLayout();
        groupBox2.SuspendLayout();
        SuspendLayout();
        // 
        // groupBox1
        // 
        groupBox1.Controls.Add(button2);
        groupBox1.Controls.Add(button1);
        groupBox1.Controls.Add(textBox1);
        groupBox1.Controls.Add(comboBox1);
        groupBox1.Controls.Add(label1);
        groupBox1.Location = new System.Drawing.Point(1, 3);
        groupBox1.Name = "groupBox1";
        groupBox1.Size = new System.Drawing.Size(719, 61);
        groupBox1.TabIndex = 0;
        groupBox1.TabStop = false;
        groupBox1.Text = "Filter By";
        // 
        // button2
        // 
        button2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
        button2.ForeColor = System.Drawing.Color.White;
        button2.Image = ((System.Drawing.Image)resources.GetObject("button2.Image"));
        button2.Location = new System.Drawing.Point(493, 15);
        button2.Name = "button2";
        button2.Size = new System.Drawing.Size(52, 40);
        button2.TabIndex = 4;
        button2.Text = " ";
        button2.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
        button2.UseVisualStyleBackColor = false;
        // 
        // button1
        // 
        button1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
        button1.ForeColor = System.Drawing.Color.White;
        button1.Image = ((System.Drawing.Image)resources.GetObject("button1.Image"));
        button1.Location = new System.Drawing.Point(422, 15);
        button1.Name = "button1";
        button1.Size = new System.Drawing.Size(48, 40);
        button1.TabIndex = 3;
        button1.Text = " ";
        button1.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
        button1.UseVisualStyleBackColor = false;
        button1.Click += button1_Click;
        // 
        // textBox1
        // 
        textBox1.Location = new System.Drawing.Point(219, 22);
        textBox1.Name = "textBox1";
        textBox1.Size = new System.Drawing.Size(157, 23);
        textBox1.TabIndex = 2;
        // 
        // comboBox1
        // 
        comboBox1.FormattingEnabled = true;
        comboBox1.Items.AddRange(new object[] { "PersoneId", "NationalNo", "FirstName", "SecondName", "ThirdName", "LastName", "Gender", "DateOfBirth", "Nationality", "Phone", "Email" });
        comboBox1.Location = new System.Drawing.Point(75, 22);
        comboBox1.Name = "comboBox1";
        comboBox1.Size = new System.Drawing.Size(124, 23);
        comboBox1.TabIndex = 1;
        // 
        // label1
        // 
        label1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)0));
        label1.Location = new System.Drawing.Point(12, 26);
        label1.Name = "label1";
        label1.Size = new System.Drawing.Size(84, 29);
        label1.TabIndex = 0;
        label1.Text = "filter By:";
        // 
        // groupBox2
        // 
        groupBox2.Controls.Add(label10);
        groupBox2.Controls.Add(label9);
        groupBox2.Controls.Add(label8);
        groupBox2.Controls.Add(label7);
        groupBox2.Controls.Add(label6);
        groupBox2.Controls.Add(label5);
        groupBox2.Controls.Add(label4);
        groupBox2.Controls.Add(label3);
        groupBox2.Controls.Add(label2);
        groupBox2.Controls.Add(textBox10);
        groupBox2.Controls.Add(textBox9);
        groupBox2.Controls.Add(textBox8);
        groupBox2.Controls.Add(textBox7);
        groupBox2.Controls.Add(textBox6);
        groupBox2.Controls.Add(textBox5);
        groupBox2.Controls.Add(textBox4);
        groupBox2.Controls.Add(textBox3);
        groupBox2.Controls.Add(textBox2);
        groupBox2.Location = new System.Drawing.Point(12, 64);
        groupBox2.Name = "groupBox2";
        groupBox2.Size = new System.Drawing.Size(719, 235);
        groupBox2.TabIndex = 5;
        groupBox2.TabStop = false;
        groupBox2.Text = "Personal Information";
        // 
        // label10
        // 
        label10.Font = new System.Drawing.Font("Microsoft YaHei Light", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)0));
        label10.Location = new System.Drawing.Point(385, 124);
        label10.Name = "label10";
        label10.Size = new System.Drawing.Size(70, 19);
        label10.TabIndex = 17;
        label10.Text = "[????]";
        // 
        // label9
        // 
        label9.Font = new System.Drawing.Font("Microsoft YaHei Light", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)0));
        label9.Location = new System.Drawing.Point(386, 96);
        label9.Name = "label9";
        label9.Size = new System.Drawing.Size(70, 19);
        label9.TabIndex = 16;
        label9.Text = "[????]";
        // 
        // label8
        // 
        label8.Font = new System.Drawing.Font("Microsoft YaHei Light", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)0));
        label8.Location = new System.Drawing.Point(435, 65);
        label8.Name = "label8";
        label8.Size = new System.Drawing.Size(70, 19);
        label8.TabIndex = 15;
        label8.Text = "[????]";
        // 
        // label7
        // 
        label7.Font = new System.Drawing.Font("Microsoft YaHei Light", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)0));
        label7.Location = new System.Drawing.Point(59, 177);
        label7.Name = "label7";
        label7.Size = new System.Drawing.Size(70, 19);
        label7.TabIndex = 14;
        label7.Text = "[????]";
        // 
        // label6
        // 
        label6.Font = new System.Drawing.Font("Microsoft YaHei Light", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)0));
        label6.Location = new System.Drawing.Point(51, 151);
        label6.Name = "label6";
        label6.Size = new System.Drawing.Size(70, 19);
        label6.TabIndex = 13;
        label6.Text = "[????]";
        // 
        // label5
        // 
        label5.Font = new System.Drawing.Font("Microsoft YaHei Light", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)0));
        label5.Location = new System.Drawing.Point(64, 122);
        label5.Name = "label5";
        label5.Size = new System.Drawing.Size(70, 19);
        label5.TabIndex = 12;
        label5.Text = "[????]";
        // 
        // label4
        // 
        label4.Font = new System.Drawing.Font("Microsoft YaHei Light", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)0));
        label4.Location = new System.Drawing.Point(91, 94);
        label4.Name = "label4";
        label4.Size = new System.Drawing.Size(70, 19);
        label4.TabIndex = 11;
        label4.Text = "[????]";
        // 
        // label3
        // 
        label3.Font = new System.Drawing.Font("Microsoft YaHei Light", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)0));
        label3.Location = new System.Drawing.Point(64, 63);
        label3.Name = "label3";
        label3.Size = new System.Drawing.Size(70, 19);
        label3.TabIndex = 10;
        label3.Text = "[????]";
        // 
        // label2
        // 
        label2.Font = new System.Drawing.Font("Microsoft YaHei Light", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)0));
        label2.Location = new System.Drawing.Point(79, 35);
        label2.Name = "label2";
        label2.Size = new System.Drawing.Size(70, 19);
        label2.TabIndex = 9;
        label2.Text = "[????]";
        // 
        // textBox10
        // 
        textBox10.BorderStyle = System.Windows.Forms.BorderStyle.None;
        textBox10.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)0));
        textBox10.Location = new System.Drawing.Point(331, 123);
        textBox10.Name = "textBox10";
        textBox10.Size = new System.Drawing.Size(79, 18);
        textBox10.TabIndex = 8;
        textBox10.Text = "Contry:";
        // 
        // textBox9
        // 
        textBox9.BorderStyle = System.Windows.Forms.BorderStyle.None;
        textBox9.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)0));
        textBox9.Location = new System.Drawing.Point(332, 95);
        textBox9.Name = "textBox9";
        textBox9.Size = new System.Drawing.Size(79, 18);
        textBox9.TabIndex = 7;
        textBox9.Text = "Phone:";
        // 
        // textBox8
        // 
        textBox8.BorderStyle = System.Windows.Forms.BorderStyle.None;
        textBox8.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)0));
        textBox8.Location = new System.Drawing.Point(333, 64);
        textBox8.Name = "textBox8";
        textBox8.Size = new System.Drawing.Size(96, 18);
        textBox8.TabIndex = 6;
        textBox8.Text = "Date Of Birth:";
        // 
        // textBox7
        // 
        textBox7.BorderStyle = System.Windows.Forms.BorderStyle.None;
        textBox7.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)0));
        textBox7.Location = new System.Drawing.Point(4, 176);
        textBox7.Name = "textBox7";
        textBox7.Size = new System.Drawing.Size(79, 18);
        textBox7.TabIndex = 5;
        textBox7.Text = "Adress:";
        // 
        // textBox6
        // 
        textBox6.BorderStyle = System.Windows.Forms.BorderStyle.None;
        textBox6.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)0));
        textBox6.Location = new System.Drawing.Point(6, 150);
        textBox6.Name = "textBox6";
        textBox6.Size = new System.Drawing.Size(79, 18);
        textBox6.TabIndex = 4;
        textBox6.Text = "Email:";
        // 
        // textBox5
        // 
        textBox5.BorderStyle = System.Windows.Forms.BorderStyle.None;
        textBox5.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)0));
        textBox5.Location = new System.Drawing.Point(5, 121);
        textBox5.Name = "textBox5";
        textBox5.Size = new System.Drawing.Size(79, 18);
        textBox5.TabIndex = 3;
        textBox5.Text = "Gendor:";
        textBox5.TextChanged += textBox5_TextChanged;
        // 
        // textBox4
        // 
        textBox4.BorderStyle = System.Windows.Forms.BorderStyle.None;
        textBox4.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)0));
        textBox4.Location = new System.Drawing.Point(6, 93);
        textBox4.Name = "textBox4";
        textBox4.Size = new System.Drawing.Size(79, 18);
        textBox4.TabIndex = 2;
        textBox4.Text = "National No:";
        // 
        // textBox3
        // 
        textBox3.BorderStyle = System.Windows.Forms.BorderStyle.None;
        textBox3.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)0));
        textBox3.Location = new System.Drawing.Point(10, 64);
        textBox3.Name = "textBox3";
        textBox3.Size = new System.Drawing.Size(74, 18);
        textBox3.TabIndex = 1;
        textBox3.Text = "Name:";
        // 
        // textBox2
        // 
        textBox2.BorderStyle = System.Windows.Forms.BorderStyle.None;
        textBox2.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)0));
        textBox2.Location = new System.Drawing.Point(10, 33);
        textBox2.Name = "textBox2";
        textBox2.Size = new System.Drawing.Size(74, 18);
        textBox2.TabIndex = 0;
        textBox2.Text = "Peson ID:";
        // 
        // PesonalINdo
        // 
        AutoValidate = System.Windows.Forms.AutoValidate.Disable;
        BackColor = System.Drawing.Color.White;
        ClientSize = new System.Drawing.Size(720, 301);
        Controls.Add(groupBox2);
        Controls.Add(groupBox1);
        FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
        StartPosition = System.Windows.Forms.FormStartPosition.Manual;
        Load += PesonalINdo_Load;
        groupBox1.ResumeLayout(false);
        groupBox1.PerformLayout();
        groupBox2.ResumeLayout(false);
        groupBox2.PerformLayout();
        ResumeLayout(false);
    }

    private System.Windows.Forms.Label label9;
    private System.Windows.Forms.Label label10;

    private System.Windows.Forms.Label label3;
    private System.Windows.Forms.Label label4;
    private System.Windows.Forms.Label label5;
    private System.Windows.Forms.Label label6;
    private System.Windows.Forms.Label label7;
    private System.Windows.Forms.Label label8;

    private System.Windows.Forms.Label label2;

    private System.Windows.Forms.TextBox textBox9;
    private System.Windows.Forms.TextBox textBox10;

    private System.Windows.Forms.TextBox textBox8;

    private System.Windows.Forms.TextBox textBox6;
    private System.Windows.Forms.TextBox textBox7;

    private System.Windows.Forms.TextBox textBox5;

    private System.Windows.Forms.TextBox textBox4;

    private System.Windows.Forms.TextBox textBox3;

    private System.Windows.Forms.TextBox textBox2;

    private System.Windows.Forms.GroupBox groupBox2;

    private System.Windows.Forms.Button button2;

    private System.Windows.Forms.Button button1;

    private System.Windows.Forms.TextBox textBox1;

    private System.Windows.Forms.ComboBox comboBox1;

    private System.Windows.Forms.Label label1;

    private System.Windows.Forms.GroupBox groupBox1;
    
    DataTable dt;

public void _RefreshContactsList()
{
    dt = clsContact.GetAllContacts();
}

private int PersoneId;
private void FilterData()
{
    if (dt == null)
    {
        MessageBox.Show("NOT FOUNDE ANY DATA");
        return;
    }

    if (comboBox1.SelectedItem == null || string.IsNullOrWhiteSpace(textBox1.Text))
        return;

    string ColumnName = comboBox1.SelectedItem.ToString().Trim();
    string TextBoxString = textBox1.Text.Trim();
    string filterExpression = "";
    
    if (!dt.Columns.Contains(ColumnName))
    {
        MessageBox.Show("NOT FOUNDE");
        return;
    }

    // فحص نوع البيانات (هل هو رقمي أم لا)
    Type colType = dt.Columns[ColumnName].DataType;
    bool isNumeric = (colType == typeof(int) || colType == typeof(Int16) || colType == typeof(Int64) || colType == typeof(long));

    if (isNumeric)
    {
        if (int.TryParse(TextBoxString, out int id))
        {
            filterExpression = $"[{ColumnName}] = {id}";
        }
        else
        {
            MessageBox.Show("NOT FOUNDE");
            return;
        }
    }
    else
    {
        string safeText = TextBoxString.Replace("'", "''");
        filterExpression = $"[{ColumnName}] LIKE '{safeText}%'";
    }


    DataRow[] Result = dt.Select(filterExpression);

    if (Result.Length > 0)
    {
        DataRow row = Result[0];
        
  
        label2.Text = row["PersoneID"]?.ToString() ?? "";
        label3.Text = row["FistName"]?.ToString() ?? ""; 
        label4.Text = row["NationalNo"]?.ToString() ?? "";
        label5.Text = row["Gender"]?.ToString() ?? "";    
        label6.Text = row["Email"]?.ToString() ?? "";
        label7.Text = row["Nationality"]?.ToString() ?? "";
        label8.Text = row["Phone"]?.ToString() ?? "";
        label9.Text = row["LastName"]?.ToString() ?? ""; 
    }
    else
    {
        MessageBox.Show("NOT FOUNDE");
    }
    PersoneId=int.Parse(label2.Text);
}

private void button1_Click(object sender, EventArgs e)
{
    FilterData();
}

private void PesonalINdo_Load(object sender, EventArgs e)
{
    _RefreshContactsList(); 
}

private void textBox5_TextChanged(object sender, EventArgs e)
{
    throw new System.NotImplementedException();
}
}