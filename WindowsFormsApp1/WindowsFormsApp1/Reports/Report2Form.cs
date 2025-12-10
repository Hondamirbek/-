using System;
using System.IO;
using System.Windows.Forms;
using Npgsql;
using WindowsFormsApp1.Utils;
using OfficeOpenXml; // EPPlus

namespace WindowsFormsApp1
{
    public class Report2Form : Form
    {
        private Button btnGenerateExcel;

        public Report2Form()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            // Кнопка для генерации Excel
            btnGenerateExcel = new Button
            {
                Left = 20,
                Top = 20,
                Width = 200,
                Height = 30,
                Text = "Сформировать Excel"
            };
            btnGenerateExcel.Click += BtnGenerateExcel_Click;

            // Добавляем кнопку на форму
            Controls.Add(btnGenerateExcel);

            // Настройки формы
            Text = "Отчет Excel";
            ClientSize = new System.Drawing.Size(250, 80);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
        }

        private void BtnGenerateExcel_Click(object sender, EventArgs e)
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
                        // Устанавливаем лицензию для EPPlus
                        ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

                        using (var package = new ExcelPackage())
                        {
                            var ws = package.Workbook.Worksheets.Add("Report");

                            // Заголовки
                            ws.Cells[1, 1].Value = "Номер";
                            ws.Cells[1, 2].Value = "Марка";
                            ws.Cells[1, 3].Value = "Цвет";
                            ws.Cells[1, 4].Value = "Имя";
                            ws.Cells[1, 5].Value = "Фамилия";

                            int row = 2;
                            while (reader.Read())
                            {
                                ws.Cells[row, 1].Value = reader.GetString(0);
                                ws.Cells[row, 2].Value = reader.GetString(1);
                                ws.Cells[row, 3].Value = reader.GetString(2);
                                ws.Cells[row, 4].Value = reader.GetString(3);
                                ws.Cells[row, 5].Value = reader.GetString(4);
                                row++;
                            }

                            // Сохраняем файл Excel
                            FileInfo fi = new FileInfo("report.xlsx");
                            package.SaveAs(fi);
                            MessageBox.Show("Отчет сохранен в report.xlsx");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка формирования Excel: " + ex.Message);
            }
        }
    }
}
