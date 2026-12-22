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
        BoxContry = new System.Windows.Forms.TextBox();
        label14 = new System.Windows.Forms.Label();
        BixAdress = new System.Windows.Forms.TextBox();
        label15 = new System.Windows.Forms.Label();
        pictureBox1 = new System.Windows.Forms.PictureBox();
        label16 = new System.Windows.Forms.Label();
        ButSave = new System.Windows.Forms.Button();
        ButClose = new System.Windows.Forms.Button();
        errorProvider1 = new System.Windows.Forms.ErrorProvider(components);
        ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
        ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
        SuspendLayout();
        // 
        // label1
        // 
        label1.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)0));
        label1.ForeColor = System.Drawing.Color.Red;
        label1.Location = new System.Drawing.Point(334, 0);
        label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
        label1.Name = "label1";
        label1.Size = new System.Drawing.Size(259, 28);
        label1.TabIndex = 0;
        label1.Text = "Add New Persone";
        // 
        // label2
        // 
        label2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)0));
        label2.Location = new System.Drawing.Point(13, 37);
        label2.Name = "label2";
        label2.Size = new System.Drawing.Size(87, 16);
        label2.TabIndex = 1;
        // 
        // label3
        // 
        label3.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)0));
        label3.Location = new System.Drawing.Point(166, 28);
        label3.Name = "label3";
        label3.Size = new System.Drawing.Size(87, 16);
        label3.TabIndex = 2;
        // 
        // label4
        // 
        label4.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)0));
        label4.Location = new System.Drawing.Point(13, 45);
        label4.Name = "label4";
        label4.Size = new System.Drawing.Size(87, 16);
        label4.TabIndex = 3;
        label4.Text = "Name:";
        // 
        // label5
        // 
        label5.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)0));
        label5.Location = new System.Drawing.Point(12, 77);
        label5.Name = "label5";
        label5.Size = new System.Drawing.Size(87, 28);
        label5.TabIndex = 4;
        label5.Text = "National:";
        // 
        // BoxFirstname
        // 
        BoxFirstname.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)0));
        BoxFirstname.Location = new System.Drawing.Point(181, 45);
        BoxFirstname.Margin = new System.Windows.Forms.Padding(2);
        BoxFirstname.Name = "BoxFirstname";
        BoxFirstname.Size = new System.Drawing.Size(136, 23);
        BoxFirstname.TabIndex = 5;
        // 
        // label6
        // 
        label6.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)0));
        label6.Location = new System.Drawing.Point(206, 28);
        label6.Name = "label6";
        label6.Size = new System.Drawing.Size(62, 16);
        label6.TabIndex = 6;
        label6.Text = "FirstName";
        // 
        // label7
        // 
        label7.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)0));
        label7.Location = new System.Drawing.Point(365, 28);
        label7.Name = "label7";
        label7.Size = new System.Drawing.Size(62, 16);
        label7.TabIndex = 8;
        label7.Text = "Second";
        // 
        // BoxSecond
        // 
        BoxSecond.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)0));
        BoxSecond.Location = new System.Drawing.Point(341, 45);
        BoxSecond.Margin = new System.Windows.Forms.Padding(2);
        BoxSecond.Name = "BoxSecond";
        BoxSecond.Size = new System.Drawing.Size(136, 23);
        BoxSecond.TabIndex = 7;
        // 
        // label8
        // 
        label8.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)0));
        label8.Location = new System.Drawing.Point(529, 28);
        label8.Name = "label8";
        label8.Size = new System.Drawing.Size(62, 16);
        label8.TabIndex = 10;
        label8.Text = "third";
        // 
        // BoxThird
        // 
        BoxThird.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)0));
        BoxThird.Location = new System.Drawing.Point(504, 45);
        BoxThird.Margin = new System.Windows.Forms.Padding(2);
        BoxThird.Name = "BoxThird";
        BoxThird.Size = new System.Drawing.Size(136, 23);
        BoxThird.TabIndex = 9;
        // 
        // label9
        // 
        label9.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)0));
        label9.Location = new System.Drawing.Point(684, 28);
        label9.Name = "label9";
        label9.Size = new System.Drawing.Size(62, 16);
        label9.TabIndex = 12;
        label9.Text = "Last";
        // 
        // BoxLast
        // 
        BoxLast.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)0));
        BoxLast.Location = new System.Drawing.Point(660, 45);
        BoxLast.Margin = new System.Windows.Forms.Padding(2);
        BoxLast.Name = "BoxLast";
        BoxLast.Size = new System.Drawing.Size(136, 23);
        BoxLast.TabIndex = 11;
        // 
        // BoxNational
        // 
        BoxNational.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)0));
        BoxNational.Location = new System.Drawing.Point(181, 76);
        BoxNational.Margin = new System.Windows.Forms.Padding(2);
        BoxNational.Name = "BoxNational";
        BoxNational.Size = new System.Drawing.Size(136, 23);
        BoxNational.TabIndex = 13;
        BoxNational.TextChanged += textBox5_TextChanged;
        // 
        // label10
        // 
        label10.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)0));
        label10.Location = new System.Drawing.Point(344, 76);
        label10.Name = "label10";
        label10.Size = new System.Drawing.Size(87, 28);
        label10.TabIndex = 14;
        label10.Text = "Date";
        // 
        // dateTimePicker1
        // 
        dateTimePicker1.CalendarFont = new System.Drawing.Font("Segoe UI Light", 5.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)0));
        dateTimePicker1.Location = new System.Drawing.Point(413, 75);
        dateTimePicker1.Margin = new System.Windows.Forms.Padding(2);
        dateTimePicker1.Name = "dateTimePicker1";
        dateTimePicker1.Size = new System.Drawing.Size(221, 22);
        dateTimePicker1.TabIndex = 15;
        // 
        // label11
        // 
        label11.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)0));
        label11.Location = new System.Drawing.Point(14, 102);
        label11.Name = "label11";
        label11.Size = new System.Drawing.Size(87, 28);
        label11.TabIndex = 16;
        label11.Text = "Gender:";
        // 
        // radioButton1
        // 
        radioButton1.Font = new System.Drawing.Font("Segoe UI", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)0));
        radioButton1.Location = new System.Drawing.Point(184, 101);
        radioButton1.Margin = new System.Windows.Forms.Padding(2);
        radioButton1.Name = "radioButton1";
        radioButton1.Size = new System.Drawing.Size(57, 28);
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
        radioButton2.Location = new System.Drawing.Point(238, 101);
        radioButton2.Margin = new System.Windows.Forms.Padding(2);
        radioButton2.Name = "radioButton2";
        radioButton2.Size = new System.Drawing.Size(57, 28);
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
        BoxEmail.Location = new System.Drawing.Point(184, 127);
        BoxEmail.Margin = new System.Windows.Forms.Padding(2);
        BoxEmail.Name = "BoxEmail";
        BoxEmail.Size = new System.Drawing.Size(136, 23);
        BoxEmail.TabIndex = 20;
        // 
        // label12
        // 
        label12.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)0));
        label12.Location = new System.Drawing.Point(15, 127);
        label12.Name = "label12";
        label12.Size = new System.Drawing.Size(87, 28);
        label12.TabIndex = 19;
        label12.Text = "Email:";
        // 
        // BoxPhone
        // 
        BoxPhone.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)0));
        BoxPhone.Location = new System.Drawing.Point(410, 101);
        BoxPhone.Margin = new System.Windows.Forms.Padding(2);
        BoxPhone.Name = "BoxPhone";
        BoxPhone.Size = new System.Drawing.Size(136, 23);
        BoxPhone.TabIndex = 22;
        // 
        // label13
        // 
        label13.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)0));
        label13.Location = new System.Drawing.Point(334, 101);
        label13.Name = "label13";
        label13.Size = new System.Drawing.Size(87, 28);
        label13.TabIndex = 21;
        label13.Text = "phone:";
        // 
        // BoxContry
        // 
        BoxContry.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)0));
        BoxContry.Location = new System.Drawing.Point(413, 127);
        BoxContry.Margin = new System.Windows.Forms.Padding(2);
        BoxContry.Name = "BoxContry";
        BoxContry.Size = new System.Drawing.Size(136, 23);
        BoxContry.TabIndex = 24;
        // 
        // label14
        // 
        label14.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)0));
        label14.Location = new System.Drawing.Point(334, 127);
        label14.Name = "label14";
        label14.Size = new System.Drawing.Size(87, 28);
        label14.TabIndex = 23;
        label14.Text = "Contry:";
        // 
        // BixAdress
        // 
        BixAdress.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)0));
        BixAdress.Location = new System.Drawing.Point(175, 154);
        BixAdress.Margin = new System.Windows.Forms.Padding(2);
        BixAdress.Multiline = true;
        BixAdress.Name = "BixAdress";
        BixAdress.Size = new System.Drawing.Size(459, 43);
        BixAdress.TabIndex = 26;
        // 
        // label15
        // 
        label15.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)0));
        label15.Location = new System.Drawing.Point(10, 154);
        label15.Name = "label15";
        label15.Size = new System.Drawing.Size(87, 28);
        label15.TabIndex = 25;
        label15.Text = "Adress:";
        // 
        // pictureBox1
        // 
        pictureBox1.ErrorImage = null;
        pictureBox1.Image = ((System.Drawing.Image)resources.GetObject("pictureBox1.Image"));
        pictureBox1.InitialImage = null;
        pictureBox1.Location = new System.Drawing.Point(669, 98);
        pictureBox1.Name = "pictureBox1";
        pictureBox1.Size = new System.Drawing.Size(148, 54);
        pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
        pictureBox1.TabIndex = 27;
        pictureBox1.TabStop = false;
        // 
        // label16
        // 
        label16.Font = new System.Drawing.Font("Javanese Text", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic) | System.Drawing.FontStyle.Underline)), System.Drawing.GraphicsUnit.Point, ((byte)0));
        label16.ForeColor = System.Drawing.SystemColors.MenuHighlight;
        label16.Location = new System.Drawing.Point(700, 155);
        label16.Name = "label16";
        label16.Size = new System.Drawing.Size(117, 28);
        label16.TabIndex = 28;
        label16.Text = "Set Image";
        // 
        // ButSave
        // 
        ButSave.BackColor = System.Drawing.Color.White;
        ButSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        ButSave.ForeColor = System.Drawing.Color.Black;
        ButSave.Image = ((System.Drawing.Image)resources.GetObject("ButSave.Image"));
        ButSave.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
        ButSave.Location = new System.Drawing.Point(419, 205);
        ButSave.Name = "ButSave";
        ButSave.Size = new System.Drawing.Size(131, 31);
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
        ButClose.Location = new System.Drawing.Point(258, 205);
        ButClose.Name = "ButClose";
        ButClose.Size = new System.Drawing.Size(131, 31);
        ButClose.TabIndex = 31;
        ButClose.Text = "Close";
        ButClose.UseVisualStyleBackColor = false;
        ButClose.Click += button3_Click;
        // 
        // errorProvider1
        // 
        errorProvider1.ContainerControl = this;
        // 
        // AddNewPersone
        // 
        AutoScaleDimensions = new System.Drawing.SizeF(7F, 13F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        BackColor = System.Drawing.SystemColors.Control;
        ClientSize = new System.Drawing.Size(906, 297);
        Controls.Add(ButClose);
        Controls.Add(ButSave);
        Controls.Add(label16);
        Controls.Add(pictureBox1);
        Controls.Add(BixAdress);
        Controls.Add(label15);
        Controls.Add(BoxContry);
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
        Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)0));
        FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
        Location = new System.Drawing.Point(15, 15);
        StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        Load += AddNewPersone_Load;
        ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
        ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    private System.Windows.Forms.ErrorProvider errorProvider1;

    private System.Windows.Forms.Button ButClose;

    private System.Windows.Forms.Button ButSave;

    private System.Windows.Forms.Label label16;

    private System.Windows.Forms.PictureBox pictureBox1;

    private System.Windows.Forms.TextBox BixAdress;
    private System.Windows.Forms.Label label15;

    private System.Windows.Forms.TextBox BoxContry;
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