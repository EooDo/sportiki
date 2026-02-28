using System;
using System.Collections.Generic;
using System.Windows.Forms;
using SportClubStart.Data;
using SportClubStart.Models;

namespace SportClubStart
{
    // Форма посещения
    public partial class AddAttendanceForm : Form
    {
        // Работа с БД
        private readonly SportClubDatabase _db;

        // Элемент списка
        private class ComboItem
        {
            // ID записи
            public int Id { get; set; }

            // Текст записи
            public string Text { get; set; }

            // Отображение
            public override string ToString()
            {
                return Text;
            }
        }

        // Элемент статуса
        private class StatusItem
        {
            // Текст статуса
            public string Text { get; set; }

            // Значение статуса
            public bool Value { get; set; }

            // Отображение
            public override string ToString()
            {
                return Text;
            }
        }

        // Создание формы
        public AddAttendanceForm(SportClubDatabase db)
        {
            // UI формы
            InitializeComponent();

            // Ссылка на БД
            _db = db;

            // Данные списков
            LoadComboBoxes();

            // Дата по умолчанию
            dtpDate.Value = DateTime.Now;

            // Заголовок окна
            Text = "Добавить посещение";
        }

        // Заполнение списков
        private void LoadComboBoxes()
        {
            // Список спортсменов
            var sportsmenItems = new List<ComboItem>();
            foreach (var s in _db.GetSportsmen())
                sportsmenItems.Add(new ComboItem { Id = s.Id, Text = s.FullName });

            // Привязка спортсменов
            cmbSportsman.DataSource = sportsmenItems;
            cmbSportsman.DisplayMember = "Text";
            cmbSportsman.ValueMember = "Id";
            cmbSportsman.SelectedIndex = -1;

            // Список тренеров
            var coachItems = new List<ComboItem>();
            foreach (var c in _db.GetCoaches())
                coachItems.Add(new ComboItem { Id = c.Id, Text = c.FullName });

            // Привязка тренеров
            cmbCoach.DataSource = coachItems;
            cmbCoach.DisplayMember = "Text";
            cmbCoach.ValueMember = "Id";
            cmbCoach.SelectedIndex = -1;

            // Список статусов
            cmbAttended.DataSource = new List<StatusItem>
            {
                new StatusItem { Text = "Был", Value = true },
                new StatusItem { Text = "Пропустил", Value = false }
            };

            // Привязка статусов
            cmbAttended.DisplayMember = "Text";
            cmbAttended.ValueMember = "Value";
            cmbAttended.SelectedIndex = 0;
        }

        // Сохранение записи
        private void btnSave_Click(object sender, EventArgs e)
        {
            // Обработка клика
            try
            {
                // Проверка выбора
                if (cmbSportsman.SelectedValue == null)
                    return;

                // Проверка выбора
                if (cmbCoach.SelectedValue == null)
                    return;

                // Идентификаторы
                int sportsmanId = Convert.ToInt32(cmbSportsman.SelectedValue);
                int coachId = Convert.ToInt32(cmbCoach.SelectedValue);

                // Статус и дата
                bool attended = Convert.ToBoolean(cmbAttended.SelectedValue);
                DateTime date = dtpDate.Value.Date;

                // Проверка дубля
                if (_db.AttendanceExists(sportsmanId, coachId, date))
                    return;

                // Запись в БД
                _db.AddAttendance(new Attendance
                {
                    SportsmanId = sportsmanId,
                    CoachId = coachId,
                    TrainingDate = date,
                    Attended = attended
                });
            }
            catch
            {
                // Ошибки скрыты
                return;
            }

            // Закрытие окна
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
