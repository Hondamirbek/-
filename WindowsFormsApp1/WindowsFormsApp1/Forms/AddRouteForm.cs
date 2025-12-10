using System;
using System.Windows.Forms;
using Npgsql;
using WindowsFormsApp1.Utils;

namespace WindowsFormsApp1
{
    public class AddRouteForm : Form
    {
        private TextBox txtName;
        private Button btnSave;
        private int routeId = 0; // если редактируем существующий маршрут

        public AddRouteForm()
        {
            InitializeComponent();
        }

        public AddRouteForm(int id, string name) : this()
        {
            routeId = id;
            txtName.Text = name;
        }

        private void InitializeComponent()
        {
            // Создаем текстовое поле
            txtName = new TextBox()
            {
                Left = 20,
                Top = 20,
                Width = 200
            };

            // Создаем кнопку сохранения
            btnSave = new Button()
            {
                Left = 230,
                Top = 20,
                Width = 100,
                Text = "Сохранить"
            };
            btnSave.Click += BtnSave_Click;

            // Добавляем элементы на форму
            Controls.Add(txtName);
            Controls.Add(btnSave);

            // Настройки формы
            this.Text = "Добавить/Редактировать маршрут";
            this.ClientSize = new System.Drawing.Size(350, 70);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterParent;
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Введите название маршрута!");
                return;
            }

            try
            {
                using (var conn = Db.GetConnection())
                {
                    NpgsqlCommand cmd;
                    if (routeId == 0) // вставка
                    {
                        cmd = new NpgsqlCommand("INSERT INTO routes(name) VALUES(@name)", conn);
                        cmd.Parameters.AddWithValue("name", txtName.Text);
                    }
                    else // обновление
                    {
                        cmd = new NpgsqlCommand("UPDATE routes SET name=@name WHERE id=@id", conn);
                        cmd.Parameters.AddWithValue("id", routeId);
                        cmd.Parameters.AddWithValue("name", txtName.Text);
                    }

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
