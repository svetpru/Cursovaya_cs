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
    public partial class Register : Form
    {
        private StartScreen _startScreen; // поле для хранения формы стартового экрана
        private Register _register; // поле для хранения этой формы
        public Register(StartScreen startScreen)
        {
            InitializeComponent();
            _startScreen = startScreen;
            _register = this;
        }
        // Кнопка войти
        private void logInbtn_Click(object sender, EventArgs e)
        {
            new Main(_startScreen).Show();
            _register.Close();
        }
        // Кнопка назад на экран загрузки
        private void backbtn_Click(object sender, EventArgs e)
        {
            _register.Close();
            _startScreen.Show();
        }
        // Кнопка к топу пользователей
        private void topbtn_Click(object sender, EventArgs e)
        {
            _register.Hide();
            new Top(_register).Show();
        }
    }
}
