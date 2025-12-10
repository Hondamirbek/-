using System;
using System.Windows.Forms;
using Npgsql;
using WindowsFormsApp1.Utils;

namespace WindowsFormsApp1
{
    public class AddPersonnelForm : Form
    {
        private TextBox txtFirstName, txtLastName, txtFatherName;
        private Button btnSave, btnCancel;
        private int personnelId = 0; // для редактирования

        public AddPersonnelForm()
        {
            InitializeComponent();
        }

        public AddPersonnelForm(int id, string firstName, string lastName, string fatherName) : this()
        {
            personnelId = id;
            txtFirstName.Text = firstName;
            txtLastName.Text = lastName;
            txtFatherName.Text = fatherName;
        }

        private void InitializeComponent()
        {
            Label lblFirst = new Label() { Left = 20, Top = 20, Width = 100, Text = "Имя" };
            txtFirstName = new TextBox() { Left = 130, Top = 20, Width = 200 };

            Label lblLast = new Label() { Left = 20, Top = 60, Width = 100, Text = "Фамилия" };
            txtLastName = new TextBox() { Left = 130, Top = 60, Width = 200 };

            Label lblFather = new Label() { Left = 20, Top = 100, Width = 100, Text = "Отчество" };
            txtFatherName = new TextBox() { Left = 130, Top = 100, Width = 200 };

            btnSave = new Button() { Left = 50, Top = 150, Width = 100, Text = "Сохранить" };
            btnCancel = new Button() { Left = 180, Top = 150, Width = 100, Text = "Отмена" };

            btnSave.Click += BtnSave_Click;
            btnCancel.Click += (s, e) => this.Close();

            Controls.AddRange(new Control[] { lblFirst, txtFirstName, lblLast, txtLastName, lblFather, txtFatherName, btnSave, btnCancel });

            this.Text = "Добавить/Редактировать сотрудника";
            this.ClientSize = new System.Drawing.Size(360, 200);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.StartPosition = FormStartPosition.CenterParent;
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFirstName.Text) || string.IsNullOrWhiteSpace(txtLastName.Text))
            {
                MessageBox.Show("Имя и Фамилия обязательны!");
                return;
            }

            try
            {
                using (var conn = Db.GetConnection())
                {
                    NpgsqlCommand cmd;
                    if (personnelId == 0)
                        cmd = new NpgsqlCommand("INSERT INTO auto_personnel(first_name, last_name, father_name) VALUES(@f, @l, @p)", conn);
                    else
                    {
                        cmd = new NpgsqlCommand("UPDATE auto_personnel SET first_name=@f, last_name=@l, father_name=@p WHERE id=@id", conn);
                        cmd.Parameters.AddWithValue("id", personnelId);
                    }

                    cmd.Parameters.AddWithValue("f", txtFirstName.Text);
                    cmd.Parameters.AddWithValue("l", txtLastName.Text);
                    cmd.Parameters.AddWithValue("p", txtFatherName.Text ?? "");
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
