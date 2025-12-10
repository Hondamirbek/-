using System.Windows.Forms;

namespace WindowsFormsApp1
{
    partial class RecordFormTransport
    {
        private System.ComponentModel.IContainer components = null;

        private TextBox txtId;
        private TextBox txtBrand;
        private TextBox txtModel;
        private TextBox txtGosNumber;

        private ComboBox cmbPersonnel;

        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnClose;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            txtId = new TextBox { Left = 20, Top = 20, Width = 200, ReadOnly = true };

            txtBrand = new TextBox { Left = 20, Top = 60, Width = 200 };
            txtModel = new TextBox { Left = 20, Top = 100, Width = 200 };
            txtGosNumber = new TextBox { Left = 20, Top = 140, Width = 200 };

            cmbPersonnel = new ComboBox { Left = 20, Top = 180, Width = 200, DropDownStyle = ComboBoxStyle.DropDownList };

            btnAdd = new Button { Left = 250, Top = 20, Width = 120, Text = "Добавить" };
            btnUpdate = new Button { Left = 250, Top = 60, Width = 120, Text = "Изменить" };
            btnDelete = new Button { Left = 250, Top = 100, Width = 120, Text = "Удалить" };
            btnClose = new Button { Left = 250, Top = 140, Width = 120, Text = "Закрыть" };

            btnAdd.Click += BtnAdd_Click;
            btnUpdate.Click += BtnUpdate_Click;
            btnDelete.Click += BtnDelete_Click;
            btnClose.Click += (s, e) => Close();

            Controls.AddRange(new Control[]
            {
                txtId, txtBrand, txtModel, txtGosNumber,
                cmbPersonnel,
                btnAdd, btnUpdate, btnDelete, btnClose
            });

            Text = "Транспорт";
            ClientSize = new System.Drawing.Size(400, 250);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
        }
    }
}
