using ilkerefeipek_20232425024.Entities;
using ilkerefeipek_20232425024.BLL;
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
    public partial class SupplierForm : Form
    {
        public SupplierForm()
        {
            InitializeComponent();
            this.Load += new System.EventHandler(this.SupplierForm_Load);
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);

        }

        private void SupplierForm_Load(object sender, EventArgs e)
        {
            LoadSuppliers();
        }

        private void LoadSuppliers()
        {
            dgvSuppliers.DataSource = null;
            dgvSuppliers.DataSource = DataLoader.GetSuppliers();
            if (dgvSuppliers.CurrentRow == null)
            {
                MessageBox.Show("Satır seçili değil.");
                return;
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            SupplierAddForm addForm = new SupplierAddForm();
            addForm.ShowDialog();
            LoadSuppliers();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dgvSuppliers.CurrentRow != null)
            {
                var selectedSupplier = (Supplier)dgvSuppliers.CurrentRow.DataBoundItem;
                SupplierUpdateForm updateForm = new SupplierUpdateForm(selectedSupplier);
                updateForm.ShowDialog();
                LoadSuppliers();
            }
            else
            {
                MessageBox.Show("Lütfen güncellemek için bir tedarikçi seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvSuppliers.CurrentRow != null)
            {
                var selectedSupplier = (Supplier)dgvSuppliers.CurrentRow.DataBoundItem;

                ProductManager productManager = new ProductManager();
                var relatedProducts = productManager.GetProductsBySupplierId(selectedSupplier.SupplierID);

                if (relatedProducts.Any())
                {
                    string productNames = string.Join("\n- ", relatedProducts.Select(p => p.ProductName));
                    MessageBox.Show(
                        $"Bu tedarikçiye bağlı ürün(ler) bulunduğu için silinemez:\n\n- {productNames}\n\nLütfen önce bu ürün(leri) silin.",
                        "Silme Engellendi",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                DialogResult result = MessageBox.Show(
                    $"“{selectedSupplier.BrandName}” adlı tedarikçiyi silmek istiyor musunuz?",
                    "Silme Onayı",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    try
                    {
                        SupplierManager manager = new SupplierManager();
                        manager.DeleteSupplier(selectedSupplier.SupplierID);

                        MessageBox.Show("Tedarikçi silindi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadSuppliers();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Lütfen silmek için bir tedarikçi seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}

