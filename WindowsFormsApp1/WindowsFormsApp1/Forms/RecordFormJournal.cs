using System;
using System.Data;
using System.Windows.Forms;
using Npgsql;
using WindowsFormsApp1.Utils;

namespace WindowsFormsApp1
{
    public class RecordFormJournal : Form
    {
        private DataGridView dgv;
        private Button btnAdd, btnEdit, btnDelete, btnClose;

        public RecordFormJournal()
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
                Width = 700,
                Height = 300,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };

            btnAdd = new Button() { Left = 740, Top = 20, Width = 100, Text = "Добавить" };
            btnEdit = new Button() { Left = 740, Top = 60, Width = 100, Text = "Изменить" };
            btnDelete = new Button() { Left = 740, Top = 100, Width = 100, Text = "Удалить" };
            btnClose = new Button() { Left = 740, Top = 140, Width = 100, Text = "Закрыть" };

            btnAdd.Click += BtnAdd_Click;
            btnEdit.Click += BtnEdit_Click;
            btnDelete.Click += BtnDelete_Click;
            btnClose.Click += (s, e) => this.Close();

            Controls.AddRange(new Control[] { dgv, btnAdd, btnEdit, btnDelete, btnClose });

            this.Text = "Журнал выездов";
            this.ClientSize = new System.Drawing.Size(860, 350);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.StartPosition = FormStartPosition.CenterParent;
        }

        private void LoadData()
        {
            try
            {
                using (var conn = Db.GetConnection())
                {
                    // Выбираем журнал с привязкой к авто и маршрутам
                    string query = @"
                        SELECT j.id, j.time_out, j.time_in, a.num AS auto_number, r.name AS route_name
                        FROM journal j
                        JOIN auto a ON j.auto_id = a.id
                        JOIN routes r ON j.route_id = r.id
                        ORDER BY j.id";

                    var da = new NpgsqlDataAdapter(query, conn);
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

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            using (var form = new AddJournalForm())
            {
                if (form.ShowDialog() == DialogResult.OK)
                    LoadData();
            }
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            if (dgv.SelectedRows.Count == 0) return;

            int id = Convert.ToInt32(dgv.SelectedRows[0].Cells["id"].Value);
            DateTime timeOut = Convert.ToDateTime(dgv.SelectedRows[0].Cells["time_out"].Value);
            DateTime? timeIn = dgv.SelectedRows[0].Cells["time_in"].Value == DBNull.Value
                ? (DateTime?)null
                : Convert.ToDateTime(dgv.SelectedRows[0].Cells["time_in"].Value);
            int autoId = Convert.ToInt32(dgv.SelectedRows[0].Cells["auto_id"].Value);
            int routeId = Convert.ToInt32(dgv.SelectedRows[0].Cells["route_id"].Value);

            using (var form = new AddJournalForm(id, timeOut, timeIn, autoId, routeId))
            {
                if (form.ShowDialog() == DialogResult.OK)
                    LoadData();
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (dgv.SelectedRows.Count == 0) return;

            int id = Convert.ToInt32(dgv.SelectedRows[0].Cells["id"].Value);

            if (MessageBox.Show("Удалить выбранную запись журнала?", "Подтверждение",
                MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try
                {
                    using (var conn = Db.GetConnection())
                    {
                        var cmd = new NpgsqlCommand("DELETE FROM journal WHERE id=@id", conn);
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
