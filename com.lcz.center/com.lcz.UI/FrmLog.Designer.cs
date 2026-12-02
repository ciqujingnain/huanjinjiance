namespace com.lcz.UI
{
    partial class FrmLog
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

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
            ID = new Label();
            IDinput = new TextBox();
            LogIn = new Button();
            password = new Label();
            PasswordInput = new TextBox();
            pictureBox1 = new PictureBox();
            Errortext = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // ID
            // 
            ID.AutoSize = true;
            ID.Location = new Point(354, 146);
            ID.Name = "ID";
            ID.Size = new Size(46, 24);
            ID.TabIndex = 0;
            ID.Text = "账号";
            ID.Click += label1_Click;
            // 
            // IDinput
            // 
            IDinput.Location = new Point(466, 146);
            IDinput.Name = "IDinput";
            IDinput.Size = new Size(150, 30);
            IDinput.TabIndex = 1;
            // 
            // LogIn
            // 
            LogIn.AllowDrop = true;
            LogIn.Location = new Point(288, 327);
            LogIn.Name = "LogIn";
            LogIn.Size = new Size(112, 34);
            LogIn.TabIndex = 2;
            LogIn.Text = "登录";
            LogIn.UseVisualStyleBackColor = true;
            LogIn.Click += button1_Click;
            // 
            // password
            // 
            password.AutoSize = true;
            password.Location = new Point(354, 245);
            password.Name = "password";
            password.Size = new Size(46, 24);
            password.TabIndex = 3;
            password.Text = "密码";
            // 
            // PasswordInput
            // 
            PasswordInput.Location = new Point(466, 239);
            PasswordInput.Name = "PasswordInput";
            PasswordInput.Size = new Size(150, 30);
            PasswordInput.TabIndex = 1;
            PasswordInput.UseSystemPasswordChar = true;
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(81, 146);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(189, 123);
            pictureBox1.TabIndex = 4;
            pictureBox1.TabStop = false;
            // 
            // Errortext
            // 
            Errortext.AutoSize = true;
            Errortext.BackColor = Color.WhiteSmoke;
            Errortext.ForeColor = Color.Red;
            Errortext.Location = new Point(324, 397);
            Errortext.Name = "Errortext";
            Errortext.Size = new Size(46, 24);
            Errortext.TabIndex = 5;
            Errortext.Text = "例子";
            // 
            // FrmLog
            // 
            AcceptButton = LogIn;
            AutoScaleDimensions = new SizeF(11F, 24F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 481);
            Controls.Add(Errortext);
            Controls.Add(pictureBox1);
            Controls.Add(password);
            Controls.Add(LogIn);
            Controls.Add(PasswordInput);
            Controls.Add(IDinput);
            Controls.Add(ID);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FrmLog";
            Text = "机房环境与能耗监控系统";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label ID;
        private TextBox IDinput;
        private Button LogIn;
        private Label password;
        private TextBox PasswordInput;
        private PictureBox pictureBox1;
        private Label Errortext;
    }
}