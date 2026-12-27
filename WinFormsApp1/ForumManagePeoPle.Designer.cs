using System.ComponentModel;

namespace WinFormsApp1;

partial class ForumManagePeoPle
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
        System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ForumManagePeoPle));
        pictureBox1 = new System.Windows.Forms.PictureBox();
        label1 = new System.Windows.Forms.Label();
        dataGridView1 = new WinFormsApp1.SafeDataGridView();
        pictureBox2 = new System.Windows.Forms.PictureBox();
        label2 = new System.Windows.Forms.Label();
        textBox1 = new System.Windows.Forms.TextBox();
        comboBox1 = new System.Windows.Forms.ComboBox();
        ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
        ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
        SuspendLayout();
        // 
        // pictureBox1
        // 
        pictureBox1.Image = ((System.Drawing.Image)resources.GetObject("pictureBox1.Image"));
        pictureBox1.Location = new System.Drawing.Point(413, -3);
        pictureBox1.Name = "pictureBox1";
        pictureBox1.Size = new System.Drawing.Size(165, 128);
        pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
        pictureBox1.TabIndex = 0;
        pictureBox1.TabStop = false;
        // 
        // label1
        // 
        label1.Font = new System.Drawing.Font("Segoe UI", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)0));
        label1.Location = new System.Drawing.Point(390, 114);
        label1.Name = "label1";
        label1.Size = new System.Drawing.Size(333, 40);
        label1.TabIndex = 1;
        label1.Text = "Manage People";
        // 
        // dataGridView1
        // 
        dataGridView1.BackgroundColor = System.Drawing.Color.White;
        dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dataGridView1.Location = new System.Drawing.Point(7, 232);
        dataGridView1.Name = "dataGridView1";
        dataGridView1.RowHeadersWidth = 51;
        dataGridView1.Size = new System.Drawing.Size(1077, 222);
        dataGridView1.TabIndex = 2;
        dataGridView1.Text = "dataGridView1";
        dataGridView1.CellContentClick += dataGridView1_CellContentClick;
        // 
        // pictureBox2
        // 
        pictureBox2.Image = ((System.Drawing.Image)resources.GetObject("pictureBox2.Image"));
        pictureBox2.Location = new System.Drawing.Point(1036, 178);
        pictureBox2.Name = "pictureBox2";
        pictureBox2.Size = new System.Drawing.Size(48, 48);
        pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
        pictureBox2.TabIndex = 3;
        pictureBox2.TabStop = false;
        pictureBox2.Click += pictureBox2_Click;
        // 
        // label2
        // 
        label2.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)0));
        label2.Location = new System.Drawing.Point(-3, 199);
        label2.Name = "label2";
        label2.Size = new System.Drawing.Size(101, 30);
        label2.TabIndex = 4;
        label2.Text = "Filter By:";
        // 
        // textBox1
        // 
        textBox1.Location = new System.Drawing.Point(222, 200);
        textBox1.Name = "textBox1";
        textBox1.Size = new System.Drawing.Size(191, 27);
        textBox1.TabIndex = 5;
        textBox1.TextChanged += textBox1_TextChanged;
        // 
        // comboBox1
        // 
        comboBox1.FormattingEnabled = true;
        comboBox1.Items.AddRange(new object[] { "NationalNo", "FirstName", "SecondName", "ThirdName", "LastName", "Gender", "DateOfBirth", "Nationality", "Email", "Phone" });
        comboBox1.Location = new System.Drawing.Point(81, 199);
        comboBox1.Name = "comboBox1";
        comboBox1.Size = new System.Drawing.Size(135, 28);
        comboBox1.TabIndex = 7;
        comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
        // 
        // ForumManagePeoPle
        // 
        AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        BackColor = System.Drawing.Color.White;
        ClientSize = new System.Drawing.Size(1087, 455);
        Controls.Add(comboBox1);
        Controls.Add(textBox1);
        Controls.Add(label2);
        Controls.Add(pictureBox2);
        Controls.Add(dataGridView1);
        Controls.Add(label1);
        Controls.Add(pictureBox1);
        Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
        StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        Text = "ForumManagePeoPle";
        Load += ForumManagePeoPle_Load;
        ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
        ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
        ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    private System.Windows.Forms.ComboBox comboBox1;

    private System.Windows.Forms.TextBox textBox1;

    private System.Windows.Forms.Label label2;

    private System.Windows.Forms.PictureBox pictureBox2;

    private WinFormsApp1.SafeDataGridView dataGridView1;

    private System.Windows.Forms.Label label1;

    private System.Windows.Forms.PictureBox pictureBox1;

    #endregion
}