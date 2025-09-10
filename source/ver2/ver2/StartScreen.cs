namespace ver2
{
    public partial class StartScreen : Form
    {
        StartScreen _startScreen; // поле для хранения этой формы
        public StartScreen()
        {
            InitializeComponent();
            _startScreen = this;
        }

        // Запуск игры
        private void play(object sender, EventArgs e)
        {
            new Register(_startScreen).Show();
            _startScreen.Hide();
        }

        // Закрытие игры и остановка всех фоновых процессов
        private void exit(object sender, EventArgs e)
        {
            _startScreen.Close();
        }
    }
}
