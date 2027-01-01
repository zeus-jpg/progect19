using System.ComponentModel;

namespace WinFormsApp1;

partial class AddNewPersone
{
    /// <summary>
    /// Required designer variable.
    /// </summary>
    private IContainer components = null;

    /// <summary>
    /// Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }

        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    /// Required method for Designer support - do not modify
    /// the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AddNewPersone));
        label1 = new System.Windows.Forms.Label();
        label2 = new System.Windows.Forms.Label();
        label3 = new System.Windows.Forms.Label();
        label4 = new System.Windows.Forms.Label();
        label5 = new System.Windows.Forms.Label();
        BoxFirstname = new System.Windows.Forms.TextBox();
        label6 = new System.Windows.Forms.Label();
        label7 = new System.Windows.Forms.Label();
        BoxSecond = new System.Windows.Forms.TextBox();
        label8 = new System.Windows.Forms.Label();
        BoxThird = new System.Windows.Forms.TextBox();
        label9 = new System.Windows.Forms.Label();
        BoxLast = new System.Windows.Forms.TextBox();
        BoxNational = new System.Windows.Forms.TextBox();
        label10 = new System.Windows.Forms.Label();
        dateTimePicker1 = new System.Windows.Forms.DateTimePicker();
        label11 = new System.Windows.Forms.Label();
        radioButton1 = new System.Windows.Forms.RadioButton();
        radioButton2 = new System.Windows.Forms.RadioButton();
        BoxEmail = new System.Windows.Forms.TextBox();
        label12 = new System.Windows.Forms.Label();
        BoxPhone = new System.Windows.Forms.TextBox();
        label13 = new System.Windows.Forms.Label();
        label14 = new System.Windows.Forms.Label();
        BixAdress = new System.Windows.Forms.TextBox();
        label15 = new System.Windows.Forms.Label();
        pictureBox1 = new System.Windows.Forms.PictureBox();
        label16 = new System.Windows.Forms.Label();
        ButSave = new System.Windows.Forms.Button();
        ButClose = new System.Windows.Forms.Button();
        errorProvider1 = new System.Windows.Forms.ErrorProvider(components);
        colorDialog1 = new System.Windows.Forms.ColorDialog();
        BoxContry = new System.Windows.Forms.ComboBox();
        openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
        linkLabelRemove = new System.Windows.Forms.Label();
        ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
        ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
        SuspendLayout();
        // 
        // label1
        // 
        label1.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)0));
        label1.ForeColor = System.Drawing.Color.Red;
        label1.Location = new System.Drawing.Point(330, 49);
        label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
        label1.Name = "label1";
        label1.Size = new System.Drawing.Size(260, 69);
        label1.TabIndex = 0;
        label1.Text = "Add New Persone";
        // 
        // label2
        // 
        label2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)0));
        label2.Location = new System.Drawing.Point(17, 154);
        label2.Name = "label2";
        label2.Size = new System.Drawing.Size(88, 42);
        label2.TabIndex = 1;
        // 
        // label3
        // 
        label3.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)0));
        label3.Location = new System.Drawing.Point(170, 146);
        label3.Name = "label3";
        label3.Size = new System.Drawing.Size(88, 42);
        label3.TabIndex = 2;
        // 
        // label4
        // 
        label4.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)0));
        label4.Location = new System.Drawing.Point(17, 156);
        label4.Name = "label4";
        label4.Size = new System.Drawing.Size(66, 17);
        label4.TabIndex = 3;
        label4.Text = "Name:";
        // 
        // label5
        // 
        label5.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)0));
        label5.Location = new System.Drawing.Point(14, 184);
        label5.Name = "label5";
        label5.Size = new System.Drawing.Size(88, 22);
        label5.TabIndex = 4;
        label5.Text = "National:";
        // 
        // BoxFirstname
        // 
        BoxFirstname.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)0));
        BoxFirstname.Location = new System.Drawing.Point(170, 150);
        BoxFirstname.Margin = new System.Windows.Forms.Padding(2);
        BoxFirstname.Name = "BoxFirstname";
        BoxFirstname.Size = new System.Drawing.Size(137, 23);
        BoxFirstname.TabIndex = 5;
        // 
        // label6
        // 
        label6.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)0));
        label6.Location = new System.Drawing.Point(214, 118);
        label6.Name = "label6";
        label6.Size = new System.Drawing.Size(86, 31);
        label6.TabIndex = 6;
        label6.Text = "FirstName";
        // 
        // label7
        // 
        label7.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)0));
        label7.Location = new System.Drawing.Point(373, 118);
        label7.Name = "label7";
        label7.Size = new System.Drawing.Size(63, 23);
        label7.TabIndex = 8;
        label7.Text = "Second";
        // 
        // BoxSecond
        // 
        BoxSecond.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)0));
        BoxSecond.Location = new System.Drawing.Point(330, 150);
        BoxSecond.Margin = new System.Windows.Forms.Padding(2);
        BoxSecond.Name = "BoxSecond";
        BoxSecond.Size = new System.Drawing.Size(137, 23);
        BoxSecond.TabIndex = 7;
        // 
        // label8
        // 
        label8.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)0));
        label8.Location = new System.Drawing.Point(533, 118);
        label8.Name = "label8";
        label8.Size = new System.Drawing.Size(63, 31);
        label8.TabIndex = 10;
        label8.Text = "third";
        // 
        // BoxThird
        // 
        BoxThird.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)0));
        BoxThird.Location = new System.Drawing.Point(493, 150);
        BoxThird.Margin = new System.Windows.Forms.Padding(2);
        BoxThird.Name = "BoxThird";
        BoxThird.Size = new System.Drawing.Size(137, 23);
        BoxThird.TabIndex = 9;
        // 
        // label9
        // 
        label9.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)0));
        label9.Location = new System.Drawing.Point(694, 118);
        label9.Name = "label9";
        label9.Size = new System.Drawing.Size(63, 23);
        label9.TabIndex = 12;
        label9.Text = "Last";
        // 
        // BoxLast
        // 
        BoxLast.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)0));
        BoxLast.Location = new System.Drawing.Point(649, 150);
        BoxLast.Margin = new System.Windows.Forms.Padding(2);
        BoxLast.Name = "BoxLast";
        BoxLast.Size = new System.Drawing.Size(137, 23);
        BoxLast.TabIndex = 11;
        // 
        // BoxNational
        // 
        BoxNational.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)0));
        BoxNational.Location = new System.Drawing.Point(170, 180);
        BoxNational.Margin = new System.Windows.Forms.Padding(2);
        BoxNational.Name = "BoxNational";
        BoxNational.Size = new System.Drawing.Size(137, 23);
        BoxNational.TabIndex = 13;
        BoxNational.TextChanged += textBox5_TextChanged;
        // 
        // label10
        // 
        label10.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)0));
        label10.Location = new System.Drawing.Point(336, 186);
        label10.Name = "label10";
        label10.Size = new System.Drawing.Size(59, 26);
        label10.TabIndex = 14;
        label10.Text = "Date:";
        // 
        // dateTimePicker1
        // 
        dateTimePicker1.CalendarFont = new System.Drawing.Font("Segoe UI Light", 5.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)0));
        dateTimePicker1.Location = new System.Drawing.Point(417, 182);
        dateTimePicker1.Margin = new System.Windows.Forms.Padding(2);
        dateTimePicker1.Name = "dateTimePicker1";
        dateTimePicker1.Size = new System.Drawing.Size(275, 29);
        dateTimePicker1.TabIndex = 15;
        // 
        // label11
        // 
        label11.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)0));
        label11.Location = new System.Drawing.Point(12, 224);
        label11.Name = "label11";
        label11.Size = new System.Drawing.Size(62, 19);
        label11.TabIndex = 16;
        label11.Text = "Gender:";
        // 
        // radioButton1
        // 
        radioButton1.Font = new System.Drawing.Font("Segoe UI", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)0));
        radioButton1.Location = new System.Drawing.Point(170, 212);
        radioButton1.Margin = new System.Windows.Forms.Padding(2);
        radioButton1.Name = "radioButton1";
        radioButton1.Size = new System.Drawing.Size(57, 34);
        radioButton1.TabIndex = 17;
        radioButton1.TabStop = true;
        radioButton1.Text = "Male";
        radioButton1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
        radioButton1.UseVisualStyleBackColor = true;
        radioButton1.CheckedChanged += radioButton1_CheckedChanged;
        // 
        // radioButton2
        // 
        radioButton2.Font = new System.Drawing.Font("Segoe UI", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)0));
        radioButton2.Location = new System.Drawing.Point(231, 218);
        radioButton2.Margin = new System.Windows.Forms.Padding(2);
        radioButton2.Name = "radioButton2";
        radioButton2.Size = new System.Drawing.Size(58, 22);
        radioButton2.TabIndex = 18;
        radioButton2.TabStop = true;
        radioButton2.Text = "female";
        radioButton2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
        radioButton2.UseVisualStyleBackColor = true;
        radioButton2.CheckedChanged += radioButton2_CheckedChanged;
        // 
        // BoxEmail
        // 
        BoxEmail.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)0));
        BoxEmail.Location = new System.Drawing.Point(170, 254);
        BoxEmail.Margin = new System.Windows.Forms.Padding(2);
        BoxEmail.Name = "BoxEmail";
        BoxEmail.Size = new System.Drawing.Size(137, 23);
        BoxEmail.TabIndex = 20;
        // 
        // label12
        // 
        label12.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)0));
        label12.Location = new System.Drawing.Point(12, 257);
        label12.Name = "label12";
        label12.Size = new System.Drawing.Size(88, 24);
        label12.TabIndex = 19;
        label12.Text = "Email:";
        // 
        // BoxPhone
        // 
        BoxPhone.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)0));
        BoxPhone.Location = new System.Drawing.Point(417, 220);
        BoxPhone.Margin = new System.Windows.Forms.Padding(2);
        BoxPhone.Name = "BoxPhone";
        BoxPhone.Size = new System.Drawing.Size(137, 23);
        BoxPhone.TabIndex = 22;
        // 
        // label13
        // 
        label13.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)0));
        label13.Location = new System.Drawing.Point(336, 218);
        label13.Name = "label13";
        label13.Size = new System.Drawing.Size(72, 27);
        label13.TabIndex = 21;
        label13.Text = "phone:";
        // 
        // label14
        // 
        label14.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)0));
        label14.Location = new System.Drawing.Point(336, 249);
        label14.Name = "label14";
        label14.Size = new System.Drawing.Size(88, 29);
        label14.TabIndex = 23;
        label14.Text = "Contry:";
        // 
        // BixAdress
        // 
        BixAdress.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)0));
        BixAdress.Location = new System.Drawing.Point(170, 291);
        BixAdress.Margin = new System.Windows.Forms.Padding(2);
        BixAdress.Multiline = true;
        BixAdress.Name = "BixAdress";
        BixAdress.Size = new System.Drawing.Size(460, 63);
        BixAdress.TabIndex = 26;
        // 
        // label15
        // 
        label15.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)0));
        label15.Location = new System.Drawing.Point(12, 280);
        label15.Name = "label15";
        label15.Size = new System.Drawing.Size(88, 51);
        label15.TabIndex = 25;
        label15.Text = "Adress:";
        // 
        // pictureBox1
        // 
        pictureBox1.ErrorImage = null;
        pictureBox1.Image = ((System.Drawing.Image)resources.GetObject("pictureBox1.Image"));
        pictureBox1.InitialImage = null;
        pictureBox1.Location = new System.Drawing.Point(753, 203);
        pictureBox1.Name = "pictureBox1";
        pictureBox1.Size = new System.Drawing.Size(149, 71);
        pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
        pictureBox1.TabIndex = 27;
        pictureBox1.TabStop = false;
        pictureBox1.Click += pictureBox1_Click;
        // 
        // label16
        // 
        label16.Font = new System.Drawing.Font("Javanese Text", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic) | System.Drawing.FontStyle.Underline)), System.Drawing.GraphicsUnit.Point, ((byte)0));
        label16.ForeColor = System.Drawing.SystemColors.MenuHighlight;
        label16.Location = new System.Drawing.Point(784, 276);
        label16.Name = "label16";
        label16.Size = new System.Drawing.Size(118, 51);
        label16.TabIndex = 28;
        label16.Text = "Set Image";
        label16.Click += label16_Click;
        // 
        // ButSave
        // 
        ButSave.BackColor = System.Drawing.Color.White;
        ButSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        ButSave.ForeColor = System.Drawing.Color.Black;
        ButSave.Image = ((System.Drawing.Image)resources.GetObject("ButSave.Image"));
        ButSave.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
        ButSave.Location = new System.Drawing.Point(522, 366);
        ButSave.Name = "ButSave";
        ButSave.Size = new System.Drawing.Size(132, 53);
        ButSave.TabIndex = 30;
        ButSave.Text = "Save";
        ButSave.UseVisualStyleBackColor = false;
        ButSave.Click += ButSave_Click;
        // 
        // ButClose
        // 
        ButClose.BackColor = System.Drawing.Color.White;
        ButClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        ButClose.ForeColor = System.Drawing.Color.Black;
        ButClose.Image = ((System.Drawing.Image)resources.GetObject("ButClose.Image"));
        ButClose.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
        ButClose.Location = new System.Drawing.Point(242, 366);
        ButClose.Name = "ButClose";
        ButClose.Size = new System.Drawing.Size(132, 53);
        ButClose.TabIndex = 31;
        ButClose.Text = "Close";
        ButClose.UseVisualStyleBackColor = false;
        ButClose.Click += button3_Click;
        // 
        // errorProvider1
        // 
        errorProvider1.ContainerControl = this;
        // 
        // BoxContry
        // 
        BoxContry.FormattingEnabled = true;
        BoxContry.Location = new System.Drawing.Point(419, 250);
        BoxContry.Name = "BoxContry";
        BoxContry.Size = new System.Drawing.Size(137, 29);
        BoxContry.TabIndex = 32;
        // 
        // openFileDialog1
        // 
        openFileDialog1.FileName = "openFileDialog1";
        // 
        // linkLabelRemove
        // 
        linkLabelRemove.BackColor = System.Drawing.Color.White;
        linkLabelRemove.ForeColor = System.Drawing.SystemColors.MenuHighlight;
        linkLabelRemove.Location = new System.Drawing.Point(784, 305);
        linkLabelRemove.Name = "linkLabelRemove";
        linkLabelRemove.Size = new System.Drawing.Size(82, 22);
        linkLabelRemove.TabIndex = 33;
        linkLabelRemove.Text = "Remove";
        linkLabelRemove.Visible = false;
        linkLabelRemove.Click += linkLabelRemove_Click;
        // 
        // AddNewPersone
        // 
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
        BackColor = System.Drawing.Color.White;
        ClientSize = new System.Drawing.Size(934, 431);
        Controls.Add(linkLabelRemove);
        Controls.Add(BoxContry);
        Controls.Add(ButClose);
        Controls.Add(ButSave);
        Controls.Add(label16);
        Controls.Add(pictureBox1);
        Controls.Add(BixAdress);
        Controls.Add(label15);
        Controls.Add(label14);
        Controls.Add(BoxPhone);
        Controls.Add(label13);
        Controls.Add(BoxEmail);
        Controls.Add(label12);
        Controls.Add(radioButton2);
        Controls.Add(radioButton1);
        Controls.Add(label11);
        Controls.Add(dateTimePicker1);
        Controls.Add(label10);
        Controls.Add(BoxNational);
        Controls.Add(label9);
        Controls.Add(BoxLast);
        Controls.Add(label8);
        Controls.Add(BoxThird);
        Controls.Add(label7);
        Controls.Add(BoxSecond);
        Controls.Add(label6);
        Controls.Add(BoxFirstname);
        Controls.Add(label5);
        Controls.Add(label4);
        Controls.Add(label3);
        Controls.Add(label2);
        Controls.Add(label1);
        Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)0));
        FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
        Location = new System.Drawing.Point(15, 15);
        StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        Load += AddNewPersone_Load;
        ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
        ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    private System.Windows.Forms.Label linkLabelRemove;

    private System.Windows.Forms.OpenFileDialog openFileDialog1;

    private System.Windows.Forms.ColorDialog colorDialog1;
    private System.Windows.Forms.ComboBox BoxContry;

    private System.Windows.Forms.ErrorProvider errorProvider1;

    private System.Windows.Forms.Button ButClose;

    private System.Windows.Forms.Button ButSave;

    private System.Windows.Forms.Label label16;

    private System.Windows.Forms.PictureBox pictureBox1;

    private System.Windows.Forms.TextBox BixAdress;
    private System.Windows.Forms.Label label15;

    private System.Windows.Forms.Label label14;

    private System.Windows.Forms.TextBox BoxPhone;
    private System.Windows.Forms.Label label13;

    private System.Windows.Forms.TextBox BoxEmail;
    private System.Windows.Forms.Label label12;

    private System.Windows.Forms.RadioButton radioButton2;

    private System.Windows.Forms.RadioButton radioButton1;

    private System.Windows.Forms.Label label11;

    private System.Windows.Forms.DateTimePicker dateTimePicker1;

    private System.Windows.Forms.Label label10;

    private System.Windows.Forms.TextBox BoxNational;

    private System.Windows.Forms.Label label8;
    private System.Windows.Forms.TextBox BoxThird;
    private System.Windows.Forms.Label label9;
    private System.Windows.Forms.TextBox BoxLast;

    private System.Windows.Forms.Label label7;
    private System.Windows.Forms.TextBox BoxSecond;

    private System.Windows.Forms.Label label6;

    private System.Windows.Forms.TextBox BoxFirstname;

    private System.Windows.Forms.Label label5;

    private System.Windows.Forms.Label label4;

    private System.Windows.Forms.Label label3;

    private System.Windows.Forms.Label label2;

    private System.Windows.Forms.Label label1;

    #endregion
}