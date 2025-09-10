using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ver1
{
    public partial class Main : Form
    {
        private StartScreen _startScreen; // поле для хранения формы стартового экрана
        private Main _main; // поле для хранения формы основного экрана
        private Button[,] buttons; // массив кнопок-"клеток" для игры
        bool atStart = true; // флаг, отслеживающий старт игры

        public Main(StartScreen startScreen_)
        {
            InitializeComponent();

            _startScreen = startScreen_;
            _main = this;

            buttons = new Button[,] {
                { button1, button2, button3, button4 },
                { button5, button6, button7, button8 },
                { button9, button10, button11, button12 },
                { button13, button14, button15, button16 }
            };
        }

        // Возврат на стартовый экран
        private void back(object sender, EventArgs e)
        {
            _startScreen.Show();
            _main.Close();
        }

        // Реализация передвижения квадратиков при нажатии на них
        private void button_Click(object sender, EventArgs e)
        {
            shuffleButton.Enabled = false;
            shuffleButton.Visible = false;

            reloadButton.Enabled = true;
            reloadButton.Visible = true;

            Button btn = (Button)sender;
            if (!string.IsNullOrEmpty(btn.Text))
            {
                for (int i = 0; i < 4; i++)
                {
                    for (int j = 0; j < 4; j++)
                    {
                        if (btn == buttons[i, j])
                        {
                            checkForEmptyField(i, j);
                        }
                    }
                }
            }
            int k = 1;
            for (int i = 0; i < 4; i++)
            {
                for (int j = 0; j < 4; j++)
                {
                    if (!(i == j && i == 3))
                    {
                        if (buttons[i, j].Text != k.ToString())
                        {
                            atStart = false;
                            return;
                        }
                        k++;
                    }

                }
            }
            if (atStart) return;
            MessageBox.Show("Вы победили!");
            atStart = true;

            shuffleButton.Enabled = true;
            shuffleButton.Visible = true;

            reloadButton.Enabled = false;
            reloadButton.Visible = false;
        }

        // Проверка на нахождение рядом пустого поля и непосредственно передвижение фишки
        private void checkForEmptyField(int yBtn, int xBtn)
        {
            int ist, iend, jst, jend;
            switch (yBtn)
            {
                case 0:
                    ist = yBtn + 1;
                    iend = ist;
                    break;
                case 3:
                    ist = yBtn - 1;
                    iend = ist;
                    break;
                default:
                    ist = yBtn - 1;
                    iend = yBtn + 1;
                    break;
            }
            switch (xBtn)
            {
                case 0:
                    jst = xBtn + 1;
                    jend = jst;
                    break;
                case 3:
                    jst = xBtn - 1;
                    jend = jst;
                    break;
                default:
                    jst = xBtn - 1;
                    jend = xBtn + 1;
                    break;
            }

            for (int i = ist; i <= iend; i++)
            {
                if (string.IsNullOrEmpty(buttons[i, xBtn].Text))
                {
                    buttons[i, xBtn].Text = buttons[yBtn, xBtn].Text;
                    buttons[i, xBtn].BackgroundImage = Properties.Resources.фишка;
                    buttons[yBtn, xBtn].Text = "";
                    buttons[yBtn, xBtn].BackgroundImage = null;
                    return;
                }
            }
            for (int j = jst; j <= jend; j++)
            {
                if (string.IsNullOrEmpty(buttons[yBtn, j].Text))
                {
                    buttons[yBtn, j].Text = buttons[yBtn, xBtn].Text;
                    buttons[yBtn, j].BackgroundImage = Properties.Resources.фишка;
                    buttons[yBtn, xBtn].Text = "";
                    buttons[yBtn, xBtn].BackgroundImage = null;
                    return;
                }
            }
        }

        private void shuffle(int yBtn, int xBtn, Random random, int cantY, int cantX)
        {

            bool up, down, left, right;
            int directY = 0, directX = 0; // Переменные для выбора направления по y и x
            switch (yBtn)
            {
                case 0:
                    up = true;
                    down = false;
                    directY = 1;
                    break;
                case 3:
                    up = false;
                    down = true;
                    directY = -1;
                    break;
                default:
                    up = false;
                    down = false;
                    break;
            }
            switch (xBtn)
            {
                case 0:
                    left = true;
                    right = false;
                    directX = 1;
                    break;
                case 3:
                    left = false;
                    right = true;
                    directX = -1;
                    break;
                default:
                    left = false;
                    right = false;
                    break;
            }
        redo:
            int k = 1;
            if ((up && (left || right)) || down && (left || right))
            {
                k = random.Next(1, 3);
                if (k == 1)
                {
                    if (checkIfcantMove(yBtn, xBtn + directX, cantY, cantX))
                        goto redo;
                    checkForEmptyField(yBtn, xBtn + directX);
                }
                else
                {
                    if (checkIfcantMove(yBtn + directY, xBtn, cantY, cantX))
                        goto redo;
                    checkForEmptyField(yBtn + directY, xBtn);
                }

            }
            else if (up || down)
            {
                k = random.Next(1, 4);
                if (k == 1)
                {
                    if (checkIfcantMove(yBtn, xBtn - 1, cantY, cantX))
                        goto redo;
                    checkForEmptyField(yBtn, xBtn - 1);
                }
                else if (k == 2)
                {
                    if (checkIfcantMove(yBtn, xBtn + 1, cantY, cantX))
                        goto redo;
                    checkForEmptyField(yBtn, xBtn + 1);
                }
                else
                {
                    if (checkIfcantMove(yBtn + directY, xBtn, cantY, cantX))
                        goto redo;
                    checkForEmptyField(yBtn + directY, xBtn);
                }
            }
            else if (left || right)
            {
                k = random.Next(1, 4);
                if (k == 1)
                {
                    if (checkIfcantMove(yBtn - 1, xBtn, cantY, cantX))
                        goto redo;
                    checkForEmptyField(yBtn - 1, xBtn);
                }
                else if (k == 2)
                {
                    if (checkIfcantMove(yBtn + 1, xBtn, cantY, cantX))
                        goto redo;
                    checkForEmptyField(yBtn + 1, xBtn);
                }
                else
                {
                    if (checkIfcantMove(yBtn, xBtn + directX, cantY, cantX))
                        goto redo;
                    checkForEmptyField(yBtn, xBtn + directX);
                }
            }
            else
            {
                k = random.Next(1, 5);
                if (k == 1)
                {
                    if (checkIfcantMove(yBtn - 1, xBtn, cantY, cantX))
                        goto redo;
                    checkForEmptyField(yBtn - 1, xBtn);
                }
                else if (k == 2)
                {
                    if (checkIfcantMove(yBtn, xBtn - 1, cantY, cantX))
                        goto redo;
                    checkForEmptyField(yBtn, xBtn - 1);
                }

                else if (k == 3)
                {
                    if (checkIfcantMove(yBtn, xBtn + directX, cantY, cantX))
                        goto redo;
                    checkForEmptyField(yBtn + 1, xBtn);
                }
                else if (k == 4)
                {
                    if (checkIfcantMove(yBtn, xBtn + directX, cantY, cantX))
                        goto redo;
                    checkForEmptyField(yBtn, xBtn + 1);
                }
            }
        }
        public bool checkIfcantMove(int y, int x, int cantY, int cantX)
        {
            if (y == cantY && x == cantX)
                return true;
            else return false;
        }
        private void shuffleButton_Click(object sender, EventArgs e)
        {
            shuffleButton.Enabled = false;
            shuffleButton.Visible = false;

            reloadButton.Enabled = true;
            reloadButton.Visible = true;

            int y = 3;
            int x = 3;
            int cantY = 3, cantX = 3;
            Random random = new Random();
            int n = random.Next(10, 31);

            for (int k = 0; k < n; k++)
            {
                for (int i = 0; i < 4; i++)
                {
                    for (int j = 0; j < 4; j++)
                    {
                        if (string.IsNullOrEmpty(buttons[i, j].Text))
                        {
                            y = i;
                            x = j;
                        }

                    }
                }
                shuffle(y, x, random, cantY, cantX);
                cantY = y;
                cantX = x;
            }

        }

        private void reloadButton_Click(object sender, EventArgs e)
        {
            int k = 1;
            for (int i = 0; i < 4; i++)
            {
                for (int j = 0; j < 4; j++)
                {
                    if (!(i == j && i == 3))
                    {
                        buttons[i, j].Text = k.ToString();
                        buttons[i, j].BackgroundImage = Properties.Resources.фишка;
                        k++;
                    }

                }
            }
            buttons[3, 3].Text = "";
            buttons[3, 3].BackgroundImage = null;

            reloadButton.Enabled = false;
            reloadButton.Visible = false;

            shuffleButton.Enabled = true;
            shuffleButton.Visible = true;
        }
        // Кнопка настройки
        private void settingsbtn_Click(object sender, EventArgs e)
        {
            new Settings().Show();
        }
    }
}
