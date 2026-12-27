using System.ComponentModel;

namespace WinFormsApp1;

partial class loginUser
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
        System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(loginUser));
        lable1 = new System.Windows.Forms.Label();
        pictureBox1 = new System.Windows.Forms.PictureBox();
        label1 = new System.Windows.Forms.Label();
        label2 = new System.Windows.Forms.Label();
        textBox1 = new System.Windows.Forms.TextBox();
        textBox2 = new System.Windows.Forms.TextBox();
        label3 = new System.Windows.Forms.Label();
        checkBox1 = new System.Windows.Forms.CheckBox();
        button1 = new System.Windows.Forms.Button();
        ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
        SuspendLayout();
        // 
        // lable1
        // 
        lable1.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)0));
        lable1.Location = new System.Drawing.Point(455, 9);
        lable1.Name = "lable1";
        lable1.Size = new System.Drawing.Size(269, 47);
        lable1.TabIndex = 0;
        lable1.Text = "Login to your account";
        // 
        // pictureBox1
        // 
        pictureBox1.Image = ((System.Drawing.Image)resources.GetObject("pictureBox1.Image"));
        pictureBox1.Location = new System.Drawing.Point(2, -15);
        pictureBox1.Name = "pictureBox1";
        pictureBox1.Size = new System.Drawing.Size(373, 470);
        pictureBox1.TabIndex = 1;
        pictureBox1.TabStop = false;
        // 
        // label1
        // 
        label1.Font = new System.Drawing.Font("Segoe UI Semibold", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)0));
        label1.Location = new System.Drawing.Point(381, 96);
        label1.Name = "label1";
        label1.Size = new System.Drawing.Size(104, 26);
        label1.TabIndex = 2;
        label1.Text = "UserName:";
        // 
        // label2
        // 
        label2.Font = new System.Drawing.Font("Segoe UI Semibold", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)0));
        label2.Location = new System.Drawing.Point(381, 144);
        label2.Name = "label2";
        label2.Size = new System.Drawing.Size(104, 26);
        label2.TabIndex = 3;
        label2.Text = "Password:";
        // 
        // textBox1
        // 
        textBox1.ForeColor = System.Drawing.Color.Black;
        textBox1.Location = new System.Drawing.Point(467, 96);
        textBox1.Name = "textBox1";
        textBox1.ScrollBars = System.Windows.Forms.ScrollBars.Horizontal;
        textBox1.Size = new System.Drawing.Size(161, 23);
        textBox1.TabIndex = 4;
      
        // 
        // textBox2
        // 
        textBox2.ForeColor = System.Drawing.Color.Black;
        textBox2.Location = new System.Drawing.Point(467, 145);
        textBox2.Name = "textBox2";
        textBox2.ScrollBars = System.Windows.Forms.ScrollBars.Horizontal;
        textBox2.Size = new System.Drawing.Size(161, 23);
        textBox2.TabIndex = 5;
        // 
        // label3
        // 
        label3.Font = new System.Drawing.Font("Segoe UI Semibold", 7F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)0));
        label3.Location = new System.Drawing.Point(470, 173);
        label3.Name = "label3";
        label3.Size = new System.Drawing.Size(132, 23);
        label3.TabIndex = 6;
        label3.Text = "Remember Me";
        // 
        // checkBox1
        // 
        checkBox1.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
        checkBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
        checkBox1.FlatAppearance.BorderColor = System.Drawing.Color.Black;
        checkBox1.Location = new System.Drawing.Point(457, 174);
        checkBox1.Name = "checkBox1";
        checkBox1.Size = new System.Drawing.Size(10, 10);
        checkBox1.TabIndex = 7;
        checkBox1.Text = "checkBox1";
        checkBox1.UseVisualStyleBackColor = false;
        // 
        // button1
        // 
        button1.Image = ((System.Drawing.Image)resources.GetObject("button1.Image"));
        button1.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
        button1.Location = new System.Drawing.Point(573, 197);
        button1.Name = "button1";
        button1.Size = new System.Drawing.Size(111, 34);
        button1.TabIndex = 8;
        button1.Text = "login";
        button1.UseVisualStyleBackColor = true;
        button1.Click += button1_Click;
        // 
        // loginUser
        // 
        AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        ClientSize = new System.Drawing.Size(800, 450);
        Controls.Add(button1);
        Controls.Add(checkBox1);
        Controls.Add(label3);
        Controls.Add(textBox2);
        Controls.Add(textBox1);
        Controls.Add(label2);
        Controls.Add(label1);
        Controls.Add(pictureBox1);
        Controls.Add(lable1);
        ForeColor = System.Drawing.SystemColors.ControlText;
        Text = "loginUser";
        ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    private System.Windows.Forms.Button button1;

    private System.Windows.Forms.CheckBox checkBox1;

    private System.Windows.Forms.TextBox textBox2;
    private System.Windows.Forms.Label label3;

    private System.Windows.Forms.Label label2;
    private System.Windows.Forms.TextBox textBox1;

    private System.Windows.Forms.Label label1;

    private System.Windows.Forms.PictureBox pictureBox1;

    private System.Windows.Forms.Label lable1;

    #endregion
}