using System;
using System.Windows.Forms;
using Npgsql;
using WindowsFormsApp1.Utils;

namespace WindowsFormsApp1
{
    public class RecordForm : Form
    {
        private TextBox txtId;
        private DateTimePicker dtpTimeOut;
        private DateTimePicker dtpTimeIn;
        private ComboBox cmbAuto;
        private ComboBox cmbRoute;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnClose;

        public RecordForm()
        {
            InitializeForm();
            LoadAutos();
            LoadRoutes();
        }

        private void InitializeForm()
        {
            txtId = new TextBox { Left = 20, Top = 20, Width = 200, ReadOnly = true };
            dtpTimeOut = new DateTimePicker { Left = 20, Top = 60, Width = 200, Format = DateTimePickerFormat.Custom, CustomFormat = "yyyy-MM-dd HH:mm" };
            dtpTimeIn = new DateTimePicker { Left = 20, Top = 100, Width = 200, Format = DateTimePickerFormat.Custom, CustomFormat = "yyyy-MM-dd HH:mm", ShowCheckBox = true };
            cmbAuto = new ComboBox { Left = 20, Top = 140, Width = 200, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbRoute = new ComboBox { Left = 20, Top = 180, Width = 200, DropDownStyle = ComboBoxStyle.DropDownList };

            btnAdd = new Button { Left = 250, Top = 20, Width = 100, Text = "Добавить" };
            btnUpdate = new Button { Left = 250, Top = 60, Width = 100, Text = "Изменить" };
            btnDelete = new Button { Left = 250, Top = 100, Width = 100, Text = "Удалить" };
            btnClose = new Button { Left = 250, Top = 140, Width = 100, Text = "Закрыть" };

            btnAdd.Click += BtnAdd_Click;
            btnUpdate.Click += BtnUpdate_Click;
            btnDelete.Click += BtnDelete_Click;
            btnClose.Click += (s, e) => Close();

            Controls.AddRange(new Control[] { txtId, dtpTimeOut, dtpTimeIn, cmbAuto, cmbRoute, btnAdd, btnUpdate, btnDelete, btnClose });

            Text = "Запись журнала";
            ClientSize = new System.Drawing.Size(400, 250);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
        }

        private void LoadAutos()
        {
            try
            {
                using (var conn = Db.GetConnection())
                {
                    var cmd = new NpgsqlCommand("SELECT id, num FROM auto ORDER BY num", conn);
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            cmbAuto.Items.Add(new ComboboxItem { Text = reader.GetString(1), Value = reader.GetInt32(0) });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки авто: " + ex.Message);
            }
        }

        private void LoadRoutes()
        {
            try
            {
                using (var conn = Db.GetConnection())
                {
                    var cmd = new NpgsqlCommand("SELECT id, name FROM routes ORDER BY name", conn);
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            cmbRoute.Items.Add(new ComboboxItem { Text = reader.GetString(1), Value = reader.GetInt32(0) });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки маршрутов: " + ex.Message);
            }
        }

        public void LoadData(int id, DateTime timeOut, DateTime? timeIn, int autoId, int routeId)
        {
            txtId.Text = id.ToString();
            dtpTimeOut.Value = timeOut;
            if (timeIn.HasValue) { dtpTimeIn.Value = timeIn.Value; dtpTimeIn.Checked = true; }
            else dtpTimeIn.Checked = false;

            foreach (ComboboxItem item in cmbAuto.Items)
                if ((int)item.Value == autoId) { cmbAuto.SelectedItem = item; break; }

            foreach (ComboboxItem item in cmbRoute.Items)
                if ((int)item.Value == routeId) { cmbRoute.SelectedItem = item; break; }
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                using (var conn = Db.GetConnection())
                {
                    var cmd = new NpgsqlCommand("INSERT INTO journal (time_out, time_in, auto_id, route_id) VALUES (@timeOut, @timeIn, @autoId, @routeId)", conn);
                    cmd.Parameters.AddWithValue("timeOut", dtpTimeOut.Value);
                    cmd.Parameters.AddWithValue("timeIn", dtpTimeIn.Checked ? (object)dtpTimeIn.Value : DBNull.Value);
                    cmd.Parameters.AddWithValue("autoId", ((ComboboxItem)cmbAuto.SelectedItem).Value);
                    cmd.Parameters.AddWithValue("routeId", ((ComboboxItem)cmbRoute.SelectedItem).Value);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Запись добавлена!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                using (var conn = Db.GetConnection())
                {
                    var cmd = new NpgsqlCommand("UPDATE journal SET time_out=@timeOut, time_in=@timeIn, auto_id=@autoId, route_id=@routeId WHERE id=@id", conn);
                    cmd.Parameters.AddWithValue("id", int.Parse(txtId.Text));
                    cmd.Parameters.AddWithValue("timeOut", dtpTimeOut.Value);
                    cmd.Parameters.AddWithValue("timeIn", dtpTimeIn.Checked ? (object)dtpTimeIn.Value : DBNull.Value);
                    cmd.Parameters.AddWithValue("autoId", ((ComboboxItem)cmbAuto.SelectedItem).Value);
                    cmd.Parameters.AddWithValue("routeId", ((ComboboxItem)cmbRoute.SelectedItem).Value);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Запись обновлена!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                using (var conn = Db.GetConnection())
                {
                    var cmd = new NpgsqlCommand("DELETE FROM journal WHERE id=@id", conn);
                    cmd.Parameters.AddWithValue("id", int.Parse(txtId.Text));
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Запись удалена!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // RecordForm
            // 
            this.ClientSize = new System.Drawing.Size(429, 253);
            this.Name = "RecordForm";
            this.Load += new System.EventHandler(this.RecordForm_Load);
            this.ResumeLayout(false);

        }

        private void RecordForm_Load(object sender, EventArgs e)
        {

        }
    }
}
