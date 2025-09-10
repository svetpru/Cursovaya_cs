namespace ver2
{
    partial class Register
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Register));
            logInbtn = new Button();
            login_textBox = new TextBox();
            pass_textBox = new TextBox();
            backbtn = new Button();
            topbtn = new Button();
            SuspendLayout();
            // 
            // logInbtn
            // 
            logInbtn.FlatAppearance.BorderSize = 0;
            logInbtn.FlatStyle = FlatStyle.Flat;
            logInbtn.Font = new Font("Sylfaen", 11F);
            logInbtn.ForeColor = Color.SeaShell;
            logInbtn.Image = Properties.Resources.кнопк_130_50;
            logInbtn.Location = new Point(90, 183);
            logInbtn.Name = "logInbtn";
            logInbtn.Size = new Size(130, 50);
            logInbtn.TabIndex = 0;
            logInbtn.Text = "Войти";
            logInbtn.UseVisualStyleBackColor = true;
            logInbtn.Click += logInbtn_Click;
            // 
            // login_textBox
            // 
            login_textBox.Font = new Font("Sylfaen", 11F);
            login_textBox.ForeColor = SystemColors.WindowFrame;
            login_textBox.Location = new Point(80, 88);
            login_textBox.Name = "login_textBox";
            login_textBox.Size = new Size(153, 27);
            login_textBox.TabIndex = 1;
            login_textBox.Text = "Имя пользователя";
            login_textBox.Click += textBox_Click;
            // 
            // pass_textBox
            // 
            pass_textBox.Font = new Font("Sylfaen", 11F);
            pass_textBox.ForeColor = SystemColors.WindowFrame;
            pass_textBox.Location = new Point(80, 137);
            pass_textBox.Name = "pass_textBox";
            pass_textBox.Size = new Size(153, 27);
            pass_textBox.TabIndex = 2;
            pass_textBox.Text = "Пароль";
            pass_textBox.Click += textBox_Click;
            // 
            // backbtn
            // 
            backbtn.BackColor = SystemColors.Desktop;
            backbtn.BackgroundImage = Properties.Resources.кнопк_назад;
            backbtn.BackgroundImageLayout = ImageLayout.Center;
            backbtn.FlatStyle = FlatStyle.Flat;
            backbtn.Location = new Point(12, 12);
            backbtn.Name = "backbtn";
            backbtn.Size = new Size(26, 24);
            backbtn.TabIndex = 3;
            backbtn.UseVisualStyleBackColor = false;
            backbtn.Click += backbtn_Click;
            // 
            // topbtn
            // 
            topbtn.BackColor = SystemColors.Desktop;
            topbtn.BackgroundImage = Properties.Resources.кнопк_топ;
            topbtn.BackgroundImageLayout = ImageLayout.Center;
            topbtn.FlatStyle = FlatStyle.Flat;
            topbtn.Location = new Point(272, 12);
            topbtn.Name = "topbtn";
            topbtn.Size = new Size(26, 24);
            topbtn.TabIndex = 4;
            topbtn.UseVisualStyleBackColor = false;
            topbtn.Click += topbtn_Click;
            // 
            // Register
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Desktop;
            ClientSize = new Size(310, 269);
            ControlBox = false;
            Controls.Add(topbtn);
            Controls.Add(backbtn);
            Controls.Add(pass_textBox);
            Controls.Add(login_textBox);
            Controls.Add(logInbtn);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "Register";
            SizeGripStyle = SizeGripStyle.Hide;
            Text = "Вход";
            Click += Register_Click;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button logInbtn;
        private TextBox login_textBox;
        private TextBox pass_textBox;
        private Button backbtn;
        private Button topbtn;
    }
}
