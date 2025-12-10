using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using BCrypt.Net;

namespace WindowsFormsApp1
{
    public class LoginForm : Form
    {
        // WinAPI для placeholder
        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        private static extern int SendMessage(IntPtr hWnd, int msg, int wParam,
            [MarshalAs(UnmanagedType.LPWStr)] string lParam);
        private const int EM_SETCUEBANNER = 0x1501;

        private TextBox txtUsername;
        private TextBox txtPassword;
        private Button btnLogin;

        private readonly string adminHash = "$2a$11$zvBvRxbBjaWuGN30fvyoJeiHLRgPJBv3Y9vRVr49rNsWvcaU87DW2"; // admin123
        private readonly string userHash = "$2a$11$NNc14ir47pBosMAaCtardOnqRA7iHXnvT6M29KXb570kUGtkonoMe"; // user123

        public LoginForm()
        {
            InitializeComponent();
            SetPlaceholder(txtUsername, "Username");
            SetPlaceholder(txtPassword, "Password");
        }

        private void SetPlaceholder(TextBox textBox, string placeholder)
        {
            SendMessage(textBox.Handle, EM_SETCUEBANNER, 0, placeholder);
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
            string user = txtUsername.Text;
            string pass = txtPassword.Text;

            if ((user == "admin" && BCrypt.Net.BCrypt.Verify(pass, adminHash)) ||
                (user == "user" && BCrypt.Net.BCrypt.Verify(pass, userHash)))
            {
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("Неверный логин или пароль!");
            }
        }
    }
}
