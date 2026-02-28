using System;
using System.Data;
using System.Windows.Forms;
using SportClubStart.Data;

namespace SportClubStart
{
    // Главное окно
    public partial class MainForm : Form
    {
        // Работа с БД
        private readonly SportClubDatabase _db;
        private DataTable _currentReportTable;
        private ReportType _currentReportType = ReportType.None;

        private enum ReportType
        {
            None,
            Truants,
            CoachStats,
            ChildActivity
        }

        // Создание
        public MainForm() : this(new SportClubDatabase())
        {
        }

        // Инициализация
        public MainForm(SportClubDatabase db)
        {
            InitializeComponent();

            // Заголовки
            btnChildActivity.Text = "Активность детей";
            Text = "Спортклуб (отчёты)";

            // База
            _db = db;
            _db.EnsureDatabase();

            // Период по умолчанию
            dtpStart.Value = DateTime.Now.AddMonths(-1);
            dtpEnd.Value = DateTime.Now;

            txtFio.TextChanged += txtFio_TextChanged;
            dtpStart.ValueChanged += PeriodChanged;
            dtpEnd.ValueChanged += PeriodChanged;
        }

        // Прогульщики
        private void btnTruants_Click(object sender, EventArgs e)
        {
            _currentReportType = ReportType.Truants;
            ReloadCurrentReport();
        }

        // Статистика тренеров
        private void btnCoachStats_Click(object sender, EventArgs e)
        {
            _currentReportType = ReportType.CoachStats;
            ReloadCurrentReport();
        }

        // Активность детей
        private void btnChildActivity_Click(object sender, EventArgs e)
        {
            _currentReportType = ReportType.ChildActivity;
            ReloadCurrentReport();
        }

        // Добавить посещение
        private void btnAddAttendance_Click(object sender, EventArgs e)
        {
            using (var addForm = new AddAttendanceForm(_db))
            {
                addForm.ShowDialog();
            }
        }

        // Добавить спортсмена
        private void btnAddSportsman_Click(object sender, EventArgs e)
        {
            using (var addForm = new AddSportsmanForm(_db))
            {
                addForm.ShowDialog();
            }
        }

        // Добавить тренера
        private void btnAddCoach_Click(object sender, EventArgs e)
        {
            using (var addForm = new AddCoachForm(_db))
            {
                addForm.ShowDialog();
            }
        }

        // Показ отчёта
        private void ShowTable(DataTable table)
        {
            _currentReportTable = table;
            ApplyFioFilter();
        }

        // Перезагрузка текущего отчета
        private void ReloadCurrentReport()
        {
            if (dtpStart.Value.Date > dtpEnd.Value.Date)
                return;

            DataTable table = null;

            switch (_currentReportType)
            {
                case ReportType.Truants:
                    table = _db.GetTruantsReport(dtpStart.Value, dtpEnd.Value);
                    break;
                case ReportType.CoachStats:
                    table = _db.GetCoachStatsReport(dtpStart.Value, dtpEnd.Value);
                    break;
                case ReportType.ChildActivity:
                    table = _db.GetChildrenActivityReport(dtpStart.Value, dtpEnd.Value);
                    break;
            }

            if (table != null)
                ShowTable(table);
        }

        // Изменение периода
        private void PeriodChanged(object sender, EventArgs e)
        {
            if (_currentReportType != ReportType.None)
                ReloadCurrentReport();
        }

        // Изменение текста ФИО
        private void txtFio_TextChanged(object sender, EventArgs e)
        {
            ApplyFioFilter();
        }

        // Применение фильтра по ФИО
        private void ApplyFioFilter()
        {
            if (_currentReportTable == null)
                return;

            string fioText = (txtFio.Text ?? string.Empty).Trim();
            DataTable shownTable = _currentReportTable.Copy();
            string nameColumn = GetNameColumn(shownTable);

            if (!string.IsNullOrWhiteSpace(fioText) && !string.IsNullOrEmpty(nameColumn))
            {
                string findText = fioText.ToLower();

                for (int i = shownTable.Rows.Count - 1; i >= 0; i--)
                {
                    string value = Convert.ToString(shownTable.Rows[i][nameColumn]) ?? string.Empty;
                    if (!value.ToLower().Contains(findText))
                        shownTable.Rows.RemoveAt(i);
                }
            }

            dgvReport.DataSource = shownTable;
            dgvReport.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);
            dgvReport.ReadOnly = true;
        }

        // Определение колонки ФИО
        private static string GetNameColumn(DataTable table)
        {
            string[] variants = { "ФИО", "ФИО ребенка", "Ребенок", "Тренер" };

            foreach (string col in variants)
            {
                if (table.Columns.Contains(col))
                    return col;
            }

            return null;
        }

        private void MainForm_Load(object sender, EventArgs e)
        {

        }
    }
}
