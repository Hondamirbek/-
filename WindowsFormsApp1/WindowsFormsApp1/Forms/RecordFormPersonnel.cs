using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Npgsql;
using WindowsFormsApp1.Utils;

namespace WindowsFormsApp1
{
    public class RecordFormPersonnel : Form
    {
        // WinAPI для placeholder
        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        private static extern Int32 SendMessage(IntPtr hWnd, int msg, int wParam,
            [MarshalAs(UnmanagedType.LPWStr)] string lParam);
        private const int EM_SETCUEBANNER = 0x1501;

        // Элементы формы
        private TextBox txtId, txtFirstName, txtLastName, txtFatherName;
        private Button btnAdd, btnUpdate, btnDelete, btnClose;

        public RecordFormPersonnel()
        {
            InitializeComponent(); // создаём элементы вручную
            SetPlaceholder(txtFirstName, "Имя");
            SetPlaceholder(txtLastName, "Фамилия");
            SetPlaceholder(txtFatherName, "Отчество");
        }

        private void SetPlaceholder(TextBox textBox, string placeholder)
        {
            SendMessage(textBox.Handle, EM_SETCUEBANNER, 0, placeholder);
        }

        private void InitializeComponent()
        {
            // Создаём TextBox
            txtId = new TextBox { Left = 20, Top = 20, Width = 200, ReadOnly = true };
            txtFirstName = new TextBox { Left = 20, Top = 60, Width = 200 };
            txtLastName = new TextBox { Left = 20, Top = 100, Width = 200 };
            txtFatherName = new TextBox { Left = 20, Top = 140, Width = 200 };

            // Создаём кнопки
            btnAdd = new Button { Left = 250, Top = 20, Width = 100, Text = "Добавить" };
            btnUpdate = new Button { Left = 250, Top = 60, Width = 100, Text = "Изменить" };
            btnDelete = new Button { Left = 250, Top = 100, Width = 100, Text = "Удалить" };
            btnClose = new Button { Left = 250, Top = 140, Width = 100, Text = "Закрыть" };

            // Подключаем события кнопок
            btnAdd.Click += BtnAdd_Click;
            btnUpdate.Click += BtnUpdate_Click;
            btnDelete.Click += BtnDelete_Click;
            btnClose.Click += (s, e) => Close();

            // Добавляем элементы на форму
            Controls.AddRange(new Control[]
            {
                txtId, txtFirstName, txtLastName, txtFatherName,
                btnAdd, btnUpdate, btnDelete, btnClose
            });

            // Настройки формы
            Text = "Сотрудник";
            ClientSize = new System.Drawing.Size(400, 200);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
        }

        // Метод для загрузки данных в форму
        public void LoadData(int id, string firstName, string lastName, string fatherName)
        {
            txtId.Text = id.ToString();
            txtFirstName.Text = firstName;
            txtLastName.Text = lastName;
            txtFatherName.Text = fatherName;
        }

        // Кнопка Добавить
        private void BtnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                using (var conn = Db.GetConnection())
                {
                    var cmd = new NpgsqlCommand(
                        "INSERT INTO auto_personnel (first_name, last_name, father_name) VALUES (@f, @l, @p)",
                        conn);
                    cmd.Parameters.AddWithValue("f", txtFirstName.Text);
                    cmd.Parameters.AddWithValue("l", txtLastName.Text);
                    cmd.Parameters.AddWithValue("p", txtFatherName.Text);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Сотрудник добавлен!");
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        // Кнопка Изменить
        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                using (var conn = Db.GetConnection())
                {
                    var cmd = new NpgsqlCommand(
                        "UPDATE auto_personnel SET first_name=@f, last_name=@l, father_name=@p WHERE id=@id",
                        conn);
                    cmd.Parameters.AddWithValue("id", int.Parse(txtId.Text));
                    cmd.Parameters.AddWithValue("f", txtFirstName.Text);
                    cmd.Parameters.AddWithValue("l", txtLastName.Text);
                    cmd.Parameters.AddWithValue("p", txtFatherName.Text);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Сотрудник обновлён!");
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        // Кнопка Удалить
        private void BtnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                using (var conn = Db.GetConnection())
                {
                    var cmd = new NpgsqlCommand(
                        "DELETE FROM auto_personnel WHERE id=@id",
                        conn);
                    cmd.Parameters.AddWithValue("id", int.Parse(txtId.Text));
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Сотрудник удалён!");
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }
    }
}
