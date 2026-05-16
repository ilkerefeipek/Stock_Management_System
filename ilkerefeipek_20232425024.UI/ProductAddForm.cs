using ilkerefeipek_20232425024.BLL;
using ilkerefeipek_20232425024.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ilkerefeipek_20232425024.UI
{
    public partial class ProductAddForm : Form
    {
        public ProductAddForm()
        {
            InitializeComponent();
            LoadSuppliers();
        }
        private void LoadSuppliers()
        {
            SupplierManager supplierManager = new SupplierManager();
            cmbSupplier.DisplayMember = "BrandName";
            cmbSupplier.ValueMember = "SupplierID";
            cmbSupplier.DataSource = supplierManager.GetSuppliers();
        }

        private void ProductAddForm_Load(object sender, EventArgs e)
        {

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtProductName.Text) || txtProductName.Text.Length > 100)
                {
                    MessageBox.Show("Ürün adı boş olamaz ve 100 karakteri geçemez.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (numPrice.Value < 0)
                {
                    MessageBox.Show("Geçerli bir fiyat giriniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (numStock.Value < 0)
                {
                    MessageBox.Show("Geçerli bir stok değeri giriniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (cmbSupplier.SelectedValue == null || (int)cmbSupplier.SelectedValue == 0)
                {
                    MessageBox.Show("Lütfen bir tedarikçi seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Product newProduct = new Product
                {
                    ProductName = txtProductName.Text.Trim(),
                    UnitPrice = numPrice.Value,
                    Stock = (int)numStock.Value,
                    SupplierID = (int)cmbSupplier.SelectedValue,
                    Active = chkActive.Checked
                };

                ProductManager productManager = new ProductManager();
                productManager.AddProduct(newProduct);

                MessageBox.Show("Ürün başarıyla eklendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


    }
}

