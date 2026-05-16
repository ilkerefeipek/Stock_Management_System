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
    public partial class ProductForm : Form
    {
        public ProductForm()
        {
            InitializeComponent();
        }

        private void LoadProducts()
        {
            ProductManager manager = new ProductManager();
            dgvProducts.DataSource = null;
            dgvProducts.DataSource = manager.GetAllProducts();
        }


        private void ProductForm_Load(object sender, EventArgs e)
        {
            LoadProducts();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            ProductAddForm addForm = new ProductAddForm();
            addForm.ShowDialog();
            LoadProducts();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dgvProducts.CurrentRow != null)
            {
                var selectedProduct = (Product)dgvProducts.CurrentRow.DataBoundItem;
                ProductUpdateForm updateForm = new ProductUpdateForm(selectedProduct);
                updateForm.ShowDialog();
                LoadProducts();
            }
            else
            {
                MessageBox.Show("Lütfen güncellemek için bir ürün seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvProducts.CurrentRow != null)
            {
                var selectedProduct = (Product)dgvProducts.CurrentRow.DataBoundItem;

                DialogResult result = MessageBox.Show(
                    $"“{selectedProduct.ProductName}” adlı ürünü silmek istiyor musunuz?",
                    "Silme Onayı",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                );

                if (result == DialogResult.Yes)
                {
                    try
                    {
                        ProductManager manager = new ProductManager();
                        manager.DeleteProduct(selectedProduct.ProductID);

                        MessageBox.Show("Ürün silindi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadProducts();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Lütfen silmek için bir ürün seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
