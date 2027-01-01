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
        components = new System.ComponentModel.Container();
        System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ForumManagePeoPle));
        pictureBox1 = new System.Windows.Forms.PictureBox();
        label1 = new System.Windows.Forms.Label();
        dataGridView1 = new WinFormsApp1.SafeDataGridView();
        contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(components);
        showDetailsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
        addNewPersonToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
        editToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
        deleteToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
        sendEmailToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
        phoneCallToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
        pictureBox2 = new System.Windows.Forms.PictureBox();
        label2 = new System.Windows.Forms.Label();
        textBox1 = new System.Windows.Forms.TextBox();
        comboBox1 = new System.Windows.Forms.ComboBox();
        ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
        contextMenuStrip1.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
        SuspendLayout();
        // 
        // pictureBox1
        // 
        pictureBox1.Image = ((System.Drawing.Image)resources.GetObject("pictureBox1.Image"));
        pictureBox1.Location = new System.Drawing.Point(531, -4);
        pictureBox1.Margin = new System.Windows.Forms.Padding(4);
        pictureBox1.Name = "pictureBox1";
        pictureBox1.Size = new System.Drawing.Size(212, 171);
        pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
        pictureBox1.TabIndex = 0;
        pictureBox1.TabStop = false;
        // 
        // label1
        // 
        label1.Font = new System.Drawing.Font("Segoe UI", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)0));
        label1.Location = new System.Drawing.Point(501, 152);
        label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
        label1.Name = "label1";
        label1.Size = new System.Drawing.Size(428, 53);
        label1.TabIndex = 1;
        label1.Text = "Manage People";
        // 
        // dataGridView1
        // 
        dataGridView1.AllowUserToAddRows = false;
        dataGridView1.AllowUserToDeleteRows = false;
        dataGridView1.BackgroundColor = System.Drawing.Color.White;
        dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dataGridView1.ContextMenuStrip = contextMenuStrip1;
        dataGridView1.Location = new System.Drawing.Point(9, 309);
        dataGridView1.Margin = new System.Windows.Forms.Padding(4);
        dataGridView1.MultiSelect = false;
        dataGridView1.Name = "dataGridView1";
        dataGridView1.ReadOnly = true;
        dataGridView1.RowHeadersWidth = 51;
        dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        dataGridView1.Size = new System.Drawing.Size(1385, 296);
        dataGridView1.TabIndex = 2;
        dataGridView1.Text = "dataGridView1";
        dataGridView1.CellContentClick += dataGridView1_CellContentClick;
        // 
        // contextMenuStrip1
        // 
        contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { showDetailsToolStripMenuItem, addNewPersonToolStripMenuItem, editToolStripMenuItem, deleteToolStripMenuItem, sendEmailToolStripMenuItem, phoneCallToolStripMenuItem });
        contextMenuStrip1.Name = "contextMenuStrip1";
        contextMenuStrip1.Size = new System.Drawing.Size(179, 232);
        // 
        // showDetailsToolStripMenuItem
        // 
        showDetailsToolStripMenuItem.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)0));
        showDetailsToolStripMenuItem.Image = ((System.Drawing.Image)resources.GetObject("showDetailsToolStripMenuItem.Image"));
        showDetailsToolStripMenuItem.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
        showDetailsToolStripMenuItem.Name = "showDetailsToolStripMenuItem";
        showDetailsToolStripMenuItem.Size = new System.Drawing.Size(178, 38);
        showDetailsToolStripMenuItem.Text = "Show Details";
        showDetailsToolStripMenuItem.Click += showDetailsToolStripMenuItem_Click;
        // 
        // addNewPersonToolStripMenuItem
        // 
        addNewPersonToolStripMenuItem.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)0));
        addNewPersonToolStripMenuItem.Image = ((System.Drawing.Image)resources.GetObject("addNewPersonToolStripMenuItem.Image"));
        addNewPersonToolStripMenuItem.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
        addNewPersonToolStripMenuItem.Name = "addNewPersonToolStripMenuItem";
        addNewPersonToolStripMenuItem.Size = new System.Drawing.Size(178, 38);
        addNewPersonToolStripMenuItem.Text = "Add New Person";
        addNewPersonToolStripMenuItem.Click += addNewPersonToolStripMenuItem_Click;
        // 
        // editToolStripMenuItem
        // 
        editToolStripMenuItem.Image = ((System.Drawing.Image)resources.GetObject("editToolStripMenuItem.Image"));
        editToolStripMenuItem.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
        editToolStripMenuItem.Name = "editToolStripMenuItem";
        editToolStripMenuItem.Size = new System.Drawing.Size(178, 38);
        editToolStripMenuItem.Text = "Edit";
        editToolStripMenuItem.Click += editToolStripMenuItem_Click;
        // 
        // deleteToolStripMenuItem
        // 
        deleteToolStripMenuItem.Image = ((System.Drawing.Image)resources.GetObject("deleteToolStripMenuItem.Image"));
        deleteToolStripMenuItem.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
        deleteToolStripMenuItem.Name = "deleteToolStripMenuItem";
        deleteToolStripMenuItem.Size = new System.Drawing.Size(178, 38);
        deleteToolStripMenuItem.Text = "Delete";
        // 
        // sendEmailToolStripMenuItem
        // 
        sendEmailToolStripMenuItem.Image = ((System.Drawing.Image)resources.GetObject("sendEmailToolStripMenuItem.Image"));
        sendEmailToolStripMenuItem.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
        sendEmailToolStripMenuItem.Name = "sendEmailToolStripMenuItem";
        sendEmailToolStripMenuItem.Size = new System.Drawing.Size(178, 38);
        sendEmailToolStripMenuItem.Text = "Send Email";
        // 
        // phoneCallToolStripMenuItem
        // 
        phoneCallToolStripMenuItem.Image = ((System.Drawing.Image)resources.GetObject("phoneCallToolStripMenuItem.Image"));
        phoneCallToolStripMenuItem.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
        phoneCallToolStripMenuItem.Name = "phoneCallToolStripMenuItem";
        phoneCallToolStripMenuItem.Size = new System.Drawing.Size(178, 38);
        phoneCallToolStripMenuItem.Text = "Phone Call";
        // 
        // pictureBox2
        // 
        pictureBox2.Image = ((System.Drawing.Image)resources.GetObject("pictureBox2.Image"));
        pictureBox2.Location = new System.Drawing.Point(1332, 237);
        pictureBox2.Margin = new System.Windows.Forms.Padding(4);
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
        label2.Location = new System.Drawing.Point(-4, 265);
        label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
        label2.Name = "label2";
        label2.Size = new System.Drawing.Size(130, 40);
        label2.TabIndex = 4;
        label2.Text = "Filter By:";
        // 
        // textBox1
        // 
        textBox1.Location = new System.Drawing.Point(285, 267);
        textBox1.Margin = new System.Windows.Forms.Padding(4);
        textBox1.Name = "textBox1";
        textBox1.Size = new System.Drawing.Size(244, 26);
        textBox1.TabIndex = 5;
        textBox1.TextChanged += textBox1_TextChanged;
        // 
        // comboBox1
        // 
        comboBox1.FormattingEnabled = true;
        comboBox1.Items.AddRange(new object[] { "NationalNo", "FirstName", "SecondName", "ThirdName", "LastName", "Gender", "DateOfBirth", "Nationality", "Email", "Phone" });
        comboBox1.Location = new System.Drawing.Point(104, 265);
        comboBox1.Margin = new System.Windows.Forms.Padding(4);
        comboBox1.Name = "comboBox1";
        comboBox1.Size = new System.Drawing.Size(172, 28);
        comboBox1.TabIndex = 7;
        comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
        // 
        // ForumManagePeoPle
        // 
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
        BackColor = System.Drawing.Color.White;
        ClientSize = new System.Drawing.Size(1398, 607);
        Controls.Add(comboBox1);
        Controls.Add(textBox1);
        Controls.Add(label2);
        Controls.Add(pictureBox2);
        Controls.Add(dataGridView1);
        Controls.Add(label1);
        Controls.Add(pictureBox1);
        Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
        FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
        Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
        StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        Text = "ForumManagePeoPle";
        Load += ForumManagePeoPle_Load;
        ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
        ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
        contextMenuStrip1.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    private System.Windows.Forms.ToolStripMenuItem phoneCallToolStripMenuItem;

    private System.Windows.Forms.ToolStripMenuItem sendEmailToolStripMenuItem;

    private System.Windows.Forms.ToolStripMenuItem deleteToolStripMenuItem;

    private System.Windows.Forms.ToolStripMenuItem editToolStripMenuItem;

    private System.Windows.Forms.ToolStripMenuItem addNewPersonToolStripMenuItem;

    private System.Windows.Forms.ToolStripMenuItem showDetailsToolStripMenuItem;

    private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;

    private System.Windows.Forms.ComboBox comboBox1;

    private System.Windows.Forms.TextBox textBox1;

    private System.Windows.Forms.Label label2;

    private System.Windows.Forms.PictureBox pictureBox2;

    private WinFormsApp1.SafeDataGridView dataGridView1;

    private System.Windows.Forms.Label label1;

    private System.Windows.Forms.PictureBox pictureBox1;

    #endregion
}