using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Npgsql;
using WindowsFormsApp1.Utils;

namespace WindowsFormsApp1
{
    public partial class RecordFormTransport : Form
    {
        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        private static extern Int32 SendMessage(IntPtr hWnd, int msg, int wParam,
            [MarshalAs(UnmanagedType.LPWStr)] string lParam);
        private const int EM_SETCUEBANNER = 0x1501;

        public RecordFormTransport()
        {
            InitializeComponent();

            SetPlaceholder(txtBrand, "Марка");
            SetPlaceholder(txtModel, "Модель");
            SetPlaceholder(txtGosNumber, "Гос. номер");
        }

        private void SetPlaceholder(TextBox box, string placeholder)
        {
            SendMessage(box.Handle, EM_SETCUEBANNER, 0, placeholder);
        }

        public void LoadData(int id, string brand, string model, string gosNumber, int personnelId, string driver)
        {
            txtId.Text = id.ToString();
            txtBrand.Text = brand;
            txtModel.Text = model;
            txtGosNumber.Text = gosNumber;
            cmbPersonnel.SelectedValue = personnelId;
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                using (var conn = Db.GetConnection())
                {
                    var cmd = new NpgsqlCommand(
                        "INSERT INTO auto_transport (brand, model, gos_number, personnel_id) VALUES (@b, @m, @g, @p)",
                        conn);

                    cmd.Parameters.AddWithValue("b", txtBrand.Text);
                    cmd.Parameters.AddWithValue("m", txtModel.Text);
                    cmd.Parameters.AddWithValue("g", txtGosNumber.Text);
                    cmd.Parameters.AddWithValue("p", (int)cmbPersonnel.SelectedValue);

                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Транспорт добавлен!");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                using (var conn = Db.GetConnection())
                {
                    var cmd = new NpgsqlCommand(
                        "UPDATE auto_transport SET brand=@b, model=@m, gos_number=@g, personnel_id=@p WHERE id=@id",
                        conn);

                    cmd.Parameters.AddWithValue("id", int.Parse(txtId.Text));
                    cmd.Parameters.AddWithValue("b", txtBrand.Text);
                    cmd.Parameters.AddWithValue("m", txtModel.Text);
                    cmd.Parameters.AddWithValue("g", txtGosNumber.Text);
                    cmd.Parameters.AddWithValue("p", (int)cmbPersonnel.SelectedValue);

                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Транспорт обновлён!");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                using (var conn = Db.GetConnection())
                {
                    var cmd = new NpgsqlCommand(
                        "DELETE FROM auto_transport WHERE id=@id",
                        conn);

                    cmd.Parameters.AddWithValue("id", int.Parse(txtId.Text));

                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Транспорт удалён!");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
