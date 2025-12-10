using System;
using System.IO;
using System.Windows.Forms;
using Npgsql;
using WindowsFormsApp1.Utils;

namespace WindowsFormsApp1
{
    public class Report1Form : Form
    {
        private Button btnGenerateTxt;

        public Report1Form()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            // Кнопка для генерации TXT
            btnGenerateTxt = new Button
            {
                Left = 20,
                Top = 20,
                Width = 200,
                Height = 30,
                Text = "Сформировать TXT"
            };
            btnGenerateTxt.Click += BtnGenerateTxt_Click;

            // Добавляем кнопку на форму
            Controls.Add(btnGenerateTxt);

            // Настройки формы
            Text = "Отчет TXT";
            ClientSize = new System.Drawing.Size(250, 80);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
        }

        private void BtnGenerateTxt_Click(object sender, EventArgs e)
        {
            try
            {
                using (var conn = Db.GetConnection())
                {
                    var cmd = new NpgsqlCommand(
                        "SELECT a.num, a.mark, a.color, p.first_name, p.last_name FROM auto a " +
                        "JOIN auto_personnel p ON a.personal_id = p.id", conn);

                    using (var reader = cmd.ExecuteReader())
                    {
                        using (var writer = new StreamWriter("report.txt"))
                        {
                            // Заголовки
                            writer.WriteLine("Номер\tМарка\tЦвет\tИмя\tФамилия");

                            while (reader.Read())
                            {
                                writer.WriteLine($"{reader.GetString(0)}\t{reader.GetString(1)}\t{reader.GetString(2)}\t{reader.GetString(3)}\t{reader.GetString(4)}");
                            }
                        }

                        MessageBox.Show("Отчет сохранен в report.txt");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка формирования TXT: " + ex.Message);
            }
        }
    }
}
