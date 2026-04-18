using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Forms;

namespace work3
{
    public partial class Form1 : Form
    {
        private BindingList<Product> _products = new BindingList<Product>();

        public Form1()
        {
            InitializeComponent();
            dgvProducts.DataSource = _products;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            // อ่านค่า (ไม่ทำ validation เชิงลึก เพื่อความเรียบง่าย)
            string id = txtId.Text.Trim();
            string name = txtName.Text.Trim();
            if (!decimal.TryParse(txtPrice.Text.Trim(), out decimal price))
            {
                MessageBox.Show("กรุณากรอก Price ให้เป็นตัวเลข", "ข้อมูลผิดพลาด", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!int.TryParse(txtStock.Text.Trim(), out int stock))
            {
                MessageBox.Show("กรุณากรอก Stock ให้เป็นจำนวนเต็ม", "ข้อมูลผิดพลาด", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var p = new Product(id, name, price, stock);
            _products.Add(p);

            // ล้างช่องกรอกข้อมูล
            txtId.Clear();
            txtName.Clear();
            txtPrice.Clear();
            txtStock.Clear();
            txtId.Focus();
        }
    }
}
