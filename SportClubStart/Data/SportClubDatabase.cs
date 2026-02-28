using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.Globalization;
using System.IO;
using SportClubStart.Models;

namespace SportClubStart.Data
{
    public class SportClubDatabase
    {
        //путь к базе данных
        private readonly string _dbPath;

        //подклбчение к бд
        private readonly string _connectionString;

        public SportClubDatabase()
        {
            //базовая папка
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;

            string relativeDb = "../../SportClub.db";

            _dbPath = Path.GetFullPath(Path.Combine(baseDir, relativeDb));

            //параметры подключения
            var builder = new SQLiteConnectionStringBuilder
            {
                DataSource = _dbPath,
                Version = 3
            };

            //строка подклчения
            _connectionString = builder.ToString();
        }

        //проверка базы данных
        public void EnsureDatabase()
        {
            //создание файла базы данных
            if (!File.Exists(_dbPath))
            {
                try
                {
                    SQLiteConnection.CreateFile(_dbPath);
                }
                catch
                {
                    return;
                }
            }

            //создание таблиц в базе данных
            try
            {
                using (var conn = CreateConnection())
                {
                    conn.Open();
                    CreateSchema(conn);
                }
            }
            catch
            {
            }
        }

        //открытие доступа к бд
        private SQLiteConnection CreateConnection()
        {
            //объект соединения
            return new SQLiteConnection(_connectionString);
        }

        //создание таблиц
        private static void CreateSchema(SQLiteConnection conn)
        {
            //таблица со спортсменами 
            const string sqlSportsmen = @"
                CREATE TABLE IF NOT EXISTS Sportsmen (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    FullName NVARCHAR(100) NOT NULL,
                    Birthday TEXT NOT NULL,
                    ParentPhone NVARCHAR(20) NOT NULL
                );";

            //таблица с тренерами
            const string sqlCoaches = @"
                CREATE TABLE IF NOT EXISTS Coaches (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    FullName NVARCHAR(100) NOT NULL,
                    SportType NVARCHAR(50) NOT NULL
                );";

            //таблица с помещениями
            const string sqlAttendances = @"
                CREATE TABLE IF NOT EXISTS Attendances (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    SportsmanId INTEGER NOT NULL,
                    CoachId INTEGER NOT NULL,
                    TrainingDate TEXT NOT NULL,
                    Attended INTEGER NOT NULL,
                    FOREIGN KEY (SportsmanId) REFERENCES Sportsmen(Id),
                    FOREIGN KEY (CoachId) REFERENCES Coaches(Id)
                );";

            //выполнение sql-программ
            using (var cmd = new SQLiteCommand(conn))
            {
                cmd.CommandText = sqlSportsmen; //создание таблицы sportsman 
                cmd.ExecuteNonQuery(); //выполнение

                cmd.CommandText = sqlCoaches; //создание таблицы coaches
                cmd.ExecuteNonQuery();//выполнение

                cmd.CommandText = sqlAttendances;//создание таблцы с посещаемостью
                cmd.ExecuteNonQuery();//выполнение
            }
        }

        //таблица спортсменов
        public List<Sportsman> GetSportsmen()
        {
            //результат таблицы
            var result = new List<Sportsman>();

            //выборка sql 
            const string sql = "SELECT Id, FullName, Birthday, ParentPhone FROM Sportsmen ORDER BY FullName;";

            //чтение данных в таблице
            try
            {
                using (var conn = CreateConnection())
                {
                    conn.Open(); //подключаемся к файлу бд
                    using (var cmd = new SQLiteCommand(sql, conn))
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            result.Add(new Sportsman
                            {
                                //берем значение из бд
                                Id = Convert.ToInt32(reader["Id"]),
                                FullName = Convert.ToString(reader["FullName"]),
                                Birthday = ParseDate(Convert.ToString(reader["Birthday"])),
                                ParentPhone = Convert.ToString(reader["ParentPhone"])
                            });
                        }
                    }
                }
            }
            catch
            {
            }

