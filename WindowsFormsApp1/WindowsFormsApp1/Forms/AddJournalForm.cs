using System;
using System.Data;
using System.Windows.Forms;
using Npgsql;
using WindowsFormsApp1.Utils;

namespace WindowsFormsApp1
{
    public class AddJournalForm : Form
    {
        private ComboBox cbAuto, cbRoute;
        private DateTimePicker dtpTimeOut, dtpTimeIn;
        private Button btnSave, btnCancel;
        private int journalId = 0; // если редактируем

        public AddJournalForm()
        {
            InitializeComponent();
            LoadComboBoxes();
        }

        public AddJournalForm(int id, DateTime timeOut, DateTime? timeIn, int autoId, int routeId) : this()
        {
            journalId = id;
            dtpTimeOut.Value = timeOut;
            dtpTimeIn.Value = timeIn ?? DateTime.Now;

            cbAuto.SelectedValue = autoId;
            cbRoute.SelectedValue = routeId;
        }

        private void InitializeComponent()
        {
            Label lblAuto = new Label() { Left = 20, Top = 20, Width = 80, Text = "Автомобиль" };
            cbAuto = new ComboBox() { Left = 110, Top = 20, Width = 200, DropDownStyle = ComboBoxStyle.DropDownList };

            Label lblRoute = new Label() { Left = 20, Top = 60, Width = 80, Text = "Маршрут" };
            cbRoute = new ComboBox() { Left = 110, Top = 60, Width = 200, DropDownStyle = ComboBoxStyle.DropDownList };

            Label lblTimeOut = new Label() { Left = 20, Top = 100, Width = 80, Text = "Время выезда" };
            dtpTimeOut = new DateTimePicker() { Left = 110, Top = 100, Width = 200, Format = DateTimePickerFormat.Custom, CustomFormat = "yyyy-MM-dd HH:mm" };

            Label lblTimeIn = new Label() { Left = 20, Top = 140, Width = 80, Text = "Время приезда" };
            dtpTimeIn = new DateTimePicker() { Left = 110, Top = 140, Width = 200, Format = DateTimePickerFormat.Custom, CustomFormat = "yyyy-MM-dd HH:mm" };

            btnSave = new Button() { Left = 50, Top = 180, Width = 100, Text = "Сохранить" };
            btnCancel = new Button() { Left = 180, Top = 180, Width = 100, Text = "Отмена" };

            btnSave.Click += BtnSave_Click;
            btnCancel.Click += (s, e) => this.Close();

            Controls.AddRange(new Control[] { lblAuto, cbAuto, lblRoute, cbRoute, lblTimeOut, dtpTimeOut, lblTimeIn, dtpTimeIn, btnSave, btnCancel });

            this.Text = "Добавить/Редактировать запись журнала";
            this.ClientSize = new System.Drawing.Size(350, 230);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.StartPosition = FormStartPosition.CenterParent;
        }

        private void LoadComboBoxes()
        {
            try
            {
                using (var conn = Db.GetConnection())
                {
                    // Автомобили
                    var daAuto = new NpgsqlDataAdapter("SELECT id, num FROM auto ORDER BY id", conn);
                    var dtAuto = new DataTable();
                    daAuto.Fill(dtAuto);
                    cbAuto.DataSource = dtAuto;
                    cbAuto.DisplayMember = "num";
                    cbAuto.ValueMember = "id";

                    // Маршруты
                    var daRoute = new NpgsqlDataAdapter("SELECT id, name FROM routes ORDER BY id", conn);
                    var dtRoute = new DataTable();
                    daRoute.Fill(dtRoute);
                    cbRoute.DataSource = dtRoute;
                    cbRoute.DisplayMember = "name";
                    cbRoute.ValueMember = "id";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки данных: " + ex.Message);
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (cbAuto.SelectedIndex < 0 || cbRoute.SelectedIndex < 0)
            {
                MessageBox.Show("Выберите автомобиль и маршрут!");
                return;
            }

            try
            {
                using (var conn = Db.GetConnection())
                {
                    NpgsqlCommand cmd;
                    if (journalId == 0) // добавление
                    {
                        cmd = new NpgsqlCommand(
                            "INSERT INTO journal(time_out, time_in, auto_id, route_id) VALUES(@to, @ti, @auto, @route)", conn);
                    }
                    else // редактирование
                    {
                        cmd = new NpgsqlCommand(
                            "UPDATE journal SET time_out=@to, time_in=@ti, auto_id=@auto, route_id=@route WHERE id=@id", conn);
                        cmd.Parameters.AddWithValue("id", journalId);
                    }

                    cmd.Parameters.AddWithValue("to", dtpTimeOut.Value);
                    cmd.Parameters.AddWithValue("ti", dtpTimeIn.Value);
                    cmd.Parameters.AddWithValue("auto", (int)cbAuto.SelectedValue);
                    cmd.Parameters.AddWithValue("route", (int)cbRoute.SelectedValue);

                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Сохранено!");
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при сохранении: " + ex.Message);
            }
        }
    }
}
