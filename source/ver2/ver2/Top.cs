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
    public partial class Top : Form
    {
        Register _register; // поле для хранения формы регистрации
        Top _top; // поле для хранения этой формы
        public Top(Register register)
        {
            InitializeComponent();
            _register = register;
            _top = this;

            List<User> users = User.Load_Users();
            users.Sort();
            users.Reverse();
            int k = 1;
            foreach (User user in users)
            {
                Top_users.Items.Add((k < 3 ? "🔥" + k : k) + ".  " + user.ToString());
                k++;
            }
        }
        // Кнопка назад к регистрации
        private void backbtn_Click(object sender, EventArgs e)
        {
            _top.Close();
            _register.Show();
        }
    }
}
