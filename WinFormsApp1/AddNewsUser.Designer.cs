using System.ComponentModel;

namespace WinFormsApp1;

partial class AddNewsUser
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
        label1 = new System.Windows.Forms.Label();
        tabControl1 = new System.Windows.Forms.TabControl();
        tabPage1 = new System.Windows.Forms.TabPage();
        button3 = new System.Windows.Forms.Button();
        button2 = new System.Windows.Forms.Button();
        button1 = new System.Windows.Forms.Button();
        tabPage2 = new System.Windows.Forms.TabPage();
        label6 = new System.Windows.Forms.Label();
        checkBox1 = new System.Windows.Forms.CheckBox();
        button4 = new System.Windows.Forms.Button();
        button5 = new System.Windows.Forms.Button();
        textBox4 = new System.Windows.Forms.TextBox();
        textBox3 = new System.Windows.Forms.TextBox();
        textBox2 = new System.Windows.Forms.TextBox();
        textBox1 = new System.Windows.Forms.TextBox();
        label5 = new System.Windows.Forms.Label();
        label4 = new System.Windows.Forms.Label();
        label3 = new System.Windows.Forms.Label();
        label2 = new System.Windows.Forms.Label();
        errorProvider1 = new System.Windows.Forms.ErrorProvider(components);
        tabControl1.SuspendLayout();
        tabPage1.SuspendLayout();
        tabPage2.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
        SuspendLayout();
        // 
        // label1
        // 
        label1.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)0));
        label1.ForeColor = System.Drawing.Color.Red;
        label1.Location = new System.Drawing.Point(256, 19);
        label1.Name = "label1";
        label1.Size = new System.Drawing.Size(234, 79);
        label1.TabIndex = 0;
        label1.Text = "Add New User";
        // 
        // tabControl1
        // 
        tabControl1.Controls.Add(tabPage1);
        tabControl1.Controls.Add(tabPage2);
        tabControl1.Location = new System.Drawing.Point(1, 109);
        tabControl1.Name = "tabControl1";
        tabControl1.SelectedIndex = 0;
        tabControl1.Size = new System.Drawing.Size(797, 341);
        tabControl1.TabIndex = 1;
        // 
        // tabPage1
        // 
        tabPage1.Controls.Add(button3);
        tabPage1.Controls.Add(button2);
        tabPage1.Controls.Add(button1);
        tabPage1.Location = new System.Drawing.Point(4, 24);
        tabPage1.Name = "tabPage1";
        tabPage1.Padding = new System.Windows.Forms.Padding(3);
        tabPage1.Size = new System.Drawing.Size(789, 313);
        tabPage1.TabIndex = 0;
        tabPage1.Text = "Personal info";
        tabPage1.UseVisualStyleBackColor = true;
        tabPage1.Click += tabPage1_Click;
        // 
        // button3
        // 
        button3.BackColor = System.Drawing.Color.White;
        button3.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
        button3.Location = new System.Drawing.Point(625, 206);
        button3.Name = "button3";
        button3.Size = new System.Drawing.Size(112, 31);
        button3.TabIndex = 2;
        button3.Text = "Next";
        button3.TextImageRelation = System.Windows.Forms.TextImageRelation.TextBeforeImage;
        button3.UseMnemonic = false;
        button3.UseVisualStyleBackColor = false;
        button3.Click += button3_Click;
        // 
        // button2
        // 
        button2.BackColor = System.Drawing.Color.White;
        button2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
        button2.Location = new System.Drawing.Point(625, 259);
        button2.Name = "button2";
        button2.Size = new System.Drawing.Size(112, 31);
        button2.TabIndex = 1;
        button2.Text = "Save";
        button2.TextImageRelation = System.Windows.Forms.TextImageRelation.TextBeforeImage;
        button2.UseMnemonic = false;
        button2.UseVisualStyleBackColor = false;
        // 
        // button1
        // 
        button1.BackColor = System.Drawing.Color.White;
        button1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
        button1.Location = new System.Drawing.Point(479, 259);
        button1.Name = "button1";
        button1.Size = new System.Drawing.Size(112, 31);
        button1.TabIndex = 0;
        button1.Text = "Close";
        button1.TextImageRelation = System.Windows.Forms.TextImageRelation.TextBeforeImage;
        button1.UseMnemonic = false;
        button1.UseVisualStyleBackColor = false;
        // 
        // tabPage2
        // 
        tabPage2.Controls.Add(label6);
        tabPage2.Controls.Add(checkBox1);
        tabPage2.Controls.Add(button4);
        tabPage2.Controls.Add(button5);
        tabPage2.Controls.Add(textBox4);
        tabPage2.Controls.Add(textBox3);
        tabPage2.Controls.Add(textBox2);
        tabPage2.Controls.Add(textBox1);
        tabPage2.Controls.Add(label5);
        tabPage2.Controls.Add(label4);
        tabPage2.Controls.Add(label3);
        tabPage2.Controls.Add(label2);
        tabPage2.Location = new System.Drawing.Point(4, 24);
        tabPage2.Name = "tabPage2";
        tabPage2.Padding = new System.Windows.Forms.Padding(3);
        tabPage2.Size = new System.Drawing.Size(789, 313);
        tabPage2.TabIndex = 1;
        tabPage2.Text = "LoginInfo";
        tabPage2.UseVisualStyleBackColor = true;
        // 
        // label6
        // 
        label6.Location = new System.Drawing.Point(181, 191);
        label6.Name = "label6";
        label6.Size = new System.Drawing.Size(110, 26);
        label6.TabIndex = 11;
        label6.Text = "Is Active";
        // 
        // checkBox1
        // 
        checkBox1.Location = new System.Drawing.Point(153, 191);
        checkBox1.Name = "checkBox1";
        checkBox1.Size = new System.Drawing.Size(14, 17);
        checkBox1.TabIndex = 10;
        checkBox1.Text = "checkBox1";
        checkBox1.UseVisualStyleBackColor = true;
        // 
        // button4
        // 
        button4.BackColor = System.Drawing.Color.White;
        button4.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
        button4.Location = new System.Drawing.Point(619, 265);
        button4.Name = "button4";
        button4.Size = new System.Drawing.Size(112, 31);
        button4.TabIndex = 9;
        button4.Text = "Save";
        button4.TextImageRelation = System.Windows.Forms.TextImageRelation.TextBeforeImage;
        button4.UseMnemonic = false;
        button4.UseVisualStyleBackColor = false;
        button4.Click += button4_Click_1;
        // 
        // button5
        // 
        button5.BackColor = System.Drawing.Color.White;
        button5.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
        button5.Location = new System.Drawing.Point(473, 265);
        button5.Name = "button5";
        button5.Size = new System.Drawing.Size(112, 31);
        button5.TabIndex = 8;
        button5.Text = "Close";
        button5.TextImageRelation = System.Windows.Forms.TextImageRelation.TextBeforeImage;
        button5.UseMnemonic = false;
        button5.UseVisualStyleBackColor = false;
        // 
        // textBox4
        // 
        textBox4.Location = new System.Drawing.Point(156, 142);
        textBox4.Multiline = true;
        textBox4.Name = "textBox4";
        textBox4.PasswordChar = '*';
        textBox4.Size = new System.Drawing.Size(136, 28);
        textBox4.TabIndex = 7;
        // 
        // textBox3
        // 
        textBox3.Location = new System.Drawing.Point(105, 108);
        textBox3.Multiline = true;
        textBox3.Name = "textBox3";
        textBox3.Size = new System.Drawing.Size(136, 28);
        textBox3.TabIndex = 6;
        // 
        // textBox2
        // 
        textBox2.Location = new System.Drawing.Point(105, 66);
        textBox2.Multiline = true;
        textBox2.Name = "textBox2";
        textBox2.Size = new System.Drawing.Size(136, 28);
        textBox2.TabIndex = 5;
        // 
        // textBox1
        // 
        textBox1.Location = new System.Drawing.Point(105, 26);
        textBox1.Name = "textBox1";
        textBox1.Size = new System.Drawing.Size(62, 23);
        textBox1.TabIndex = 4;
        textBox1.Text = "???";
        // 
        // label5
        // 
        label5.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)0));
        label5.Location = new System.Drawing.Point(7, 147);
        label5.Name = "label5";
        label5.Size = new System.Drawing.Size(160, 41);
        label5.TabIndex = 3;
        label5.Text = "Confirm Password:";
        // 
        // label4
        // 
        label4.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)0));
        label4.Location = new System.Drawing.Point(7, 66);
        label4.Name = "label4";
        label4.Size = new System.Drawing.Size(107, 28);
        label4.TabIndex = 2;
        label4.Text = "UserName:";
        // 
        // label3
        // 
        label3.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)0));
        label3.Location = new System.Drawing.Point(7, 108);
        label3.Name = "label3";
        label3.Size = new System.Drawing.Size(83, 28);
        label3.TabIndex = 1;
        label3.Text = "Password:";
        // 
        // label2
        // 
        label2.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)0));
        label2.Location = new System.Drawing.Point(7, 26);
        label2.Name = "label2";
        label2.Size = new System.Drawing.Size(83, 28);
        label2.TabIndex = 0;
        label2.Text = "UserId:";
        // 
        // errorProvider1
        // 
        errorProvider1.ContainerControl = this;
        // 
        // AddNewsUser
        // 
        AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        ClientSize = new System.Drawing.Size(800, 450);
        Controls.Add(tabControl1);
        Controls.Add(label1);
        Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
        Text = "AddNewsUser";
        Load += AddNewsUser_Load;
        tabControl1.ResumeLayout(false);
        tabPage1.ResumeLayout(false);
        tabPage2.ResumeLayout(false);
        tabPage2.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
        ResumeLayout(false);
    }

    private System.Windows.Forms.ErrorProvider errorProvider1;

    private System.Windows.Forms.Label label6;

    private System.Windows.Forms.CheckBox checkBox1;

    private System.Windows.Forms.Button button4;
    private System.Windows.Forms.Button button5;

    private System.Windows.Forms.TextBox textBox3;
    private System.Windows.Forms.TextBox textBox4;

    private System.Windows.Forms.TextBox textBox1;
    private System.Windows.Forms.TextBox textBox2;

    private System.Windows.Forms.Label label5;

    private System.Windows.Forms.Label label3;
    private System.Windows.Forms.Label label4;

    private System.Windows.Forms.Label label2;

    private System.Windows.Forms.Button button3;

    private System.Windows.Forms.Button button2;

    private System.Windows.Forms.Button button1;

    private System.Windows.Forms.TabControl tabControl1;
    private System.Windows.Forms.TabPage tabPage1;
    private System.Windows.Forms.TabPage tabPage2;

    private System.Windows.Forms.Label label1;

    #endregion
}