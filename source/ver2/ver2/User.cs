using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Runtime.Serialization.Json; // Библиотека для работы с сериализацией в JSON
using System.IO;
using System.Runtime.InteropServices.ComTypes;
using System.Runtime.Serialization;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;
using Microsoft.VisualBasic.ApplicationServices;

namespace ver2
{
    [DataContract]
    public class User : IComparable<User>
    {
        // Поля класса
        string username;    // Имя
        string password;    // Пароль
        Record record;      // Рекорд

        // Поля для сохранения партии
        string[] buttons;   // Реализация сохранённого поля (цифры)
        int lvlSaved = 1;           // уровня
        double timeSaved = 0;       // времени
        int movesSaved = 0;         // колва ходов


        // Конструктор, создание новой учётной записи, вход по данным
        public User(string username, string password)
        {
            this.username = username;
            this.password = password;
        }
        // Свойства
        [DataMember]
        public string Username // имя пользователя
        {
            set { username = value; }
            get { return username; }
        }
        [DataMember]
        public string Password // пароль
        {
            set { password = value; }
            get { return password; }
        }
        [DataMember]
        public Record Record // рекорд
        {
            set { record = value; }
            get { return record; }
        }
        [DataMember]
        public string[] Buttons { set { buttons = value; } get { return buttons; } }
        [DataMember]
        public int LvlSaved { set { lvlSaved = value; } get { return lvlSaved; } }
        [DataMember]
        public double TimeSaved { set { timeSaved = value; } get { return timeSaved; } }
        [DataMember]
        public int MovesSaved { set { movesSaved = value; } get { return movesSaved; } }
        // Методы
        // Сохранить текущее поле
        public void Save_Area(Button[,] buttons, double time, int moves, int lvl)
        {
            this.buttons = new string[16];
            int k = 0;
            if (buttons != null)
            {
                foreach (Button button in buttons)
                {
                    this.buttons[k] = button.Text;
                    k++;
                }
            }

            lvlSaved = lvl;
            movesSaved = moves;
            timeSaved = time;
            this.Save_Users();
        }
        // Вытащить поле
        public void Get_Area(ref Button[,] buttons)
        {
            int k = 0;
            for (int i = 0; i < 4; i++)
            {
                for (int j = 0; j < 4; j++)
                {
                    buttons[i,j].Text = this.buttons[k];
                    k++;
                }
            }
        }
        // Перезапись метода ToString()
        public override string ToString()
        {
            if (this.Record != null)
                return $"Игрок {username} - {record.ToString()}";
            else return $"Игрок {username}";
        }
        // Реализация метода CompareTo(), Equals(), GetHashCode()
        public int CompareTo(User? user)
        {
            if (user?.Record == null)
                return 1;
            else if (this.Record == null)
                return -1;
            else
                return this.Record.CompareTo(user?.Record);
        }
        public override bool Equals(object? obj)
        {
            if (obj == null) return false;
            User objAsUser = obj as User;
            if (objAsUser == null) return false;
            else return Record.Equals(objAsUser.Record);
        }
        public override int GetHashCode()
        {
            return this.ToString().GetHashCode();
        }
        public bool Equals(User otherUser)
        {
            if (otherUser == null) return false;
            return (this.Equals(otherUser));
        }

