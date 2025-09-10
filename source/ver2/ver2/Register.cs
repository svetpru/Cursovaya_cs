using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ver2
{
    public partial class Register : Form
    {
        StartScreen _startScreen; // поле для хранения формы стартового экрана
        Register _register; // поле для хранения этой формы
        public Register(StartScreen startScreen)
        {
            InitializeComponent();
            _startScreen = startScreen;
            _register = this;
        }
        // Убрать заполнитель при нажатии на текстовое поле
        private void textBox_Click(object sender, EventArgs e)
        {
            if ((TextBox)sender == login_textBox)
            {
                if (login_textBox.Text == "Имя пользователя")
                {
                    login_textBox.Text = "";
                    login_textBox.ForeColor = SystemColors.WindowText;
                }
                
            }
            if ((TextBox)sender == pass_textBox)
            {
                if (pass_textBox.Text == "Пароль")
                {
                    pass_textBox.Text = "";
                    pass_textBox.ForeColor = SystemColors.WindowText;
                }
            }
        }
        // Вернуть заполнитель при нажатии на форму, если поле при этом пустое
        private void Register_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(login_textBox.Text))
            {
                login_textBox.Text = "Имя пользователя";
                login_textBox.ForeColor = SystemColors.WindowFrame;
            }
            if (string.IsNullOrEmpty(pass_textBox.Text))
            {
                pass_textBox.Text = "Пароль";
                pass_textBox.ForeColor = SystemColors.WindowFrame;
            }
        }
        // Кнопка войти
        private void logInbtn_Click(object sender, EventArgs e)
        {
            if (login_textBox.Text == "Имя пользователя" || pass_textBox.Text == "Пароль" || string.IsNullOrEmpty(login_textBox.Text) || string.IsNullOrEmpty(pass_textBox.Text))
                return;
            User user = new User(login_textBox.Text, pass_textBox.Text);
            try
            {
                if (!user.Check_User())
                {
                    DialogResult res = MessageBox.Show("Такой учётной записи не существует, создать новую?","Неверное имя пользователя", MessageBoxButtons.YesNo);
                    if (res == DialogResult.Yes)
                    {
                        user.Save_Users();
                    }
                    else return;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                pass_textBox.Text = "Пароль";
                pass_textBox.ForeColor = SystemColors.WindowFrame;
                return;
            }
            user.Get_User();

            new Main(_startScreen, user).Show();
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
