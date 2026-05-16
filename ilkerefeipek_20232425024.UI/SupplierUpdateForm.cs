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
using System.Xml.Linq;

namespace ilkerefeipek_20232425024.UI
{
    public partial class SupplierUpdateForm : Form
    {
        private Supplier _supplier;

        public SupplierUpdateForm(Supplier supplier)
        {
            InitializeComponent();
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            _supplier = supplier;

            txtBrandName.Text = _supplier.BrandName;
            txtPhotoPath.Text = _supplier.PhotoPath;
            chkActive.Checked = _supplier.Active;
        }

        private void SupplierUpdateForm_Load(object sender, EventArgs e)
        {
            txtBrandName.Text = _supplier.BrandName;
            chkActive.Checked = _supplier.Active;

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtBrandName.Text) || txtBrandName.Text.Length > 100)
                {
                    MessageBox.Show("Marka adı boş olamaz ve 100 karakteri geçemez.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtPhotoPath.Text) || txtPhotoPath.Text.Length > 250)
                {
                    MessageBox.Show("Fotoğraf yolu boş olamaz ve 250 karakteri geçemez.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                _supplier.BrandName = txtBrandName.Text.Trim();
                _supplier.PhotoPath = txtPhotoPath.Text.Trim();
                _supplier.Active = chkActive.Checked;

                SupplierManager manager = new SupplierManager();
                manager.UpdateSupplier(_supplier);

                MessageBox.Show("Tedarikçi başarıyla güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

    }
}
