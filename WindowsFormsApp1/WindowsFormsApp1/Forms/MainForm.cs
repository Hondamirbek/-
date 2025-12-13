using Npgsql;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using WindowsFormsApp1.Utils;

namespace WindowsFormsApp1
{
    public class MainForm : Form
    {
        private MenuStrip menu;
        private DataGridView grid;
        private string currentTable = "journal";

        private Button btnRole; // кнопка переключения роли
        private Button btnExit; // кнопка выхода
        private string currentRole;

        public MainForm(string role)
        {
            currentRole = role;
            InitializeForm();
            LoadJournal();
            grid.CellDoubleClick += Grid_CellDoubleClick;
        }

        private void InitializeForm()
        {
            Text = "Главное меню";
            ClientSize = new Size(1000, 650);
            FormBorderStyle = FormBorderStyle.Sizable;
            MaximizeBox = true;

            // ------------------- Меню -------------------
            menu = new MenuStrip();

            var menuSprav = new ToolStripMenuItem("СПРАВОЧНИКИ");
            var menuSpravPersonnel = new ToolStripMenuItem("Сотрудники");
            var menuSpravTransport = new ToolStripMenuItem("Транспорт");
            var menuSpravRoutes = new ToolStripMenuItem("Маршруты");

            menuSpravPersonnel.Click += delegate { LoadPersonnel(); };
            menuSpravTransport.Click += delegate { LoadTransport(); };
            menuSpravRoutes.Click += delegate { LoadRoutes(); };

            menuSprav.DropDownItems.Add(menuSpravPersonnel);
            menuSprav.DropDownItems.Add(menuSpravTransport);
            menuSprav.DropDownItems.Add(menuSpravRoutes);

            var menuZhurnal = new ToolStripMenuItem("ЖУРНАЛЫ");
            var menuJournal = new ToolStripMenuItem("Журнал");
            menuJournal.Click += delegate { LoadJournal(); };
            menuZhurnal.DropDownItems.Add(menuJournal);

            var menuOtchety = new ToolStripMenuItem("ОТЧЕТЫ");
            menuOtchety.Click += delegate
            {
                ReportsForm f = new ReportsForm();
                f.ShowDialog();
            };

            menu.Items.Add(menuSprav);
            menu.Items.Add(menuZhurnal);
            menu.Items.Add(menuOtchety);

            // ------------------- DataGridView -------------------
            grid = new DataGridView();
            grid.Left = 10;
            grid.Top = 30;
            grid.Width = ClientSize.Width - 20;
            grid.Height = ClientSize.Height - 100;
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

            // ------------------- Кнопки -------------------
            btnRole = new Button();
            btnRole.Text = "Роль: " + currentRole;
            btnRole.Size = new Size(130, 35);
            btnRole.Location = new Point(10, ClientSize.Height - 50);
            btnRole.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnRole.Click += BtnRole_Click;

            btnExit = new Button();
            btnExit.Text = "Выход";
            btnExit.Size = new Size(120, 35);
            btnExit.Location = new Point(ClientSize.Width - 140, ClientSize.Height - 50);
            btnExit.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnExit.Click += delegate { Application.Exit(); };

            // ------------------- Добавление контролов -------------------
            Controls.Add(menu);
            Controls.Add(grid);
            Controls.Add(btnRole);
            Controls.Add(btnExit);
            MainMenuStrip = menu;

            this.Resize += MainForm_Resize;
        }

        private void MainForm_Resize(object sender, EventArgs e)
        {
            btnRole.Location = new Point(10, ClientSize.Height - 50);
            btnExit.Location = new Point(ClientSize.Width - 140, ClientSize.Height - 50);
            grid.Width = ClientSize.Width - 20;
            grid.Height = ClientSize.Height - 100;
        }

        private void BtnRole_Click(object sender, EventArgs e)
        {
            if (currentRole == "User")
                currentRole = "Admin";
            else
                currentRole = "User";

            btnRole.Text = "Роль: " + currentRole;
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
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }

        private void LoadJournal()
        {
            currentTable = "journal";
            string sql = @"
                SELECT j.id, j.time_out, j.time_in, a.num AS auto_num, r.name AS route_name,
                       j.auto_id, j.route_id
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
                SELECT a.id, a.num, a.color, a.mark, a.personal_id,
                       p.first_name || ' ' || p.last_name AS driver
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
            NpgsqlConnection conn = null;
            NpgsqlCommand cmd = null;
            NpgsqlDataAdapter da = null;
            DataTable table = null;

            try
            {
                conn = Db.GetConnection();
                cmd = new NpgsqlCommand(sql, conn);
                da = new NpgsqlDataAdapter(cmd);
                table = new DataTable();
                da.Fill(table);
                grid.DataSource = table;

                foreach (DataGridViewColumn col in grid.Columns)
                    col.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки таблицы: " + ex.Message);
            }
            finally
            {
                if (conn != null) conn.Close();
            }
        }
    }
}
