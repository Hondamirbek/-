using System;
using System.Data;
using System.IO;
using System.Windows.Forms;
using Npgsql;
using OfficeOpenXml; // EPPlus
using WindowsFormsApp1.Utils;

namespace WindowsFormsApp1
{
    public class ReportsForm : Form
    {
        private TabControl tabControl;
        private TabPage tabReport1, tabReport2;
        private DataGridView dgvReport1, dgvReport2;
        private Button btnSaveReport1Txt, btnSaveReport2Txt;
        private Button btnSaveReport1Excel, btnSaveReport2Excel;

        public ReportsForm()
        {
            InitializeComponent();
            LoadReports();
        }

        private void InitializeComponent()
        {
            // Вкладки
            tabControl = new TabControl { Dock = DockStyle.Top, Height = 300 };
            tabReport1 = new TabPage("Сотрудники и автомобили");
            tabReport2 = new TabPage("Журнал маршрутов");
            tabControl.TabPages.Add(tabReport1);
            tabControl.TabPages.Add(tabReport2);

            // DataGridView
            dgvReport1 = new DataGridView { Dock = DockStyle.Fill, ReadOnly = true, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };
            dgvReport2 = new DataGridView { Dock = DockStyle.Fill, ReadOnly = true, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };
            tabReport1.Controls.Add(dgvReport1);
            tabReport2.Controls.Add(dgvReport2);

            // Кнопки TXT
            btnSaveReport1Txt = new Button { Text = "Сохранить Report1 TXT", Top = 310, Left = 20, Width = 150 };
            btnSaveReport2Txt = new Button { Text = "Сохранить Report2 TXT", Top = 310, Left = 180, Width = 150 };
            btnSaveReport1Txt.Click += (s, e) => SaveDataTableToTxt((DataTable)dgvReport1.DataSource, "Report1");
            btnSaveReport2Txt.Click += (s, e) => SaveDataTableToTxt((DataTable)dgvReport2.DataSource, "Report2");

            // Кнопки Excel
            btnSaveReport1Excel = new Button { Text = "Сохранить Report1 Excel", Top = 350, Left = 20, Width = 150 };
            btnSaveReport2Excel = new Button { Text = "Сохранить Report2 Excel", Top = 350, Left = 180, Width = 150 };
            btnSaveReport1Excel.Click += (s, e) => SaveDataTableToExcel((DataTable)dgvReport1.DataSource, "Report1");
            btnSaveReport2Excel.Click += (s, e) => SaveDataTableToExcel((DataTable)dgvReport2.DataSource, "Report2");

            // Настройки формы
            Controls.Add(tabControl);
            Controls.Add(btnSaveReport1Txt);
            Controls.Add(btnSaveReport2Txt);
            Controls.Add(btnSaveReport1Excel);
            Controls.Add(btnSaveReport2Excel);
            Text = "Отчеты автопарка";
            ClientSize = new System.Drawing.Size(800, 420);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
        }

        private void LoadReports()
        {
            using (var conn = Db.GetConnection())
            {
                // Отчет 1: Сотрудники и автомобили
                var cmd1 = new NpgsqlCommand(
                    @"SELECT p.first_name AS Имя, p.last_name AS Фамилия, p.father_name AS Отчество,
                             a.num AS Номер, a.mark AS Марка, a.color AS Цвет
                      FROM auto_personnel p
                      JOIN auto a ON a.personal_id = p.id", conn);
                var dt1 = new DataTable();
                dt1.Load(cmd1.ExecuteReader());
                dgvReport1.DataSource = dt1;

                // Отчет 2: Журнал маршрутов
                var cmd2 = new NpgsqlCommand(
                    @"SELECT j.time_out AS Время_выезда, j.time_in AS Время_возврата,
                             a.num AS Авто_№, a.mark AS Марка, p.first_name AS Имя, p.last_name AS Фамилия, r.name AS Маршрут
                      FROM journal j
                      JOIN auto a ON j.auto_id = a.id
                      JOIN auto_personnel p ON a.personal_id = p.id
                      JOIN routes r ON j.route_id = r.id", conn);
                var dt2 = new DataTable();
                dt2.Load(cmd2.ExecuteReader());
                dgvReport2.DataSource = dt2;
            }
        }

        private void SaveDataTableToTxt(DataTable dt, string defaultName)
        {
            using (var fbd = new FolderBrowserDialog())
            {
                if (fbd.ShowDialog() != DialogResult.OK) return;
                string path = Path.Combine(fbd.SelectedPath, defaultName + ".txt");

                using (var writer = new StreamWriter(path))
                {
                    for (int i = 0; i < dt.Columns.Count; i++)
                        writer.Write(dt.Columns[i].ColumnName + (i < dt.Columns.Count - 1 ? "\t" : "\n"));

                    foreach (DataRow row in dt.Rows)
                    {
                        for (int i = 0; i < dt.Columns.Count; i++)
                            writer.Write(row[i].ToString() + (i < dt.Columns.Count - 1 ? "\t" : "\n"));
                    }
                }
                MessageBox.Show("Отчет сохранен: " + path);
            }
        }

        private void SaveDataTableToExcel(DataTable dt, string defaultName)
        {
            using (var fbd = new FolderBrowserDialog())
            {
                if (fbd.ShowDialog() != DialogResult.OK) return;
                string path = Path.Combine(fbd.SelectedPath, defaultName + ".xlsx");

                // EPPlus 8+ новая лицензия
                ExcelPackage.License.SetNonCommercialPersonal("Ваше имя");

                using (var package = new ExcelPackage())
                {
                    var ws = package.Workbook.Worksheets.Add(defaultName);

                    for (int i = 0; i < dt.Columns.Count; i++)
                        ws.Cells[1, i + 1].Value = dt.Columns[i].ColumnName;

                    for (int i = 0; i < dt.Rows.Count; i++)
                        for (int j = 0; j < dt.Columns.Count; j++)
                            ws.Cells[i + 2, j + 1].Value = dt.Rows[i][j];

                    ws.Cells[ws.Dimension.Address].AutoFitColumns();
                    package.SaveAs(new FileInfo(path));
                }

                MessageBox.Show("Отчет сохранен: " + path);
            }
        }
    }
}
