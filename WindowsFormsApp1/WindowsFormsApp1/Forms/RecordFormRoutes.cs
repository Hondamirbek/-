using Npgsql;
using System;
using System.Data;
using System.Windows.Forms;
using WindowsFormsApp1.Utils;

namespace WindowsFormsApp1
{
    public class RecordFormRoutes : Form
    {
        private DataGridView dgv;
        private Button btnAdd, btnEdit, btnDelete, btnClose;

        public RecordFormRoutes()
        {
            InitializeComponent();
            LoadData();
        }

        private void InitializeComponent()
        {
            dgv = new DataGridView()
            {
                Left = 20,
                Top = 20,
                Width = 500,
                Height = 300,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                MultiSelect = false
            };

            btnAdd = new Button() { Left = 550, Top = 20, Width = 100, Text = "Добавить" };
            btnEdit = new Button() { Left = 550, Top = 60, Width = 100, Text = "Изменить" };
            btnDelete = new Button() { Left = 550, Top = 100, Width = 100, Text = "Удалить" };
            btnClose = new Button() { Left = 550, Top = 140, Width = 100, Text = "Закрыть" };

            btnAdd.Click += BtnAdd_Click;
            btnEdit.Click += BtnEdit_Click;
            btnDelete.Click += BtnDelete_Click;
            btnClose.Click += (s, e) => this.Close();

            Controls.AddRange(new Control[] { dgv, btnAdd, btnEdit, btnDelete, btnClose });

            this.Text = "Маршруты";
            this.ClientSize = new System.Drawing.Size(700, 350);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.StartPosition = FormStartPosition.CenterParent;
        }

        // Основная загрузка
        public void LoadData()
        {
            try
            {
                using (var conn = Db.GetConnection())
                {
                    var da = new NpgsqlDataAdapter("SELECT id, name FROM routes ORDER BY id", conn);
                    var dt = new DataTable();
                    da.Fill(dt);
                    dgv.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки данных: " + ex.Message);
            }
        }

        // Перегрузка: после изменения возвращаемся на изменённую строку
        public void LoadData(int id, string name)
        {
            LoadData(); // обновление таблицы

            try
            {
                foreach (DataGridViewRow row in dgv.Rows)
                {
                    if (row.IsNewRow) continue;

                    int rowId = Convert.ToInt32(row.Cells["id"].Value);

                    if (rowId == id)
                    {
                        row.Selected = true;
                        dgv.CurrentCell = row.Cells["name"];
                        dgv.FirstDisplayedScrollingRowIndex = row.Index;
                        break;
                    }
                }
            }
            catch
            {
                // не критично, просто не выделим строку
            }
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            using (var form = new AddRouteForm())
            {
                if (form.ShowDialog() == DialogResult.OK)
                    LoadData();
            }
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            if (dgv.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите маршрут для изменения!");
                return;
            }

            int id = Convert.ToInt32(dgv.SelectedRows[0].Cells["id"].Value);
            string name = dgv.SelectedRows[0].Cells["name"].Value.ToString();

            using (var form = new AddRouteForm(id, name))
            {
                if (form.ShowDialog() == DialogResult.OK)
                    LoadData(id, name);
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (dgv.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите маршрут для удаления!");
                return;
            }

            int id = Convert.ToInt32(dgv.SelectedRows[0].Cells["id"].Value);

            if (MessageBox.Show("Удалить выбранный маршрут?", "Подтверждение",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try
                {
                    using (var conn = Db.GetConnection())
                    {
                        var cmd = new NpgsqlCommand("DELETE FROM routes WHERE id=@id", conn);
                        cmd.Parameters.AddWithValue("id", id);
                        cmd.ExecuteNonQuery();
                    }

                    LoadData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при удалении: " + ex.Message);
                }
            }
        }
    }
}
