namespace ver2
{
    partial class Top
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Top));
            Top_users = new ListBox();
            title_label = new Label();
            backbtn = new Button();
            SuspendLayout();
            // 
            // Top_users
            // 
            Top_users.BackColor = Color.DarkSlateGray;
            Top_users.ForeColor = Color.SeaShell;
            Top_users.FormattingEnabled = true;
            Top_users.ItemHeight = 19;
            Top_users.Location = new Point(12, 42);
            Top_users.Name = "Top_users";
            Top_users.Size = new Size(590, 403);
            Top_users.TabIndex = 0;
            // 
            // title_label
            // 
            title_label.AutoSize = true;
            title_label.Font = new Font("Sylfaen", 14F);
            title_label.ForeColor = Color.SeaShell;
            title_label.Location = new Point(224, 8);
            title_label.Name = "title_label";
            title_label.Size = new Size(171, 25);
            title_label.TabIndex = 1;
            title_label.Text = "Топ пользователей";
            // 
            // backbtn
            // 
            backbtn.BackColor = SystemColors.Desktop;
            backbtn.BackgroundImage = Properties.Resources.кнопк_назад;
            backbtn.BackgroundImageLayout = ImageLayout.Center;
            backbtn.FlatStyle = FlatStyle.Flat;
            backbtn.Location = new Point(12, 9);
            backbtn.Name = "backbtn";
            backbtn.Size = new Size(26, 24);
            backbtn.TabIndex = 4;
            backbtn.UseVisualStyleBackColor = false;
            backbtn.Click += backbtn_Click;
            // 
            // Top
            // 
            AutoScaleMode = AutoScaleMode.None;
            BackColor = SystemColors.Desktop;
            ClientSize = new Size(614, 462);
            ControlBox = false;
            Controls.Add(backbtn);
            Controls.Add(title_label);
            Controls.Add(Top_users);
            Font = new Font("Sylfaen", 11F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "Top";
            SizeGripStyle = SizeGripStyle.Hide;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListBox Top_users;
        private Label title_label;
        private Button backbtn;
    }
}
