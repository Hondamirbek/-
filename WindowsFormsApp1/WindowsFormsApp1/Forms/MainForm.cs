using Npgsql;
using System;
using System.Data;
using System.Windows.Forms;
using System.Xml.Linq;
using WindowsFormsApp1.Utils;

namespace WindowsFormsApp1
{
    public class MainForm : Form
    {
        private MenuStrip menu;
        private DataGridView grid;
        private string currentTable = "journal"; // какая таблица сейчас загружена

        public MainForm()
        {
            InitializeForm();
            LoadJournal(); // по умолчанию загружаем журнал

            // Двойной клик по строке
            grid.CellDoubleClick += Grid_CellDoubleClick;
        }

        private void InitializeForm()
        {
            menu = new MenuStrip();

            // СПРАВОЧНИКИ
            var menuSprav = new ToolStripMenuItem("СПРАВОЧНИКИ");
            var menuSpravPersonnel = new ToolStripMenuItem("Сотрудники");
            var menuSpravTransport = new ToolStripMenuItem("Транспорт");
            var menuSpravRoutes = new ToolStripMenuItem("Маршруты");

            menuSpravPersonnel.Click += (s, e) => LoadPersonnel();
            menuSpravTransport.Click += (s, e) => LoadTransport();
            menuSpravRoutes.Click += (s, e) => LoadRoutes();

            menuSprav.DropDownItems.Add(menuSpravPersonnel);
            menuSprav.DropDownItems.Add(menuSpravTransport);
            menuSprav.DropDownItems.Add(menuSpravRoutes);

            // ЖУРНАЛЫ
            var menuZhurnal = new ToolStripMenuItem("ЖУРНАЛЫ");
            var menuJournal = new ToolStripMenuItem("Журнал");
            menuJournal.Click += (s, e) => LoadJournal();
            menuZhurnal.DropDownItems.Add(menuJournal);

            // ОТЧЕТЫ
            var menuOtchety = new ToolStripMenuItem("ОТЧЕТЫ");
            var menuReport1 = new ToolStripMenuItem("Отчет 1");
            var menuReport2 = new ToolStripMenuItem("Отчет 2");
            menuReport1.Click += (s, e) => MessageBox.Show("Вывод Отчета 1");
            menuReport2.Click += (s, e) => MessageBox.Show("Вывод Отчета 2");
            menuOtchety.DropDownItems.Add(menuReport1);
            menuOtchety.DropDownItems.Add(menuReport2);

            menu.Items.Add(menuSprav);
            menu.Items.Add(menuZhurnal);
            menu.Items.Add(menuOtchety);

            // DataGridView
            grid = new DataGridView
            {
                Left = 10,
                Top = 30,
                Width = 760,
                Height = 500,
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect
            };

            Controls.Add(menu);
            Controls.Add(grid);

            MainMenuStrip = menu;
            Text = "Главное меню";
            ClientSize = new System.Drawing.Size(800, 600);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
        }

        private void Grid_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            try
            {
                if (currentTable == "journal")
                {
                    int id = Convert.ToInt32(grid.Rows[e.RowIndex].Cells["id"].Value);
                    DateTime timeOut = Convert.ToDateTime(grid.Rows[e.RowIndex].Cells["time_out"].Value);
                    DateTime? timeIn = grid.Rows[e.RowIndex].Cells["time_in"].Value as DateTime?;
                    int autoId = Convert.ToInt32(grid.Rows[e.RowIndex].Cells["auto_id"].Value);
                    int routeId = Convert.ToInt32(grid.Rows[e.RowIndex].Cells["route_id"].Value);

                    RecordForm form = new RecordForm();
                    form.LoadData(id, timeOut, timeIn, autoId, routeId);
                    form.ShowDialog();

                    LoadJournal();
                }
                else if (currentTable == "personnel")
                {
                    int id = Convert.ToInt32(grid.Rows[e.RowIndex].Cells["id"].Value);
                    RecordFormPersonnel form = new RecordFormPersonnel();
                    form.LoadData(
                        id,
                        grid.Rows[e.RowIndex].Cells["first_name"].Value.ToString(),
                        grid.Rows[e.RowIndex].Cells["last_name"].Value.ToString(),
                        grid.Rows[e.RowIndex].Cells["father_name"].Value.ToString()
                    );
                    form.ShowDialog();

                    LoadPersonnel();
                }
                else if (currentTable == "transport")
                {
                    int id = Convert.ToInt32(grid.Rows[e.RowIndex].Cells["id"].Value);
                    int personalId = Convert.ToInt32(grid.Rows[e.RowIndex].Cells["personal_id"].Value);
                    string driver = grid.Rows[e.RowIndex].Cells["driver"].Value.ToString();

                    RecordFormTransport form = new RecordFormTransport();
                    form.LoadData(
                        id,
                        grid.Rows[e.RowIndex].Cells["num"].Value.ToString(),
                        grid.Rows[e.RowIndex].Cells["color"].Value.ToString(),
                        grid.Rows[e.RowIndex].Cells["mark"].Value.ToString(),
                        personalId,
                        driver
                    );
                    form.ShowDialog();

                    LoadTransport();
                }
                else if (currentTable == "routes")
                {
                    int id = Convert.ToInt32(grid.Rows[e.RowIndex].Cells["id"].Value);
                    RecordFormRoutes form = new RecordFormRoutes();
                    form.LoadData(id, grid.Rows[e.RowIndex].Cells["name"].Value.ToString());
                    form.ShowDialog();

                    LoadRoutes();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка открытия записи: " + ex.Message);
            }
        }

        private void LoadJournal()
        {
            currentTable = "journal";
            string sql = @"
                SELECT j.id, j.time_out, j.time_in, a.num AS auto_num, r.name AS route_name, j.auto_id, j.route_id
                FROM journal j
                JOIN auto a ON j.auto_id = a.id
                JOIN routes r ON j.route_id = r.id
                ORDER BY j.time_out DESC";
            LoadTableWithFK(sql);
        }

        private void LoadPersonnel()
        {
            currentTable = "personnel";
            string sql = "SELECT id, first_name, last_name, father_name FROM auto_personnel ORDER BY id";
            LoadTableWithFK(sql);
        }

        private void LoadTransport()
        {
            currentTable = "transport";
            string sql = @"
                SELECT a.id, a.num, a.color, a.mark, a.personal_id, p.first_name || ' ' || p.last_name AS driver
                FROM auto a
                JOIN auto_personnel p ON a.personal_id = p.id
                ORDER BY a.id";
            LoadTableWithFK(sql);
        }

        private void LoadRoutes()
        {
            currentTable = "routes";
            string sql = "SELECT id, name FROM routes ORDER BY id";
            LoadTableWithFK(sql);
        }

        private void LoadTableWithFK(string sql)
        {
            try
            {
                using (var conn = Db.GetConnection())
                {
                    var cmd = new NpgsqlCommand(sql, conn);
                    var adapter = new NpgsqlDataAdapter(cmd);
                    var table = new DataTable();
                    adapter.Fill(table);
                    grid.DataSource = table;

                    foreach (DataGridViewColumn col in grid.Columns)
                        col.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки данных: " + ex.Message);
            }
        }
    }
}
