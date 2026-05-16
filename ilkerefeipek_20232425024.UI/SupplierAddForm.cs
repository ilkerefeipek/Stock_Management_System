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
    public partial class SupplierAddForm : Form
    {
        public SupplierAddForm()
        {
            InitializeComponent();
        }

        private void SupplierAddForm_Load(object sender, EventArgs e)
        {
            chkActive.Checked = true;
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

                Supplier newSupplier = new Supplier
                {
                    BrandName = txtBrandName.Text.Trim(),
                    PhotoPath = txtPhotoPath.Text.Trim(),
                    Active = chkActive.Checked
                };

                SupplierManager manager = new SupplierManager();
                manager.AddSupplier(newSupplier);

                MessageBox.Show("Tedarikçi başarıyla eklendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

    }
}
