using System;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using SportClubStart.Data;
using SportClubStart.Models;

namespace SportClubStart
{
    // Форма спортсмена
    public class AddSportsmanForm : Form
    {
        // Работа с БД
        private readonly SportClubDatabase _db;

        // Поле ФИО
        private TextBox txtFullName;

        // Поле даты
        private DateTimePicker dtpBirthday;

        // Поле телефона
        private TextBox txtParentPhone;

        // Кнопка сохранить
        private Button btnSave;

        // Кнопка отмена
        private Button btnCancel;

        // Создание формы
        public AddSportsmanForm(SportClubDatabase db)
        {
            // Ссылка на БД
            _db = db;

            // Настройка окна
            Text = "Добавить спортсмена";
            Width = 360;
            Height = 240;
            StartPosition = FormStartPosition.CenterParent;

            // Построение UI
            BuildUi();
        }

        // Сборка интерфейса
        private void BuildUi()
        {
            // Метка ФИО
            var lblFullName = new Label { Left = 12, Top = 20, Width = 120, Text = "ФИО:" };
            txtFullName = new TextBox { Left = 140, Top = 16, Width = 180 };

            // Метка даты
            var lblBirthday = new Label { Left = 12, Top = 55, Width = 120, Text = "Дата рождения:" };
            dtpBirthday = new DateTimePicker { Left = 140, Top = 52, Width = 180 };

            // Метка телефона
            var lblPhone = new Label { Left = 12, Top = 90, Width = 120, Text = "Телефон родителя:" };
            txtParentPhone = new TextBox { Left = 140, Top = 86, Width = 180 };

            // Кнопки формы
            btnSave = new Button { Left = 140, Top = 135, Width = 85, Text = "Сохранить" };
            btnCancel = new Button { Left = 235, Top = 135, Width = 85, Text = "Отмена" };

            // События кнопок
            btnSave.Click += BtnSave_Click;
            btnCancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };

            // Добавление контролов
            Controls.Add(lblFullName);
            Controls.Add(txtFullName);
            Controls.Add(lblBirthday);
            Controls.Add(dtpBirthday);
            Controls.Add(lblPhone);
            Controls.Add(txtParentPhone);
            Controls.Add(btnSave);
            Controls.Add(btnCancel);
        }

        // Сохранение записи
        private void BtnSave_Click(object sender, EventArgs e)
        {
            // Считывание полей
            string fullName = txtFullName.Text.Trim();
            string parentPhone = txtParentPhone.Text.Trim();

            // Проверка ФИО
            if (string.IsNullOrWhiteSpace(fullName))
                return;

            // Проверка телефона
            if (string.IsNullOrWhiteSpace(parentPhone))
                return;

            // Проверка формата
            if (!Regex.IsMatch(parentPhone, @"^\+7 \(\d{3}\) \d{7}$"))
                return;

            // Запись в БД
            try
            {
                _db.AddSportsman(new Sportsman
                {
                    FullName = fullName,
                    Birthday = dtpBirthday.Value.Date,
                    ParentPhone = parentPhone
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
