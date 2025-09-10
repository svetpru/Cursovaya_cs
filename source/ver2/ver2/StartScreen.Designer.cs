namespace ver2
{
    partial class StartScreen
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(StartScreen));
            playbtn = new Button();
            exitbtn = new Button();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // playbtn
            // 
            playbtn.FlatAppearance.BorderSize = 0;
            playbtn.FlatStyle = FlatStyle.Flat;
            playbtn.Font = new Font("Sylfaen", 11F);
            playbtn.ForeColor = Color.SeaShell;
            playbtn.Image = Properties.Resources.кнопк_130_50;
            playbtn.Location = new Point(120, 202);
            playbtn.Name = "playbtn";
            playbtn.Size = new Size(130, 50);
            playbtn.TabIndex = 0;
            playbtn.Text = "Играть";
            playbtn.UseVisualStyleBackColor = true;
            playbtn.Click += play;
            // 
            // exitbtn
            // 
            exitbtn.FlatAppearance.BorderSize = 0;
            exitbtn.FlatStyle = FlatStyle.Flat;
            exitbtn.Font = new Font("Sylfaen", 11F);
            exitbtn.ForeColor = Color.SeaShell;
            exitbtn.Image = Properties.Resources.кнопк_106_35;
            exitbtn.Location = new Point(132, 257);
            exitbtn.Name = "exitbtn";
            exitbtn.Size = new Size(106, 35);
            exitbtn.TabIndex = 1;
            exitbtn.Text = "Выйти";
            exitbtn.UseVisualStyleBackColor = true;
            exitbtn.Click += exit;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources._15;
            pictureBox1.Location = new Point(145, 90);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(80, 80);
            pictureBox1.TabIndex = 2;
            pictureBox1.TabStop = false;
            // 
            // StartScreen
            // 
            AutoScaleMode = AutoScaleMode.None;
            BackColor = SystemColors.Desktop;
            ClientSize = new Size(379, 450);
            ControlBox = false;
            Controls.Add(pictureBox1);
            Controls.Add(exitbtn);
            Controls.Add(playbtn);
            Font = new Font("Sylfaen", 11F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "StartScreen";
            SizeGripStyle = SizeGripStyle.Hide;
            Text = "Начало";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Button playbtn;
        private Button exitbtn;
        private PictureBox pictureBox1;
    }
}
