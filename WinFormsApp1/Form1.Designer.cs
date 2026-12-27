namespace WinFormsApp1;

partial class Form1
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    ///  Clean up any resources being used.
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
        System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
        menuStrip1 = new System.Windows.Forms.MenuStrip();
        fileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
        newToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
        openToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
        toolStripSeparator = new System.Windows.Forms.ToolStripSeparator();
        saveToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
        saveAsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
        toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
        printToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
        toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
        editToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
        toolStripSeparator3 = new System.Windows.Forms.ToolStripSeparator();
        toolStripSeparator4 = new System.Windows.Forms.ToolStripSeparator();
        newItemToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
        helpToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
        contentsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
        indexToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
        searchToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
        toolStripSeparator5 = new System.Windows.Forms.ToolStripSeparator();
        aboutToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
        toolsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
        customizeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
        optionsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
        signOutToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
        pictureBox1 = new System.Windows.Forms.PictureBox();
        newDrivingLicenseToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
        renewDrivingLicenseToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
        replacementForLostOrDamagedLicenseToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
        releaseDetainedDrivingLicenseToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
        retakeTestToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
        localLicenseToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
        internationalLicenseToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
        manageDetainedLicensesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
        detainLicenseToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
        releaseDetainedLicenseToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
        menuStrip1.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
        SuspendLayout();
        // 
        // menuStrip1
        // 
        menuStrip1.AutoSize = false;
        menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { fileToolStripMenuItem, editToolStripMenuItem, newItemToolStripMenuItem, helpToolStripMenuItem, toolsToolStripMenuItem });
        menuStrip1.Location = new System.Drawing.Point(0, 0);
        menuStrip1.Name = "menuStrip1";
        menuStrip1.Size = new System.Drawing.Size(956, 81);
        menuStrip1.TabIndex = 8;
        menuStrip1.Text = "menuStrip1";
        // 
        // fileToolStripMenuItem
        // 
        fileToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { newToolStripMenuItem, openToolStripMenuItem, toolStripSeparator, saveToolStripMenuItem, saveAsToolStripMenuItem, toolStripSeparator1, printToolStripMenuItem, toolStripSeparator2 });
        fileToolStripMenuItem.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)0));
        fileToolStripMenuItem.Image = ((System.Drawing.Image)resources.GetObject("fileToolStripMenuItem.Image"));
        fileToolStripMenuItem.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
        fileToolStripMenuItem.Name = "fileToolStripMenuItem";
        fileToolStripMenuItem.Size = new System.Drawing.Size(165, 77);
        fileToolStripMenuItem.Text = "&Aplication";
        // 
        // newToolStripMenuItem
        // 
        newToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { newDrivingLicenseToolStripMenuItem, renewDrivingLicenseToolStripMenuItem, replacementForLostOrDamagedLicenseToolStripMenuItem, releaseDetainedDrivingLicenseToolStripMenuItem, retakeTestToolStripMenuItem });
        newToolStripMenuItem.Font = new System.Drawing.Font("Segoe UI Black", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)0));
        newToolStripMenuItem.Image = ((System.Drawing.Image)resources.GetObject("newToolStripMenuItem.Image"));
        newToolStripMenuItem.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
        newToolStripMenuItem.ImageTransparentColor = System.Drawing.Color.Magenta;
        newToolStripMenuItem.Name = "newToolStripMenuItem";
        newToolStripMenuItem.Size = new System.Drawing.Size(350, 70);
        newToolStripMenuItem.Text = "Driving Licenses Services";
        // 
        // openToolStripMenuItem
        // 
        openToolStripMenuItem.Image = ((System.Drawing.Image)resources.GetObject("openToolStripMenuItem.Image"));
        openToolStripMenuItem.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
        openToolStripMenuItem.ImageTransparentColor = System.Drawing.Color.Magenta;
        openToolStripMenuItem.Name = "openToolStripMenuItem";
        openToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)(System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.O));
        openToolStripMenuItem.Size = new System.Drawing.Size(350, 70);
        openToolStripMenuItem.Text = "Manage Applications";
        openToolStripMenuItem.Click += openToolStripMenuItem_Click;
        // 
        // toolStripSeparator
        // 
        toolStripSeparator.Name = "toolStripSeparator";
        toolStripSeparator.Size = new System.Drawing.Size(347, 6);
        // 
        // saveToolStripMenuItem
        // 
        saveToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { manageDetainedLicensesToolStripMenuItem, detainLicenseToolStripMenuItem, releaseDetainedLicenseToolStripMenuItem });
        saveToolStripMenuItem.Image = ((System.Drawing.Image)resources.GetObject("saveToolStripMenuItem.Image"));
        saveToolStripMenuItem.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
        saveToolStripMenuItem.ImageTransparentColor = System.Drawing.Color.Magenta;
        saveToolStripMenuItem.Name = "saveToolStripMenuItem";
        saveToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)(System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.S));
        saveToolStripMenuItem.Size = new System.Drawing.Size(350, 70);
        saveToolStripMenuItem.Text = "Detain Licenses";
        // 
        // saveAsToolStripMenuItem
        // 
        saveAsToolStripMenuItem.Image = ((System.Drawing.Image)resources.GetObject("saveAsToolStripMenuItem.Image"));
        saveAsToolStripMenuItem.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
        saveAsToolStripMenuItem.Name = "saveAsToolStripMenuItem";
        saveAsToolStripMenuItem.Size = new System.Drawing.Size(350, 70);
        saveAsToolStripMenuItem.Text = "Manage Application Types";
        // 
        // toolStripSeparator1
        // 
        toolStripSeparator1.Name = "toolStripSeparator1";
        toolStripSeparator1.Size = new System.Drawing.Size(347, 6);
        // 
        // printToolStripMenuItem
        // 
        printToolStripMenuItem.Image = ((System.Drawing.Image)resources.GetObject("printToolStripMenuItem.Image"));
        printToolStripMenuItem.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
        printToolStripMenuItem.ImageTransparentColor = System.Drawing.Color.Magenta;
        printToolStripMenuItem.Name = "printToolStripMenuItem";
        printToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)(System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.P));
        printToolStripMenuItem.Size = new System.Drawing.Size(350, 70);
        printToolStripMenuItem.Text = "Manage Test Types";
        // 
        // toolStripSeparator2
        // 
        toolStripSeparator2.Name = "toolStripSeparator2";
        toolStripSeparator2.Size = new System.Drawing.Size(347, 6);
        // 
        // editToolStripMenuItem
        // 
        editToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { toolStripSeparator3, toolStripSeparator4 });
        editToolStripMenuItem.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)0));
        editToolStripMenuItem.Image = ((System.Drawing.Image)resources.GetObject("editToolStripMenuItem.Image"));
        editToolStripMenuItem.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
        editToolStripMenuItem.Name = "editToolStripMenuItem";
        editToolStripMenuItem.Size = new System.Drawing.Size(139, 77);
        editToolStripMenuItem.Text = "&People";
        editToolStripMenuItem.Click += editToolStripMenuItem_Click;
        // 
        // toolStripSeparator3
        // 
        toolStripSeparator3.Name = "toolStripSeparator3";
        toolStripSeparator3.Size = new System.Drawing.Size(177, 6);
        // 
        // toolStripSeparator4
        // 
        toolStripSeparator4.Name = "toolStripSeparator4";
        toolStripSeparator4.Size = new System.Drawing.Size(177, 6);
        // 
        // newItemToolStripMenuItem
        // 
        newItemToolStripMenuItem.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)0));
        newItemToolStripMenuItem.Image = ((System.Drawing.Image)resources.GetObject("newItemToolStripMenuItem.Image"));
        newItemToolStripMenuItem.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
        newItemToolStripMenuItem.Name = "newItemToolStripMenuItem";
        newItemToolStripMenuItem.Size = new System.Drawing.Size(140, 77);
        newItemToolStripMenuItem.Text = "Drivers";
        // 
        // helpToolStripMenuItem
        // 
        helpToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { contentsToolStripMenuItem, indexToolStripMenuItem, searchToolStripMenuItem, toolStripSeparator5, aboutToolStripMenuItem });
        helpToolStripMenuItem.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)0));
        helpToolStripMenuItem.Image = ((System.Drawing.Image)resources.GetObject("helpToolStripMenuItem.Image"));
        helpToolStripMenuItem.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
        helpToolStripMenuItem.Name = "helpToolStripMenuItem";
        helpToolStripMenuItem.Size = new System.Drawing.Size(127, 77);
        helpToolStripMenuItem.Text = "&Users";
        // 
        // contentsToolStripMenuItem
        // 
        contentsToolStripMenuItem.Name = "contentsToolStripMenuItem";
        contentsToolStripMenuItem.Size = new System.Drawing.Size(148, 26);
        contentsToolStripMenuItem.Text = "&Contents";
        // 
        // indexToolStripMenuItem
        // 
        indexToolStripMenuItem.Name = "indexToolStripMenuItem";
        indexToolStripMenuItem.Size = new System.Drawing.Size(148, 26);
        indexToolStripMenuItem.Text = "&Index";
        // 
        // searchToolStripMenuItem
        // 
        searchToolStripMenuItem.Name = "searchToolStripMenuItem";
        searchToolStripMenuItem.Size = new System.Drawing.Size(148, 26);
        searchToolStripMenuItem.Text = "&Search";
        // 
        // toolStripSeparator5
        // 
        toolStripSeparator5.Name = "toolStripSeparator5";
        toolStripSeparator5.Size = new System.Drawing.Size(145, 6);
        // 
        // aboutToolStripMenuItem
        // 
        aboutToolStripMenuItem.Name = "aboutToolStripMenuItem";
        aboutToolStripMenuItem.Size = new System.Drawing.Size(148, 26);
        aboutToolStripMenuItem.Text = "&About...";
        // 
        // toolsToolStripMenuItem
        // 
        toolsToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { customizeToolStripMenuItem, optionsToolStripMenuItem, signOutToolStripMenuItem });
        toolsToolStripMenuItem.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)0));
        toolsToolStripMenuItem.Image = ((System.Drawing.Image)resources.GetObject("toolsToolStripMenuItem.Image"));
        toolsToolStripMenuItem.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
        toolsToolStripMenuItem.Name = "toolsToolStripMenuItem";
        toolsToolStripMenuItem.Size = new System.Drawing.Size(236, 77);
        toolsToolStripMenuItem.Text = "&account Settings";
        // 
        // customizeToolStripMenuItem
        // 
        customizeToolStripMenuItem.Image = ((System.Drawing.Image)resources.GetObject("customizeToolStripMenuItem.Image"));
        customizeToolStripMenuItem.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
        customizeToolStripMenuItem.Name = "customizeToolStripMenuItem";
        customizeToolStripMenuItem.Size = new System.Drawing.Size(257, 38);
        customizeToolStripMenuItem.Text = "&Current User Info";
        customizeToolStripMenuItem.Click += customizeToolStripMenuItem_Click;
        // 
        // optionsToolStripMenuItem
        // 
        optionsToolStripMenuItem.Image = ((System.Drawing.Image)resources.GetObject("optionsToolStripMenuItem.Image"));
        optionsToolStripMenuItem.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
        optionsToolStripMenuItem.Name = "optionsToolStripMenuItem";
        optionsToolStripMenuItem.Size = new System.Drawing.Size(257, 38);
        optionsToolStripMenuItem.Text = "&Change Password";
        // 
        // signOutToolStripMenuItem
        // 
        signOutToolStripMenuItem.Image = ((System.Drawing.Image)resources.GetObject("signOutToolStripMenuItem.Image"));
        signOutToolStripMenuItem.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
        signOutToolStripMenuItem.Name = "signOutToolStripMenuItem";
        signOutToolStripMenuItem.Size = new System.Drawing.Size(257, 38);
        signOutToolStripMenuItem.Text = "Sign Out";
        signOutToolStripMenuItem.Click += signOutToolStripMenuItem_Click;
        // 
        // pictureBox1
        // 
        pictureBox1.Dock = System.Windows.Forms.DockStyle.Fill;
        pictureBox1.Image = ((System.Drawing.Image)resources.GetObject("pictureBox1.Image"));
        pictureBox1.Location = new System.Drawing.Point(0, 81);
        pictureBox1.Name = "pictureBox1";
        pictureBox1.Size = new System.Drawing.Size(956, 369);
        pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
        pictureBox1.TabIndex = 9;
        pictureBox1.TabStop = false;
        // 
        // newDrivingLicenseToolStripMenuItem
        // 
        newDrivingLicenseToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { localLicenseToolStripMenuItem, internationalLicenseToolStripMenuItem });
        newDrivingLicenseToolStripMenuItem.Image = ((System.Drawing.Image)resources.GetObject("newDrivingLicenseToolStripMenuItem.Image"));
        newDrivingLicenseToolStripMenuItem.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
        newDrivingLicenseToolStripMenuItem.Name = "newDrivingLicenseToolStripMenuItem";
        newDrivingLicenseToolStripMenuItem.Size = new System.Drawing.Size(425, 38);
        newDrivingLicenseToolStripMenuItem.Text = "New Driving License";
        // 
        // renewDrivingLicenseToolStripMenuItem
        // 
        renewDrivingLicenseToolStripMenuItem.Image = ((System.Drawing.Image)resources.GetObject("renewDrivingLicenseToolStripMenuItem.Image"));
        renewDrivingLicenseToolStripMenuItem.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
        renewDrivingLicenseToolStripMenuItem.Name = "renewDrivingLicenseToolStripMenuItem";
        renewDrivingLicenseToolStripMenuItem.Size = new System.Drawing.Size(425, 38);
        renewDrivingLicenseToolStripMenuItem.Text = "Renew Driving License";
        // 
        // replacementForLostOrDamagedLicenseToolStripMenuItem
        // 
        replacementForLostOrDamagedLicenseToolStripMenuItem.Image = ((System.Drawing.Image)resources.GetObject("replacementForLostOrDamagedLicenseToolStripMenuItem.Image"));
        replacementForLostOrDamagedLicenseToolStripMenuItem.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
        replacementForLostOrDamagedLicenseToolStripMenuItem.Name = "replacementForLostOrDamagedLicenseToolStripMenuItem";
        replacementForLostOrDamagedLicenseToolStripMenuItem.Size = new System.Drawing.Size(425, 38);
        replacementForLostOrDamagedLicenseToolStripMenuItem.Text = "Replacement for Lost or Damaged License";
        // 
        // releaseDetainedDrivingLicenseToolStripMenuItem
        // 
        releaseDetainedDrivingLicenseToolStripMenuItem.Image = ((System.Drawing.Image)resources.GetObject("releaseDetainedDrivingLicenseToolStripMenuItem.Image"));
        releaseDetainedDrivingLicenseToolStripMenuItem.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
        releaseDetainedDrivingLicenseToolStripMenuItem.Name = "releaseDetainedDrivingLicenseToolStripMenuItem";
        releaseDetainedDrivingLicenseToolStripMenuItem.Size = new System.Drawing.Size(425, 38);
        releaseDetainedDrivingLicenseToolStripMenuItem.Text = "Release Detained Driving License";
        // 
        // retakeTestToolStripMenuItem
        // 
        retakeTestToolStripMenuItem.Image = ((System.Drawing.Image)resources.GetObject("retakeTestToolStripMenuItem.Image"));
        retakeTestToolStripMenuItem.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
        retakeTestToolStripMenuItem.Name = "retakeTestToolStripMenuItem";
        retakeTestToolStripMenuItem.Size = new System.Drawing.Size(425, 38);
        retakeTestToolStripMenuItem.Text = "Retake Test";
        // 
        // localLicenseToolStripMenuItem
        // 
        localLicenseToolStripMenuItem.Image = ((System.Drawing.Image)resources.GetObject("localLicenseToolStripMenuItem.Image"));
        localLicenseToolStripMenuItem.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
        localLicenseToolStripMenuItem.Name = "localLicenseToolStripMenuItem";
        localLicenseToolStripMenuItem.Size = new System.Drawing.Size(262, 38);
        localLicenseToolStripMenuItem.Text = "Local License";
        // 
        // internationalLicenseToolStripMenuItem
        // 
        internationalLicenseToolStripMenuItem.Image = ((System.Drawing.Image)resources.GetObject("internationalLicenseToolStripMenuItem.Image"));
        internationalLicenseToolStripMenuItem.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
        internationalLicenseToolStripMenuItem.Name = "internationalLicenseToolStripMenuItem";
        internationalLicenseToolStripMenuItem.Size = new System.Drawing.Size(262, 38);
        internationalLicenseToolStripMenuItem.Text = "International License";
        // 
        // manageDetainedLicensesToolStripMenuItem
        // 
        manageDetainedLicensesToolStripMenuItem.Image = ((System.Drawing.Image)resources.GetObject("manageDetainedLicensesToolStripMenuItem.Image"));
        manageDetainedLicensesToolStripMenuItem.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
        manageDetainedLicensesToolStripMenuItem.Name = "manageDetainedLicensesToolStripMenuItem";
        manageDetainedLicensesToolStripMenuItem.Size = new System.Drawing.Size(300, 38);
        manageDetainedLicensesToolStripMenuItem.Text = "Manage Detained Licenses";
        // 
        // detainLicenseToolStripMenuItem
        // 
        detainLicenseToolStripMenuItem.Image = ((System.Drawing.Image)resources.GetObject("detainLicenseToolStripMenuItem.Image"));
        detainLicenseToolStripMenuItem.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
        detainLicenseToolStripMenuItem.Name = "detainLicenseToolStripMenuItem";
        detainLicenseToolStripMenuItem.Size = new System.Drawing.Size(300, 38);
        detainLicenseToolStripMenuItem.Text = "Detain License";
        // 
        // releaseDetainedLicenseToolStripMenuItem
        // 
        releaseDetainedLicenseToolStripMenuItem.Image = ((System.Drawing.Image)resources.GetObject("releaseDetainedLicenseToolStripMenuItem.Image"));
        releaseDetainedLicenseToolStripMenuItem.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
        releaseDetainedLicenseToolStripMenuItem.Name = "releaseDetainedLicenseToolStripMenuItem";
        releaseDetainedLicenseToolStripMenuItem.Size = new System.Drawing.Size(300, 38);
        releaseDetainedLicenseToolStripMenuItem.Text = "Release Detained License";
        // 
        // Form1
        // 
        AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        BackColor = System.Drawing.Color.White;
        ClientSize = new System.Drawing.Size(956, 450);
        Controls.Add(pictureBox1);
        Controls.Add(menuStrip1);
        StartPosition = System.Windows.Forms.FormStartPosition.WindowsDefaultBounds;
        Text = "Form1";
        WindowState = System.Windows.Forms.FormWindowState.Maximized;
        menuStrip1.ResumeLayout(false);
        menuStrip1.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
        ResumeLayout(false);
    }

    private System.Windows.Forms.ToolStripMenuItem releaseDetainedLicenseToolStripMenuItem;

    private System.Windows.Forms.ToolStripMenuItem detainLicenseToolStripMenuItem;

    private System.Windows.Forms.ToolStripMenuItem manageDetainedLicensesToolStripMenuItem;

    private System.Windows.Forms.ToolStripMenuItem internationalLicenseToolStripMenuItem;

    private System.Windows.Forms.ToolStripMenuItem localLicenseToolStripMenuItem;

    private System.Windows.Forms.ToolStripMenuItem retakeTestToolStripMenuItem;

    private System.Windows.Forms.ToolStripMenuItem releaseDetainedDrivingLicenseToolStripMenuItem;

    private System.Windows.Forms.ToolStripMenuItem replacementForLostOrDamagedLicenseToolStripMenuItem;

    private System.Windows.Forms.ToolStripMenuItem renewDrivingLicenseToolStripMenuItem;

    private System.Windows.Forms.ToolStripMenuItem newDrivingLicenseToolStripMenuItem;

    private System.Windows.Forms.PictureBox pictureBox1;

    private System.Windows.Forms.ToolStripMenuItem signOutToolStripMenuItem;

    private System.Windows.Forms.ToolStripMenuItem fileToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem newToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem openToolStripMenuItem;
    private System.Windows.Forms.ToolStripSeparator toolStripSeparator;
    private System.Windows.Forms.ToolStripMenuItem saveToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem saveAsToolStripMenuItem;
    private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
    private System.Windows.Forms.ToolStripMenuItem printToolStripMenuItem;
    private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
    private System.Windows.Forms.ToolStripMenuItem editToolStripMenuItem;
    private System.Windows.Forms.ToolStripSeparator toolStripSeparator3;
    private System.Windows.Forms.ToolStripSeparator toolStripSeparator4;
    private System.Windows.Forms.ToolStripMenuItem toolsToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem customizeToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem optionsToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem helpToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem contentsToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem indexToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem searchToolStripMenuItem;
    private System.Windows.Forms.ToolStripSeparator toolStripSeparator5;
    private System.Windows.Forms.ToolStripMenuItem aboutToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem newItemToolStripMenuItem;

    private System.Windows.Forms.MenuStrip menuStrip1;

    #endregion
}