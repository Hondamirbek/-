using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Npgsql;
using WindowsFormsApp1.Utils;

namespace WindowsFormsApp1
{
    public class AddTransportForm : Form
    {
        // WinAPI для placeholder
        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        private static extern Int32 SendMessage(IntPtr hWnd, int msg, int wParam,
            [MarshalAs(UnmanagedType.LPWStr)] string lParam);
        private const int EM_SETCUEBANNER = 0x1501;

        private TextBox txtId, txtNum, txtColor, txtMark;
        private ComboBox cbPersonnel;
        private Button btnAdd, btnUpdate, btnDelete, btnClose;

        public AddTransportForm()
        {
            InitializeComponent();
            SetPlaceholder(txtNum, "Номер авто");
            SetPlaceholder(txtColor, "Цвет");
            SetPlaceholder(txtMark, "Марка");
        }

        private void SetPlaceholder(TextBox textBox, string placeholder)
        {
            SendMessage(textBox.Handle, EM_SETCUEBANNER, 0, placeholder);
        }

        private void InitializeComponent()
        {
            txtId = new TextBox { Left = 20, Top = 20, Width = 200, ReadOnly = true };
            txtNum = new TextBox { Left = 20, Top = 60, Width = 200 };
            txtColor = new TextBox { Left = 20, Top = 100, Width = 200 };
            txtMark = new TextBox { Left = 20, Top = 140, Width = 200 };

            cbPersonnel = new ComboBox { Left = 250, Top = 20, Width = 200, DropDownStyle = ComboBoxStyle.DropDownList };

            btnAdd = new Button { Left = 20, Top = 180, Width = 100, Text = "Добавить" };
            btnUpdate = new Button { Left = 130, Top = 180, Width = 100, Text = "Изменить" };
            btnDelete = new Button { Left = 240, Top = 180, Width = 100, Text = "Удалить" };
            btnClose = new Button { Left = 350, Top = 180, Width = 100, Text = "Закрыть" };

            btnAdd.Click += BtnAdd_Click;
            btnUpdate.Click += BtnUpdate_Click;
            btnDelete.Click += BtnDelete_Click;
            btnClose.Click += (s, e) => Close();

            Controls.AddRange(new Control[] { txtId, txtNum, txtColor, txtMark, cbPersonnel, btnAdd, btnUpdate, btnDelete, btnClose });

            Text = "Транспорт";
            ClientSize = new System.Drawing.Size(500, 230);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;

            LoadPersonnel();
        }

        private void LoadPersonnel()
        {
            try
            {
                using (var conn = Db.GetConnection())
                {
                    NpgsqlCommand cmd = new NpgsqlCommand("SELECT id, first_name, last_name FROM auto_personnel ORDER BY id", conn);
                    using (NpgsqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            cbPersonnel.Items.Add(new ComboboxItem
                            {
                                Text = reader.GetString(1) + " " + reader.GetString(2),
                                Value = reader.GetInt32(0)
                            });
                        }
                    }
                }
                if (cbPersonnel.Items.Count > 0)
                    cbPersonnel.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки сотрудников: " + ex.Message);
            }
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                using (var conn = Db.GetConnection())
                {
                    NpgsqlCommand cmd = new NpgsqlCommand(
                        "INSERT INTO auto (num, color, mark, personal_id) VALUES (@num, @color, @mark, @pid)",
                        conn);
                    cmd.Parameters.AddWithValue("num", txtNum.Text);
                    cmd.Parameters.AddWithValue("color", txtColor.Text);
                    cmd.Parameters.AddWithValue("mark", txtMark.Text);
                    cmd.Parameters.AddWithValue("pid", ((ComboboxItem)cbPersonnel.SelectedItem).Value);
                    cmd.ExecuteNonQuery();
                }
                MessageBox.Show("Авто добавлено!");
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка добавления: " + ex.Message);
            }
        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                using (var conn = Db.GetConnection())
                {
                    NpgsqlCommand cmd = new NpgsqlCommand(
                        "UPDATE auto SET num=@num, color=@color, mark=@mark, personal_id=@pid WHERE id=@id",
                        conn);
                    cmd.Parameters.AddWithValue("id", int.Parse(txtId.Text));
                    cmd.Parameters.AddWithValue("num", txtNum.Text);
                    cmd.Parameters.AddWithValue("color", txtColor.Text);
                    cmd.Parameters.AddWithValue("mark", txtMark.Text);
                    cmd.Parameters.AddWithValue("pid", ((ComboboxItem)cbPersonnel.SelectedItem).Value);
                    cmd.ExecuteNonQuery();
                }
                MessageBox.Show("Авто обновлено!");
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка обновления: " + ex.Message);
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                using (var conn = Db.GetConnection())
                {
                    NpgsqlCommand cmd = new NpgsqlCommand("DELETE FROM auto WHERE id=@id", conn);
                    cmd.Parameters.AddWithValue("id", int.Parse(txtId.Text));
                    cmd.ExecuteNonQuery();
                }
                MessageBox.Show("Авто удалено!");
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка удаления: " + ex.Message);
            }
        }

        private class ComboboxItem
        {
            public string Text { get; set; }
            public int Value { get; set; }
            public override string ToString() => Text;
        }
    }
}
