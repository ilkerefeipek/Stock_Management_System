using ilkerefeipek_20232425024.BLL;
using ilkerefeipek_20232425024.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace ilkerefeipek_20232425024.UI
{
    public partial class ProductUpdateForm : Form
    {
        private Product _product;

        public ProductUpdateForm(Product product)
        {
            InitializeComponent();
            _product = product;
        }

        private void ProductUpdateForm_Load(object sender, EventArgs e)
        {
            SupplierManager supplierManager = new SupplierManager();
            var suppliers = supplierManager.GetSuppliers();

            numPrice.Maximum = 10000000000;
            numStock.Maximum = 10000000000;

            cmbSuppliers.DisplayMember = "BrandName";
            cmbSuppliers.ValueMember = "SupplierID";
            cmbSuppliers.DataSource = suppliers;

            txtProductName.Text = _product.ProductName;
            numPrice.Value = _product.UnitPrice;
            numPrice.Value = _product.Stock;
            chkActive.Checked = _product.Active;
            cmbSuppliers.SelectedValue = _product.SupplierID;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtProductName.Text) || txtProductName.Text.Length > 100)
                {
                    MessageBox.Show("Ürün adı boş olamaz ve 100 karakteri geçemez.");
                    return;
                }

                if (numPrice.Value < 0)
                {
                    MessageBox.Show("Geçerli bir fiyat giriniz.");
                    return;
                }

                if (numStock.Value < 0)
                {
                    MessageBox.Show("Stok değeri geçersiz.");
                    return;
                }

                if (cmbSuppliers.SelectedValue == null || (int)cmbSuppliers.SelectedValue == 0)
                {
                    MessageBox.Show("Lütfen bir tedarikçi seçiniz.");
                    return;
                }

                _product.ProductName = txtProductName.Text.Trim();
                _product.UnitPrice = numPrice.Value;
                _product.Stock = (int)numStock.Value;
                _product.Active = chkActive.Checked;
                _product.SupplierID = (int)cmbSuppliers.SelectedValue;

                ProductManager manager = new ProductManager();
                manager.UpdateProduct(_product);

                MessageBox.Show("Ürün başarıyla güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