        /// <summary>
        /// Проверка на существование учётной записи
        /// </summary>
        /// <exception cref="Exception">Если учётная запись не была найдена или введены неверные данные</exception>
        public bool Check_User()
        {
            List<User> users = Load_Users(); // Выгрузка уже созданных учётных записей
            // Поиск совпадений с текущей записью
            User sameUser = users.FirstOrDefault(c => c.username == username);
            if (sameUser == null) 
            {
                return false;
            }
            if (sameUser.password != password) 
            {
                throw new Exception("Неверный пароль, попробуйте снова");
            }
            this.record = sameUser.record;
            return true;
        }
        public void Get_User()
        {
            if (!string.IsNullOrEmpty(username) && !string.IsNullOrEmpty(password)) // Проверяем заполнено ли имя
            {
                List<User> users = Load_Users(); // Выгрузка уже созданных учётных записей
                // Поиск совпадений с текущей записью
                User sameUser = users.FirstOrDefault(c => c.username == username);
                if (sameUser != null)
                {
                    // смена значений
                    password = sameUser.password;
                    record = sameUser.record;
                    buttons = sameUser.buttons;
                    lvlSaved = sameUser.lvlSaved;
                    movesSaved = sameUser.movesSaved;
                    timeSaved = sameUser.timeSaved;
                }
                // Если такого объекта ещё не сохранено - вернуть пустоту
                else
                    return;
                // Сохранение в файл
                using (var stream = new FileStream("users.json", FileMode.Create))
                {
                    DataContractJsonSerializer ser = new DataContractJsonSerializer(typeof(List<User>));
                    ser.WriteObject(stream, users);
                }

            }
            else // Если объект пустой, то выбрасывается исключение
                throw new Exception("Использован невалидный объект");
        }
        /// <summary>
        /// Сохранение учётных записей в файл json
        /// </summary>
        /// <exception cref="Exception">Если некоторые из полей не были заполнены</exception>
        public void Save_Users()
        {
            if (!string.IsNullOrEmpty(username) && !string.IsNullOrEmpty(password)) // Проверяем заполнено ли имя
            {
                List<User> users = Load_Users(); // Выгрузка уже созданных учётных записей
                // Поиск совпадений с текущей записью
                User sameUser = users.FirstOrDefault(c => c.username == username);
                if (sameUser != null)
                {
                    // смена значений
                    sameUser.password = password;
                    sameUser.record = record;
                    sameUser.buttons = buttons;
                    sameUser.lvlSaved = lvlSaved;
                    sameUser.movesSaved = movesSaved;
                    sameUser.timeSaved = timeSaved;
                }
                // Если такого объекта ещё не сохранено - добавить объект
                else
                    users.Add(this);
                // Сохранение в файл
                using (var stream = new FileStream("users.json", FileMode.Create))
                {
                    DataContractJsonSerializer ser = new DataContractJsonSerializer(typeof(List<User>));
                    ser.WriteObject(stream, users);
                }

            }
            else // Если объект пустой, то выбрасывается исключение
                throw new Exception("Использован невалидный объект");
        }
        /// <summary>
        /// Загрузка учётных записей из файла json
        /// </summary>
        /// <returns>Список из объектов User, соответствующий созданным учётным записям</returns>
        public static List<User> Load_Users()
        {
            List<User> users;
            if (!File.Exists("users.json") || new FileInfo("users.json").Length == 0)
                return new List<User>();
            using (var stream = new FileStream("users.json", FileMode.Open))
            {
                DataContractJsonSerializer ser = new DataContractJsonSerializer(typeof(List<User>));
                users = (List<User>)ser.ReadObject(stream);
            }
            return users;
        }

        public bool CheckFor_NewRecord(double time, int moves, int lvl)
        {
            if (this.record != null)
            {
                if (lvl > record.Lvl)
                {
                    record = new Record(time, moves, lvl);
                    return true;
                }
                else if (lvl == record.Lvl)
                {
                    if (record.Time < time)
                        return false;
                    else if (record.Time > time)
                    {
                        record = new Record(time, moves, lvl);
                        return true;
                    }
                    else
                    {
                        if (moves < record.Moves)
                        {
                            record.Moves = moves;
                            return true;
                        }
                        else return false;
                    }
                }
                else return false;
            }
            else
            {
                this.record = new Record(time, moves, lvl);
                return true;
            }
        }
    }
    [DataContract]
    public class Record : IComparable<Record>
    {
        // Поля класса
        double time;    // Время
        int moves;    // Ходы
        int lvl;        // Уровень сложности

        public Record(double time, int moves, int lvl)
        {
            this.time = time;
            this.moves = moves;
            this.lvl = lvl;
        }
        [DataMember]
        public double Time { set { time = value; } get { return time; } }
        [DataMember]
        public int Moves { set { moves = value; } get { return moves; } }
        [DataMember]
        public int Lvl { set { lvl = value; } get { return lvl; } }

        // Перезапись метода ToString()
        public override string ToString()
        {
            string lvlString = "";
            switch (lvl)
            {
                case 0:
                    lvlString = "лёгко";
                    break;
                case 1:
                    lvlString = "нормально";
                    break;
                case 2:
                    lvlString = "сложно";
                    break;
            }
            return $"уровень {lvlString} пройден за {Math.Round(time, 2)} секунд и {moves} ходов";
        }
        // Реализация метода CompareTo(), Equals(), GetHashCode()
        public int CompareTo(Record? rec)
        {
            if (lvl > rec.lvl) return 1;
            else if (lvl < rec.lvl) return -1;
            else
            {
                if (time < rec.time) return 1;
                if (time == rec.time)
                {
                    if (moves < rec.moves) return 1;
                    else if (moves == rec.moves) return 0;
                    else return -1;
                }
                else return -1;
            }
        }
        public override bool Equals(object? obj)
        {
            if (obj == null) return false;
            Record objAsRecord = obj as Record;
            if (objAsRecord == null) return false;
            else
            {
                if (lvl > objAsRecord.lvl) return false;
                else
                {
                    if (time < objAsRecord.time) return false;
                    if (time == objAsRecord.time)
                    {
                        if (moves < objAsRecord.moves) return false;
                        else if (moves == objAsRecord.moves) return true;
                        else return false;
                    }
                    else return false;
                }
            }
        }
        public override int GetHashCode()
        {
            return this.ToString().GetHashCode();
        }
        public bool Equals(User otherUser)
        {
            if (otherUser == null) return false;
            return (this.Equals(otherUser));
        }
    }
}
