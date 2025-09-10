namespace ver1
{
    partial class Settings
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Settings));
            color_lbl = new Label();
            color_comboBox = new ComboBox();
            lvl_comboBox = new ComboBox();
            level_lbl = new Label();
            confirm_btn = new Button();
            SuspendLayout();
            // 
            // color_lbl
            // 
            color_lbl.AutoSize = true;
            color_lbl.ForeColor = Color.SeaShell;
            color_lbl.Location = new Point(12, 41);
            color_lbl.Name = "color_lbl";
            color_lbl.Size = new Size(218, 19);
            color_lbl.TabIndex = 0;
            color_lbl.Text = "Цветовая схема числового ряда";
            // 
            // color_comboBox
            // 
            color_comboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            color_comboBox.FormattingEnabled = true;
            color_comboBox.Items.AddRange(new object[] { "Зелёная", "Голубая", "Фиолетовая", "Серая" });
            color_comboBox.Location = new Point(34, 63);
            color_comboBox.Name = "color_comboBox";
            color_comboBox.Size = new Size(277, 27);
            color_comboBox.TabIndex = 1;
            // 
            // lvl_comboBox
            // 
            lvl_comboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            lvl_comboBox.FormattingEnabled = true;
            lvl_comboBox.Items.AddRange(new object[] { "Легко", "Нормально", "Сложно" });
            lvl_comboBox.Location = new Point(34, 139);
            lvl_comboBox.Name = "lvl_comboBox";
            lvl_comboBox.Size = new Size(277, 27);
            lvl_comboBox.TabIndex = 3;
            // 
            // level_lbl
            // 
            level_lbl.AutoSize = true;
            level_lbl.ForeColor = Color.SeaShell;
            level_lbl.Location = new Point(12, 117);
            level_lbl.Name = "level_lbl";
            level_lbl.Size = new Size(144, 19);
            level_lbl.TabIndex = 2;
            level_lbl.Text = "Уровень сложности";
            // 
            // confirm_btn
            // 
            confirm_btn.BackColor = SystemColors.Desktop;
            confirm_btn.BackgroundImageLayout = ImageLayout.Center;
            confirm_btn.FlatAppearance.BorderSize = 0;
            confirm_btn.FlatStyle = FlatStyle.Flat;
            confirm_btn.Font = new Font("Tahoma", 14F);
            confirm_btn.ForeColor = Color.SeaShell;
            confirm_btn.Image = Properties.Resources.кнопк_131_32;
            confirm_btn.Location = new Point(105, 195);
            confirm_btn.Name = "confirm_btn";
            confirm_btn.Size = new Size(133, 34);
            confirm_btn.TabIndex = 18;
            confirm_btn.Text = "Принять";
            confirm_btn.UseVisualStyleBackColor = false;
            confirm_btn.Click += confirm_btn_Click;
            // 
            // Settings
            // 
            AutoScaleMode = AutoScaleMode.None;
            BackColor = SystemColors.Desktop;
            ClientSize = new Size(346, 252);
            ControlBox = false;
            Controls.Add(confirm_btn);
            Controls.Add(lvl_comboBox);
            Controls.Add(level_lbl);
            Controls.Add(color_comboBox);
            Controls.Add(color_lbl);
            Font = new Font("Sylfaen", 11F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "Settings";
            SizeGripStyle = SizeGripStyle.Hide;
            Text = "Настройки";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label color_lbl;
        private ComboBox color_comboBox;
        private ComboBox lvl_comboBox;
        private Label level_lbl;
        private Button confirm_btn;
    }
}