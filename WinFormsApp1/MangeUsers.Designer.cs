using System.ComponentModel;

namespace WinFormsApp1;

partial class MangeUsers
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
        System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MangeUsers));
        label1 = new System.Windows.Forms.Label();
        pictureBox1 = new System.Windows.Forms.PictureBox();
        pictureBox2 = new System.Windows.Forms.PictureBox();
        dataGridView1 = new WinFormsApp1.SafeDataGridView();
        tabControl1 = new System.Windows.Forms.TabControl();
        comboBox1 = new System.Windows.Forms.ComboBox();
        label2 = new System.Windows.Forms.Label();
        textBox1 = new System.Windows.Forms.TextBox();
        contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(components);
        showDetailsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
        addNewUserToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
        editToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
        deleteToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
        changePasswordToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
        sendEmailToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
        ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
        ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
        contextMenuStrip1.SuspendLayout();
        SuspendLayout();
        // 
        // label1
        // 
        label1.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)0));
        label1.ForeColor = System.Drawing.Color.Red;
        label1.Location = new System.Drawing.Point(295, 173);
        label1.Name = "label1";
        label1.Size = new System.Drawing.Size(275, 73);
        label1.TabIndex = 0;
        label1.Text = "Manage Users";
        // 
        // pictureBox1
        // 
        pictureBox1.Image = ((System.Drawing.Image)resources.GetObject("pictureBox1.Image"));
        pictureBox1.Location = new System.Drawing.Point(139, 1);
        pictureBox1.Name = "pictureBox1";
        pictureBox1.Size = new System.Drawing.Size(411, 169);
        pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
        pictureBox1.TabIndex = 1;
        pictureBox1.TabStop = false;
        // 
        // pictureBox2
        // 
        pictureBox2.Image = ((System.Drawing.Image)resources.GetObject("pictureBox2.Image"));
        pictureBox2.Location = new System.Drawing.Point(761, 197);
        pictureBox2.Name = "pictureBox2";
        pictureBox2.Size = new System.Drawing.Size(60, 49);
        pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
        pictureBox2.TabIndex = 2;
        pictureBox2.TabStop = false;
        pictureBox2.Click += pictureBox2_Click;
        // 
        // dataGridView1
        // 
        dataGridView1.BackgroundColor = System.Drawing.Color.White;
        dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dataGridView1.Location = new System.Drawing.Point(-9, 249);
        dataGridView1.Name = "dataGridView1";
        dataGridView1.RowHeadersWidth = 51;
        dataGridView1.Size = new System.Drawing.Size(830, 196);
        dataGridView1.TabIndex = 3;
        dataGridView1.Text = "dataGridView1";
        dataGridView1.CellContentClick += dataGridView1_CellContentClick;
        dataGridView1.CellMouseClick += dataGridView1_CellMouseClick;
        // 
        // tabControl1
        // 
        tabControl1.Location = new System.Drawing.Point(470, 70);
        tabControl1.Name = "tabControl1";
        tabControl1.SelectedIndex = 0;
        tabControl1.Size = new System.Drawing.Size(200, 100);
        tabControl1.TabIndex = 4;
        // 
        // comboBox1
        // 
        comboBox1.FormattingEnabled = true;
        comboBox1.Items.AddRange(new object[] { "UserName" });
        comboBox1.Location = new System.Drawing.Point(90, 218);
        comboBox1.Name = "comboBox1";
        comboBox1.Size = new System.Drawing.Size(132, 23);
        comboBox1.TabIndex = 5;
        // 
        // label2
        // 
        label2.Location = new System.Drawing.Point(6, 218);
        label2.Name = "label2";
        label2.Size = new System.Drawing.Size(65, 24);
        label2.TabIndex = 6;
        label2.Text = "Filter By";
        // 
        // textBox1
        // 
        textBox1.Location = new System.Drawing.Point(238, 217);
        textBox1.Name = "textBox1";
        textBox1.Size = new System.Drawing.Size(145, 23);
        textBox1.TabIndex = 7;
        textBox1.TextChanged += textBox1_TextChanged;
        // 
        // contextMenuStrip1
        // 
        contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { showDetailsToolStripMenuItem, addNewUserToolStripMenuItem, editToolStripMenuItem, deleteToolStripMenuItem, changePasswordToolStripMenuItem, sendEmailToolStripMenuItem });
        contextMenuStrip1.Name = "contextMenuStrip1";
        contextMenuStrip1.Size = new System.Drawing.Size(181, 158);
        contextMenuStrip1.Opening += contextMenuStrip1_Opening;
        // 
        // showDetailsToolStripMenuItem
        // 
        showDetailsToolStripMenuItem.Name = "showDetailsToolStripMenuItem";
        showDetailsToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
        showDetailsToolStripMenuItem.Text = "Show Details";
        showDetailsToolStripMenuItem.Click += showDetailsToolStripMenuItem_Click;
        // 
        // addNewUserToolStripMenuItem
        // 
        addNewUserToolStripMenuItem.Name = "addNewUserToolStripMenuItem";
        addNewUserToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
        addNewUserToolStripMenuItem.Text = "Add New User";
        // 
        // editToolStripMenuItem
        // 
        editToolStripMenuItem.Name = "editToolStripMenuItem";
        editToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
        editToolStripMenuItem.Text = "Edit";
        // 
        // deleteToolStripMenuItem
        // 
        deleteToolStripMenuItem.Name = "deleteToolStripMenuItem";
        deleteToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
        deleteToolStripMenuItem.Text = "Delete";
        // 
        // changePasswordToolStripMenuItem
        // 
        changePasswordToolStripMenuItem.Name = "changePasswordToolStripMenuItem";
        changePasswordToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
        changePasswordToolStripMenuItem.Text = "Change Password";
        // 
        // sendEmailToolStripMenuItem
        // 
        sendEmailToolStripMenuItem.Name = "sendEmailToolStripMenuItem";
        sendEmailToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
        sendEmailToolStripMenuItem.Text = "Send Email";
        // 
        // MangeUsers
        // 
        AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        BackColor = System.Drawing.Color.White;
        ClientSize = new System.Drawing.Size(817, 446);
        Controls.Add(textBox1);
        Controls.Add(label2);
        Controls.Add(comboBox1);
        Controls.Add(tabControl1);
        Controls.Add(dataGridView1);
        Controls.Add(pictureBox2);
        Controls.Add(pictureBox1);
        Controls.Add(label1);
        Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
        Text = "AddNewUser";
        Load += AddNewUser_Load;
        ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
        ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
        ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
        contextMenuStrip1.ResumeLayout(false);
        ResumeLayout(false);
        PerformLayout();
    }

    private System.Windows.Forms.ToolStripMenuItem sendEmailToolStripMenuItem;

    private System.Windows.Forms.ToolStripMenuItem changePasswordToolStripMenuItem;

    private System.Windows.Forms.ToolStripMenuItem deleteToolStripMenuItem;

    private System.Windows.Forms.ToolStripMenuItem editToolStripMenuItem;

    private System.Windows.Forms.ToolStripMenuItem addNewUserToolStripMenuItem;

    private System.Windows.Forms.ToolStripMenuItem showDetailsToolStripMenuItem;

    private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;

    private System.Windows.Forms.TextBox textBox1;

    private System.Windows.Forms.Label label2;

    private System.Windows.Forms.ComboBox comboBox1;

    private System.Windows.Forms.TabControl tabControl1;

    private WinFormsApp1.SafeDataGridView dataGridView1;

    private System.Windows.Forms.PictureBox pictureBox2;

    private System.Windows.Forms.PictureBox pictureBox1;

    private System.Windows.Forms.Label label1;

    #endregion
}