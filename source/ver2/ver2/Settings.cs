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
    public partial class Settings : Form
    {
        Settings _settings;
        Main _main;
        int _lvl = 1; // Уровень
        Image _tile = Properties.Resources.фишка; // Фишка
        public Settings(Main main)
        {
            InitializeComponent();
            _settings = this;
            _main = main;
        }
        public void confirm_btn_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(lvl_comboBox.Text))
            {
                _lvl = lvl_comboBox.SelectedIndex;
            }
            if (!string.IsNullOrEmpty(color_comboBox.Text))
            {
                switch (color_comboBox.SelectedIndex)
                {
                    case 0:
                        _tile = Properties.Resources.фишка;
                        break;
                    case 1:
                        _tile = Properties.Resources.фишка_голуб;
                        break;
                    case 2:
                        _tile = Properties.Resources.фишка_фиол;
                        break;
                    case 3:
                        _tile = Properties.Resources.фишка_сер;
                        break;
                }
            }
            // Вызываем функцию для обновления настроек из основной формы с передачей соответствующих значений
            _main.UpdateSettings(_lvl, _tile);
            _settings.Close();
        }
    }
}
