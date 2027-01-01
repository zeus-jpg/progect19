using System.ComponentModel;

namespace WinFormsApp1.PersonalInfo;

partial class frmShowPersonInfo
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
        System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmShowPersonInfo));
        userControl11 = new WinFormsApp1.UserControl1();
        label1 = new System.Windows.Forms.Label();
        button1 = new System.Windows.Forms.Button();
        SuspendLayout();
        // 
        // userControl11
        // 
        userControl11.BackColor = System.Drawing.Color.White;
        userControl11.Location = new System.Drawing.Point(12, 72);
        userControl11.Name = "userControl11";
        userControl11.Size = new System.Drawing.Size(770, 350);
        userControl11.TabIndex = 0;
        userControl11.Load += userControl11_Load;
        // 
        // label1
        // 
        label1.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)0));
        label1.ForeColor = System.Drawing.Color.Red;
        label1.Location = new System.Drawing.Point(234, 15);
        label1.Name = "label1";
        label1.Size = new System.Drawing.Size(390, 54);
        label1.TabIndex = 1;
        label1.Text = "Persone Details";
        // 
        // button1
        // 
        button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        button1.Image = ((System.Drawing.Image)resources.GetObject("button1.Image"));
        button1.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
        button1.Location = new System.Drawing.Point(609, 378);
        button1.Name = "button1";
        button1.Size = new System.Drawing.Size(123, 28);
        button1.TabIndex = 2;
        button1.Text = "Close";
        button1.UseVisualStyleBackColor = true;
        button1.Click += button1_Click;
        // 
        // frmShowPersonInfo
        // 
        AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        BackColor = System.Drawing.Color.White;
        ClientSize = new System.Drawing.Size(800, 450);
        Controls.Add(button1);
        Controls.Add(label1);
        Controls.Add(userControl11);
        FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
        Text = "Person Details";
        Load += frmShowPersonInfo_Load;
        ResumeLayout(false);
    }

    private System.Windows.Forms.Button button1;

    private System.Windows.Forms.Label label1;

    #endregion

    private WinFormsApp1.UserControl1 userControl11;
}