            return result;
        }

        //добавление спортсмена
        public void AddSportsman(Sportsman sportsman)
        {
            //вставка sql
            const string sql = @"INSERT INTO Sportsmen (FullName, Birthday, ParentPhone)
                                 VALUES (@fullName, @birthday, @parentPhone);";

            //запись данных
            using (var conn = CreateConnection())
            {
                conn.Open();
                using (var cmd = new SQLiteCommand(sql, conn)) //добавление данных в бд
                {
                    cmd.Parameters.AddWithValue("@fullName", sportsman.FullName);//фио
                    cmd.Parameters.AddWithValue("@birthday", sportsman.Birthday.ToString("yyyy-MM-dd"));//др
                    cmd.Parameters.AddWithValue("@parentPhone", sportsman.ParentPhone);//номер папы или мамы
                    cmd.ExecuteNonQuery();//выполнение
                }
            }
        }

        //таблтица тренеров
        public List<Coach> GetCoaches()
        {
            //результаты таблицы
            var result = new List<Coach>();

            //выборка sql
            const string sql = "SELECT Id, FullName, SportType FROM Coaches ORDER BY FullName;";

            //xntybt lfyys[
            try
            {
                using (var conn = CreateConnection())
                {
                    conn.Open();
                    using (var cmd = new SQLiteCommand(sql, conn))
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            result.Add(new Coach
                            {
                               //берем инфу из бд
                                Id = Convert.ToInt32(reader["Id"]),
                                FullName = Convert.ToString(reader["FullName"]),
                                SportType = Convert.ToString(reader["SportType"])
                            });
                        }
                    }
                }
            }
            catch
            {
            }

            return result;
        }

        //добавить тренера
        public void AddCoach(Coach coach)
        {
            //вставкa sql
            const string sql = @"INSERT INTO Coaches (FullName, SportType)
                                 VALUES (@fullName, @sportType);";

            //запись данных в бд
            using (var conn = CreateConnection())
            {
                conn.Open();
                using (var cmd = new SQLiteCommand(sql, conn))//добавление данных в бд
                {
                    cmd.Parameters.AddWithValue("@fullName", coach.FullName);//фио
                    cmd.Parameters.AddWithValue("@sportType", coach.SportType);//вид спорта
                    cmd.ExecuteNonQuery();//выполнение
                }
            }
        }

        //поиск дубля записи
        public bool AttendanceExists(int sportsmanId, int coachId, DateTime trainingDate)//проверяем есть ли запись или нет
        {
            //проверка sql 
            const string sql = @"SELECT COUNT(*) FROM Attendances
                                 WHERE SportsmanId = @sid AND CoachId = @cid AND TrainingDate = @date;";

            //проверка записи
            using (var conn = CreateConnection())
            {
                conn.Open();//открыть бд
                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@sid", sportsmanId);
                    cmd.Parameters.AddWithValue("@cid", coachId);
                    cmd.Parameters.AddWithValue("@date", trainingDate.ToString("yyyy-MM-dd"));
                    return Convert.ToInt32(cmd.ExecuteScalar()) > 0; //есть ли запись или нет
                }
            }
        }

        //добавить посещение 
        public void AddAttendance(Attendance attendance)
        {
            //вставка sql 
            const string sql = @"INSERT INTO Attendances (SportsmanId, CoachId, TrainingDate, Attended)
                                 VALUES (@sid, @cid, @date, @att);";

            //запись данных
            using (var conn = CreateConnection())
            {
                conn.Open();
                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@sid", attendance.SportsmanId);//id спортсмена
                    cmd.Parameters.AddWithValue("@cid", attendance.CoachId);//id тренера
                    cmd.Parameters.AddWithValue("@date", attendance.TrainingDate.ToString("yyyy-MM-dd"));//дата
                    cmd.Parameters.AddWithValue("@att", attendance.Attended ? 1 : 0);//был не был
                    cmd.ExecuteNonQuery();//выполнение
                }
            }
        }

        //отчет прогульщиков
        public DataTable GetTruantsReport(DateTime start, DateTime end)
        {
            //отчет sql 
            const string sql = @"
                SELECT
                    s.FullName as 'Ребенок',
                    s.Birthday as 'Дата рождения',
                    s.ParentPhone as 'Телефон родителя',
                    a.TrainingDate as 'Дата пропуска',
                    c.FullName as 'Тренер'
                FROM Attendances a
                INNER JOIN Sportsmen s ON a.SportsmanId = s.Id
                INNER JOIN Coaches c ON a.CoachId = c.Id
                WHERE a.Attended = 0
                  AND a.TrainingDate BETWEEN @start AND @end
                ORDER BY a.TrainingDate DESC;";

            //выполнение запроса
            return ExecuteTable(sql, start, end);
        }

        //статистика тренеров
        public DataTable GetCoachStatsReport(DateTime start, DateTime end)
        {
            //очтет sql 
            const string sql = @"
                SELECT
                    c.FullName as 'Тренер', 
                    c.SportType as 'Вид спорта',
                    COUNT(DISTINCT a.TrainingDate) as 'Всего тренировок',
                    SUM(CASE WHEN a.Attended = 1 THEN 1 ELSE 0 END) as 'Посещено детьми',
                    CASE
                        WHEN COUNT(a.Id) > 0
                        THEN ROUND(CAST(SUM(CASE WHEN a.Attended = 1 THEN 1 ELSE 0 END) AS FLOAT)
                        / COUNT(a.Id) * 100, 2)
                        ELSE 0
                    END as 'Процент посещаемости'
                FROM Coaches c
                LEFT JOIN Attendances a ON c.Id = a.CoachId
                    AND a.TrainingDate BETWEEN @start AND @end
                GROUP BY c.Id, c.FullName, c.SportType;";

            //выполнение запроса
            return ExecuteTable(sql, start, end);
        }

        //активность ребенка
        public DataTable GetChildrenActivityReport(DateTime start, DateTime end)
        {
            //sql отчет
            const string sql = @"
                SELECT
                    s.FullName as 'ФИО ребенка',
                    s.Birthday as 'Дата рождения',
                    COUNT(a.Id) as 'Всего тренировок',
                    SUM(CASE WHEN a.Attended = 0 THEN 1 ELSE 0 END) as 'Пропусков',
                    CASE
                        WHEN COUNT(a.Id) > 0
                        THEN ROUND(CAST(SUM(CASE WHEN a.Attended = 1 THEN 1 ELSE 0 END) AS FLOAT)
                        / COUNT(a.Id) * 100, 2)
                        ELSE 0
                    END as 'Процент посещаемости'
                FROM Sportsmen s
                LEFT JOIN Attendances a ON s.Id = a.SportsmanId
                    AND a.TrainingDate BETWEEN @start AND @end
                GROUP BY s.Id, s.FullName, s.Birthday
                ORDER BY s.FullName;";

            //таблица отчета
            DataTable table = ExecuteTable(sql, start, end);

            // Добавление возраста
            if (!table.Columns.Contains("Возраст")) //есть ли столбец с названием Возраст 
                table.Columns.Add("Возраст", typeof(int));//создание нового столбца Возраст 

            //заполнение возраста
            foreach (DataRow row in table.Rows)
            {
                DateTime birthday = ParseDate(Convert.ToString(row["Дата рождения"]));
                row["Возраст"] = CalculateAge(birthday, DateTime.Today); //функция CalculateAge получает др и текущую дату, возвращает число лет и записиывает
            }

            //скрытие даты
            table.Columns.Remove("Дата рождения");
            table.Columns["Возраст"].SetOrdinal(1);

            return table;
        }

        //выполнение таблицы
        private DataTable ExecuteTable(string sql, DateTime start, DateTime end)
        {
            //пустая таблица
            var table = new DataTable();

            //выполнение запроса
            try
            {
                using (var conn = CreateConnection()) //запись данных в бд
                {
                    conn.Open();//открываем бд
                    using (var cmd = new SQLiteCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@start", start.ToString("yyyy-MM-dd")); //параметр @start для начальной даты в формате ГГГГ-ММ-ДД
                        cmd.Parameters.AddWithValue("@end", end.ToString("yyyy-MM-dd"));  //параметр @end для конечной даты в формате ГГГГ-ММ-ДД  

                        using (var adapter = new SQLiteDataAdapter(cmd))//создание адаптера для заполнения datatable
                        {
                            adapter.Fill(table);//заполнение таблицы данными из запроса
                        }
                    }
                }
            }
            catch
            {

            }

            return table;
        }

        //расчет возраста
        private static int CalculateAge(DateTime birthday, DateTime today)
        {
            //вычисление разницы в годаъ
            int age = today.Year - birthday.Year;

            //был ли день рождения в этом году 
            if (birthday.Date > today.AddYears(-age))
                age--;//если не было, уменьшаем возраст на 1

            //итог возраста
            return age;
        }

        //преобразование строки в дату с проверкой формата
        private static DateTime ParseDate(string value)
        {
            //формат даты yyyy-MM-dd
            if (DateTime.TryParseExact(value, "yyyy-MM-dd", CultureInfo.InvariantCulture, //используем формат независимый от региональных настроек 
                DateTimeStyles.None, out DateTime dt))//без доп стилей обработки
            {
                return dt;
            }

            // Значение по умолчанию
            return DateTime.MinValue;
        }
    }
}
