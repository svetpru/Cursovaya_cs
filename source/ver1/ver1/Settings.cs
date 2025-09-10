using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ver1
{
    public partial class Settings : Form
    {
        Settings _settings;
        public Settings()
        {
            InitializeComponent();
            _settings = this;
        }
        public void confirm_btn_Click(object sender, EventArgs e)
        {
            _settings.Close();
        }
    }
}
