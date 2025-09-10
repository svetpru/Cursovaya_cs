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
    public partial class Top : Form
    {
        private Register _register; // поле для хранения формы регистрации
        private Top _top; // поле для хранения этой формы
        public Top(Register register)
        {
            InitializeComponent();
            _register = register;
            _top = this;
        }
        // Кнопка назад к регистрации
        private void backbtn_Click(object sender, EventArgs e)
        {
            _top.Close();
            _register.Show();
        }
    }
}
