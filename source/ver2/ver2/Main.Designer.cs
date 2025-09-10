using System.Drawing.Drawing2D;

namespace ver2
{
    partial class Main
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Main));
            backbtn = new Button();
            button14 = new Button();
            button15 = new Button();
            button13 = new Button();
            button16 = new Button();
            button11 = new Button();
            button10 = new Button();
            button9 = new Button();
            button8 = new Button();
            button7 = new Button();
            button6 = new Button();
            button5 = new Button();
            button12 = new Button();
            button4 = new Button();
            button3 = new Button();
            button2 = new Button();
            button1 = new Button();
            shuffleButton = new Button();
            reloadButton = new Button();
            settingsbtn = new Button();
            time_lbl = new Label();
            moves_lbl = new Label();
            record_lbl = new Label();
            timer = new System.Windows.Forms.Timer(components);
            lvl_lbl = new Label();
            SuspendLayout();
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
            backbtn.TabIndex = 0;
            backbtn.UseVisualStyleBackColor = false;
            backbtn.Click += back;
            // 
            // button14
            // 
            button14.BackColor = SystemColors.Desktop;
            button14.BackgroundImage = Properties.Resources.фишка;
            button14.BackgroundImageLayout = ImageLayout.Center;
            button14.Cursor = Cursors.Hand;
            button14.FlatStyle = FlatStyle.Flat;
            button14.Font = new Font("Tahoma", 15.75F);
            button14.Location = new Point(117, 345);
            button14.Name = "button14";
            button14.Size = new Size(68, 68);
            button14.TabIndex = 13;
            button14.Text = "14";
            button14.UseVisualStyleBackColor = false;
            button14.Click += button_Click;
            // 
            // button15
            // 
            button15.BackColor = SystemColors.Desktop;
            button15.BackgroundImage = Properties.Resources.фишка;
            button15.BackgroundImageLayout = ImageLayout.Center;
            button15.Cursor = Cursors.Hand;
            button15.FlatStyle = FlatStyle.Flat;
            button15.Font = new Font("Tahoma", 15.75F);
            button15.Location = new Point(191, 345);
            button15.Name = "button15";
            button15.Size = new Size(68, 68);
            button15.TabIndex = 12;
            button15.Text = "15";
            button15.UseVisualStyleBackColor = false;
            button15.Click += button_Click;
            // 
            // button13
            // 
            button13.BackColor = SystemColors.Desktop;
            button13.BackgroundImage = Properties.Resources.фишка;
            button13.BackgroundImageLayout = ImageLayout.Center;
            button13.Cursor = Cursors.Hand;
            button13.FlatStyle = FlatStyle.Flat;
            button13.Font = new Font("Tahoma", 15.75F);
            button13.Location = new Point(43, 345);
            button13.Name = "button13";
            button13.Size = new Size(68, 68);
            button13.TabIndex = 14;
            button13.Text = "13";
            button13.UseVisualStyleBackColor = false;
            button13.Click += button_Click;
            // 
            // button16
            // 
            button16.BackColor = SystemColors.Desktop;
            button16.FlatStyle = FlatStyle.Flat;
            button16.Font = new Font("Tahoma", 15.75F);
            button16.Location = new Point(265, 345);
            button16.Name = "button16";
            button16.Size = new Size(68, 68);
            button16.TabIndex = 15;
            button16.UseVisualStyleBackColor = false;
            button16.Click += button_Click;
            // 
            // button11
            // 
            button11.BackColor = SystemColors.Desktop;
            button11.BackgroundImage = Properties.Resources.фишка;
            button11.BackgroundImageLayout = ImageLayout.Center;
            button11.Cursor = Cursors.Hand;
            button11.FlatStyle = FlatStyle.Flat;
            button11.Font = new Font("Tahoma", 15.75F);
            button11.Location = new Point(191, 271);
            button11.Name = "button11";
            button11.Size = new Size(68, 68);
            button11.TabIndex = 9;
            button11.Text = "11";
            button11.UseVisualStyleBackColor = false;
            button11.Click += button_Click;
            // 
            // button10
            // 
            button10.BackColor = SystemColors.Desktop;
            button10.BackgroundImage = Properties.Resources.фишка;
            button10.BackgroundImageLayout = ImageLayout.Center;
            button10.Cursor = Cursors.Hand;
            button10.FlatStyle = FlatStyle.Flat;
            button10.Font = new Font("Tahoma", 15.75F);
            button10.Location = new Point(117, 271);
            button10.Name = "button10";
            button10.Size = new Size(68, 68);
            button10.TabIndex = 10;
            button10.Text = "10";
            button10.UseVisualStyleBackColor = false;
            button10.Click += button_Click;
            // 
            // button9
            // 
            button9.BackColor = SystemColors.Desktop;
            button9.BackgroundImage = Properties.Resources.фишка;
            button9.BackgroundImageLayout = ImageLayout.Center;
            button9.Cursor = Cursors.Hand;
            button9.FlatStyle = FlatStyle.Flat;
            button9.Font = new Font("Tahoma", 15.75F);
            button9.Location = new Point(43, 271);
            button9.Name = "button9";
            button9.Size = new Size(68, 68);
            button9.TabIndex = 11;
            button9.Text = "9";
            button9.UseVisualStyleBackColor = false;
            button9.Click += button_Click;
            // 
            // button8
            // 
            button8.BackColor = SystemColors.Desktop;
            button8.BackgroundImage = Properties.Resources.фишка;
            button8.BackgroundImageLayout = ImageLayout.Center;
            button8.Cursor = Cursors.Hand;
            button8.FlatStyle = FlatStyle.Flat;
            button8.Font = new Font("Tahoma", 15.75F);
            button8.Location = new Point(265, 197);
            button8.Name = "button8";
            button8.Size = new Size(68, 68);
            button8.TabIndex = 4;
            button8.Text = "8";
            button8.UseVisualStyleBackColor = false;
            button8.Click += button_Click;
            // 
            // button7
            // 
            button7.BackColor = SystemColors.Desktop;
            button7.BackgroundImage = Properties.Resources.фишка;
            button7.BackgroundImageLayout = ImageLayout.Center;
            button7.Cursor = Cursors.Hand;
            button7.FlatStyle = FlatStyle.Flat;
            button7.Font = new Font("Tahoma", 15.75F);
            button7.Location = new Point(191, 197);
            button7.Name = "button7";
            button7.Size = new Size(68, 68);
            button7.TabIndex = 5;
            button7.Text = "7";
            button7.UseVisualStyleBackColor = false;
            button7.Click += button_Click;
            // 
            // button6
            // 
            button6.BackColor = SystemColors.Desktop;
            button6.BackgroundImage = Properties.Resources.фишка;
            button6.BackgroundImageLayout = ImageLayout.Center;
            button6.Cursor = Cursors.Hand;
            button6.FlatStyle = FlatStyle.Flat;
            button6.Font = new Font("Tahoma", 15.75F);
            button6.Location = new Point(117, 197);
            button6.Name = "button6";
            button6.Size = new Size(68, 68);
            button6.TabIndex = 6;
            button6.Text = "6";
            button6.UseVisualStyleBackColor = false;
            button6.Click += button_Click;
            // 
            // button5
            // 
            button5.BackColor = SystemColors.Desktop;
            button5.BackgroundImage = Properties.Resources.фишка;
            button5.BackgroundImageLayout = ImageLayout.Center;
            button5.Cursor = Cursors.Hand;
            button5.FlatStyle = FlatStyle.Flat;
            button5.Font = new Font("Tahoma", 15.75F);
            button5.Location = new Point(43, 197);
            button5.Name = "button5";
            button5.Size = new Size(68, 68);
            button5.TabIndex = 7;
            button5.Text = "5";
            button5.UseVisualStyleBackColor = false;
            button5.Click += button_Click;
            // 
            // button12
            // 
            button12.BackColor = SystemColors.Desktop;
            button12.BackgroundImage = Properties.Resources.фишка;
            button12.BackgroundImageLayout = ImageLayout.Center;
            button12.Cursor = Cursors.Hand;
            button12.FlatStyle = FlatStyle.Flat;
            button12.Font = new Font("Tahoma", 15.75F);
            button12.Location = new Point(265, 271);
            button12.Name = "button12";
            button12.Size = new Size(68, 68);
            button12.TabIndex = 8;
            button12.Text = "12";
            button12.UseVisualStyleBackColor = false;
            button12.Click += button_Click;
            // 
            // button4
            // 
            button4.BackColor = SystemColors.Desktop;
            button4.BackgroundImage = Properties.Resources.фишка;
            button4.BackgroundImageLayout = ImageLayout.Center;
            button4.Cursor = Cursors.Hand;
            button4.FlatStyle = FlatStyle.Flat;
            button4.Font = new Font("Tahoma", 15.75F);
            button4.Location = new Point(265, 123);
            button4.Name = "button4";
            button4.Size = new Size(68, 68);
            button4.TabIndex = 3;
            button4.Text = "4";
            button4.UseVisualStyleBackColor = false;
            button4.Click += button_Click;
            // 
            // button3
            // 
            button3.BackColor = SystemColors.Desktop;
            button3.BackgroundImage = Properties.Resources.фишка;
            button3.BackgroundImageLayout = ImageLayout.Center;
            button3.Cursor = Cursors.Hand;
            button3.FlatStyle = FlatStyle.Flat;
            button3.Font = new Font("Tahoma", 15.75F);
            button3.Location = new Point(191, 123);
            button3.Name = "button3";
            button3.Size = new Size(68, 68);
            button3.TabIndex = 2;
            button3.Text = "3";
            button3.UseVisualStyleBackColor = false;
            button3.Click += button_Click;
            // 
            // button2
            // 
            button2.BackColor = SystemColors.Desktop;
            button2.BackgroundImage = Properties.Resources.фишка;
            button2.BackgroundImageLayout = ImageLayout.Center;
            button2.Cursor = Cursors.Hand;
            button2.FlatStyle = FlatStyle.Flat;
            button2.Font = new Font("Tahoma", 15.75F);
            button2.Location = new Point(117, 123);
            button2.Name = "button2";
            button2.Size = new Size(68, 68);
            button2.TabIndex = 1;
            button2.Text = "2";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button_Click;
            // 
            // button1
            // 
            button1.BackColor = SystemColors.Desktop;
            button1.BackgroundImage = Properties.Resources.фишка;
            button1.BackgroundImageLayout = ImageLayout.Center;
            button1.Cursor = Cursors.Hand;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Tahoma", 15.75F);
            button1.Location = new Point(43, 123);
            button1.Name = "button1";
            button1.Size = new Size(68, 68);
            button1.TabIndex = 0;
            button1.Text = "1";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button_Click;
            // 
            // shuffleButton
            // 
            shuffleButton.BackColor = SystemColors.Desktop;
            shuffleButton.BackgroundImageLayout = ImageLayout.Center;
            shuffleButton.FlatStyle = FlatStyle.Flat;
            shuffleButton.Font = new Font("Tahoma", 14F);
            shuffleButton.ForeColor = Color.SeaShell;
            shuffleButton.Image = Properties.Resources.кнопк_131_32;
            shuffleButton.Location = new Point(122, 431);
            shuffleButton.Name = "shuffleButton";
            shuffleButton.Size = new Size(133, 34);
            shuffleButton.TabIndex = 17;
            shuffleButton.Text = "Перемешать";
            shuffleButton.UseVisualStyleBackColor = false;
            shuffleButton.Click += shuffleButton_Click;
            // 
            // reloadButton
            // 
            reloadButton.BackColor = SystemColors.Desktop;
            reloadButton.BackgroundImage = Properties.Resources.кнопк_161_32;
            reloadButton.BackgroundImageLayout = ImageLayout.Center;
            reloadButton.Enabled = false;
            reloadButton.FlatAppearance.BorderSize = 0;
            reloadButton.FlatStyle = FlatStyle.Flat;
            reloadButton.Font = new Font("Tahoma", 14F);
            reloadButton.ForeColor = Color.SeaShell;
            reloadButton.Location = new Point(108, 431);
            reloadButton.Name = "reloadButton";
            reloadButton.Size = new Size(163, 34);
            reloadButton.TabIndex = 18;
            reloadButton.Text = "Перезапустить";
            reloadButton.UseVisualStyleBackColor = false;
            reloadButton.Visible = false;
            reloadButton.Click += reloadButton_Click;
            // 
            // settingsbtn
            // 
            settingsbtn.BackColor = SystemColors.Desktop;
            settingsbtn.BackgroundImage = Properties.Resources.кнопк_настройки;
            settingsbtn.BackgroundImageLayout = ImageLayout.Center;
            settingsbtn.FlatStyle = FlatStyle.Flat;
            settingsbtn.Location = new Point(341, 12);
            settingsbtn.Name = "settingsbtn";
            settingsbtn.Size = new Size(26, 24);
            settingsbtn.TabIndex = 19;
            settingsbtn.UseVisualStyleBackColor = false;
            settingsbtn.Click += settingsbtn_Click;
            // 
            // time_lbl
            // 
            time_lbl.AutoSize = true;
            time_lbl.ForeColor = Color.SeaShell;
            time_lbl.Location = new Point(259, 37);
            time_lbl.Name = "time_lbl";
            time_lbl.Size = new Size(56, 19);
            time_lbl.TabIndex = 20;
            time_lbl.Text = "Время: ";
            // 
            // moves_lbl
            // 
            moves_lbl.AutoSize = true;
            moves_lbl.ForeColor = Color.SeaShell;
            moves_lbl.Location = new Point(259, 56);
            moves_lbl.Name = "moves_lbl";
            moves_lbl.Size = new Size(50, 19);
            moves_lbl.TabIndex = 21;
            moves_lbl.Text = "Ходы: ";
            // 
            // record_lbl
            // 
            record_lbl.AutoSize = true;
            record_lbl.ForeColor = Color.SeaShell;
            record_lbl.Location = new Point(12, 76);
            record_lbl.Name = "record_lbl";
            record_lbl.Size = new Size(62, 19);
            record_lbl.TabIndex = 22;
            record_lbl.Text = "Рекорд: ";
            // 
            // timer
            // 
            timer.Tick += timer_Tick;
            // 
            // lvl_lbl
            // 
            lvl_lbl.AutoSize = true;
            lvl_lbl.ForeColor = Color.SeaShell;
            lvl_lbl.Location = new Point(55, 16);
            lvl_lbl.Name = "lvl_lbl";
            lvl_lbl.Size = new Size(140, 19);
            lvl_lbl.TabIndex = 23;
            lvl_lbl.Text = "Уровень сложности: ";
            // 
            // Main
            // 
            AutoScaleMode = AutoScaleMode.None;
            BackColor = SystemColors.Desktop;
            ClientSize = new Size(379, 493);
            ControlBox = false;
            Controls.Add(lvl_lbl);
            Controls.Add(record_lbl);
            Controls.Add(moves_lbl);
            Controls.Add(time_lbl);
            Controls.Add(settingsbtn);
            Controls.Add(reloadButton);
            Controls.Add(shuffleButton);
            Controls.Add(button1);
            Controls.Add(button2);
            Controls.Add(button3);
            Controls.Add(backbtn);
            Controls.Add(button4);
            Controls.Add(button14);
            Controls.Add(button12);
            Controls.Add(button15);
            Controls.Add(button5);
            Controls.Add(button13);
            Controls.Add(button6);
            Controls.Add(button16);
            Controls.Add(button7);
            Controls.Add(button11);
            Controls.Add(button8);
            Controls.Add(button10);
            Controls.Add(button9);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            Name = "Main";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Игра";
            FormClosing += Main_FormClosing;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button backbtn;
        private Button button14;
        private Button button15;
        private Button button13;
        private Button button16;
        private Button button11;
        private Button button10;
        private Button button9;
        private Button button8;
        private Button button7;
        private Button button6;
        private Button button5;
        private Button button12;
        private Button button4;
        private Button button3;
        private Button button2;
        private Button button1;
        private Button shuffleButton;
        private Button reloadButton;
        private Button settingsbtn;
        private Label time_lbl;
        private Label moves_lbl;
        private Label record_lbl;
        private System.Windows.Forms.Timer timer;
        private Label lvl_lbl;
    }
}