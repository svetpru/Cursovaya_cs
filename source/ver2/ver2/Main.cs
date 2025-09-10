using Microsoft.VisualBasic.ApplicationServices;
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

namespace ver2
{
    public partial class Main : Form
    {
        StartScreen _startScreen; // поле для хранения формы стартового экрана
        Main _main; // поле для хранения формы основного экрана
        Button[,] buttons; // массив кнопок-"клеток" для игры
        bool atStart = true; // флаг, отслеживающий старт игры

        User _user; // игрок
        int _lvl = 1; // уровень сложности
        double _time = 0; // Время игры
        int _moves = 0; // Количество ходов
        bool isManual = true; // При ручном перемешивании рекорд не засчитывается

        Image _tile = Properties.Resources.фишка;

        public Main(StartScreen startScreen_, User user)
        {
            InitializeComponent();

            _startScreen = startScreen_;
            _main = this;

            _user = user;

            buttons = new Button[,] {
                    { button1, button2, button3, button4 },
                    { button5, button6, button7, button8 },
                    { button9, button10, button11, button12 },
                    { button13, button14, button15, button16 }
            };
            if (_user.Buttons != null && (!string.IsNullOrEmpty(_user.Buttons?[0]) || (!string.IsNullOrEmpty(_user.Buttons?[1]))))
            {
                _user.Get_Area(ref buttons);
                reload_tiles_background();
                _time = _user.TimeSaved;
                _moves = _user.MovesSaved;
                _lvl = _user.LvlSaved;
                isManual = false;
                atStart = false;
                timer.Start();

                shuffleButton.Enabled = false;
                shuffleButton.Visible = false;

                reloadButton.Enabled = true;
                reloadButton.Visible = true;
            }

            updateStats();

            // Работа с таймером
            timer.Interval = 100;
        }
        // Обновить статистику
        public void updateStats()
        {
            switch (_lvl)
            {
                case 0:
                    lvl_lbl.Text = "Уровень сложности: Легко";
                    break;
                case 1:
                    lvl_lbl.Text = "Уровень сложности: Нормально";
                    break;
                case 2:
                    lvl_lbl.Text = "Уровень сложности: Сложно";
                    break;
            }
            if (_user.Record != null)
                record_lbl.Text = $"Рекорд:\n{_user.Record.ToString()}";
            else
                record_lbl.Text = $"Рекорд:\nнужна хотя бы одна победа";

            time_lbl.Text = $"Время: {_time}с";
            moves_lbl.Text = $"Ходы: {_moves}";
        }
        // Обновить настройки по полученным данным из формы настроек
        public void UpdateSettings(int lvl, Image tile)
        {
            // Устанавливаем новые параметры
            // Работа с уровнем
            _lvl = lvl;
            // Работа с числовым рядом
            _tile = tile;
            reload();
        }
        public void reload_tiles_background()
        {
            foreach (Button button in buttons)
            {
                button.BackgroundImage = _tile;
                if (string.IsNullOrEmpty(button.Text)) button.BackgroundImage = null;
            }
        }
        // Отсчёт времени с помощью таймера
        public void timer_Tick(object sender, EventArgs e)
        {
            _time += 0.1;
            time_lbl.Text = $"Время: {Math.Round(_time, 2)}с";
        }
        // Возврат на стартовый экран
        private void back(object sender, EventArgs e)
        {
            if (!atStart)
                _user.Save_Area(buttons, _time, _moves, _lvl);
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
            // Конец игры
            timer.Stop();
            if (isManual)
                MessageBox.Show("Вы победили!");
            else
            {
                if (_user.CheckFor_NewRecord(_time, _moves, _lvl))
                {
                    MessageBox.Show($"Вы победили!\nНовый рекорд! {_user.ToString()}");
                }
                else
                {
                    MessageBox.Show($"Вы победили!\nВремя: {Math.Round(_time)}с Ходы: {_moves}\nРекорд: {_user.Record.ToString()}");
                }
            }
            _moves = 0;
            _time = 0;
            isManual = true;
            atStart = true;
            _user.Save_Users();

            updateStats();

            _user.Save_Area(null, 0, 0, 1);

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
                    buttons[i, xBtn].BackgroundImage = _tile;
                    buttons[yBtn, xBtn].Text = "";
                    buttons[yBtn, xBtn].BackgroundImage = null;

                    // Засчитываем ход
                    _moves++;
                    moves_lbl.Text = $"Ходы: {_moves}";

                    return;
                }
            }
            for (int j = jst; j <= jend; j++)
            {
                if (string.IsNullOrEmpty(buttons[yBtn, j].Text))
                {
                    buttons[yBtn, j].Text = buttons[yBtn, xBtn].Text;
                    buttons[yBtn, j].BackgroundImage = _tile;
                    buttons[yBtn, xBtn].Text = "";
                    buttons[yBtn, xBtn].BackgroundImage = null;

                    // Засчитываем ход
                    _moves++;
                    moves_lbl.Text = $"Ходы: {_moves}";

                    return;
                }
            }
        }

        // Перемешивание фишек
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
        // Проверка, можно ли двинуться в определённом направлении
        public bool checkIfcantMove(int y, int x, int cantY, int cantX)
        {
            if (y == cantY && x == cantX)
                return true;
            else return false;
        }
        // Обработка нажатой кнопки перемешиванмя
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
            int n = 0;
            switch (_lvl)
            {
                case 0:
                    n = random.Next(5, 16);
                    break;
                case 1:
                    n = random.Next(15, 31);
                    break;
                case 2:
                    n = random.Next(30, 46);
                    break;
            }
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
            // Начало игры
            _moves = 0;
            _time = 0;
            timer.Start();
            isManual = false;

            updateStats();
        }
        // Обработчик перезагрузки, смена кнопки
        private void reloadButton_Click(object sender, EventArgs e)
        {
            reload();
        }
        // Перезагрузка поля в первичное состояние
        private void reload()
        {
            int k = 1;
            for (int i = 0; i < 4; i++)
            {
                for (int j = 0; j < 4; j++)
                {
                    if (!(i == j && i == 3))
                    {
                        buttons[i, j].Text = k.ToString();
                        k++;
                    }
                    else buttons[i, j].Text = "";
                }
            }
            reload_tiles_background();

            reloadButton.Enabled = false;
            reloadButton.Visible = false;

            shuffleButton.Enabled = true;
            shuffleButton.Visible = true;
            // Принудительная остановка, сброс
            _moves = 0;
            _time = 0;
            timer.Stop();
            isManual = true;
            atStart = true;
            updateStats();
        }
        // Кнопка настройки
        private void settingsbtn_Click(object sender, EventArgs e)
        {
            new Settings(this).Show();
        }
        // закрытие формы
        private void Main_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!atStart)
                _user.Save_Area(buttons, _time, _moves, _lvl);
        }
    }
}
