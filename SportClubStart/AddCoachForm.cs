using System;
using System.Windows.Forms;
using SportClubStart.Data;
using SportClubStart.Models;

namespace SportClubStart
{
    // Форма тренера
    public class AddCoachForm : Form
    {
        // Работа с БД
        private readonly SportClubDatabase _db;

        // Поле ФИО
        private TextBox txtFullName;

        // Поле вида
        private TextBox txtSportType;

        // Кнопка сохранить
        private Button btnSave;

        // Кнопка отмена
        private Button btnCancel;

        // Создание формы
        public AddCoachForm(SportClubDatabase db)
        {
            // Ссылка на БД
            _db = db;

            // Настройка окна
            Text = "Добавить тренера";
            Width = 360;
            Height = 210;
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

            // Метка спорта
            var lblSportType = new Label { Left = 12, Top = 55, Width = 120, Text = "Вид спорта:" };
            txtSportType = new TextBox { Left = 140, Top = 52, Width = 180 };

            // Кнопки формы
            btnSave = new Button { Left = 140, Top = 105, Width = 85, Text = "Сохранить" };
            btnCancel = new Button { Left = 235, Top = 105, Width = 85, Text = "Отмена" };

            // События кнопок
            btnSave.Click += BtnSave_Click;
            btnCancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };

            // Добавление контролов
            Controls.Add(lblFullName);
            Controls.Add(txtFullName);
            Controls.Add(lblSportType);
            Controls.Add(txtSportType);
            Controls.Add(btnSave);
            Controls.Add(btnCancel);
        }

        // Сохранение записи
        private void BtnSave_Click(object sender, EventArgs e)
        {
            // Считывание полей
            string fullName = txtFullName.Text.Trim();
            string sportType = txtSportType.Text.Trim();

            // Проверка ФИО
            if (string.IsNullOrWhiteSpace(fullName))
                return;

            // Проверка спорта
            if (string.IsNullOrWhiteSpace(sportType))
                return;

            // Запись в БД
            try
            {
                _db.AddCoach(new Coach
                {
                    FullName = fullName,
                    SportType = sportType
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
