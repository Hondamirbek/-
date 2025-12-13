using System;
using System.Windows.Forms;
using Npgsql;
using BCrypt.Net;
using WindowsFormsApp1.Utils;

namespace WindowsFormsApp1
{
    public class LoginForm : Form
    {
        private TextBox txtUsername;
        private TextBox txtPassword;
        private Button btnLogin;

        // Новое свойство для роли
        public string Role { get; private set; } = "";

        public LoginForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            txtUsername = new TextBox { Left = 50, Top = 20, Width = 200 };
            txtPassword = new TextBox { Left = 50, Top = 60, Width = 200, PasswordChar = '*' };
            btnLogin = new Button { Left = 100, Top = 100, Width = 100, Text = "Login" };

            btnLogin.Click += BtnLogin_Click;

            Controls.Add(txtUsername);
            Controls.Add(txtPassword);
            Controls.Add(btnLogin);

            Text = "Login";
            ClientSize = new System.Drawing.Size(300, 150);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            string user = txtUsername.Text.Trim();
            string pass = txtPassword.Text;

            if (string.IsNullOrEmpty(user) || string.IsNullOrEmpty(pass))
            {
                MessageBox.Show("Введите логин и пароль!");
                return;
            }

            try
            {
                using (var conn = Db.GetConnection())
                {
                    using (var cmd = new NpgsqlCommand("SELECT password_hash, role FROM users WHERE username = @u", conn))
                    {
                        cmd.Parameters.AddWithValue("u", user);
                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                string hash = reader.GetString(0);
                                string role = reader.GetString(1);

                                if (BCrypt.Net.BCrypt.Verify(pass, hash))
                                {
                                    // Сохраняем роль в свойство
                                    Role = role;
                                    this.DialogResult = DialogResult.OK;
                                    this.Close();
                                    return;
                                }
                            }
                        }
                    }
                }

                MessageBox.Show("Неверный логин или пароль!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка подключения к базе: " + ex.Message);
            }
        }
    }
}
