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
    public partial class UserUpdateForm : Form
    {
        private User selectedUser;
        public UserUpdateForm(User user)
        {
            InitializeComponent();
            selectedUser = user;
        }

        private void UserUpdateForm_Load(object sender, EventArgs e)
        {
            txtBrandName.Text = selectedUser.UserName;
            txtPhotoPath.Text = selectedUser.UserSurname;
            txtEmail.Text = selectedUser.EmailAddres;
            chkIsAdmin.Checked = selectedUser.IsAdmin;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtBrandName.Text) || txtBrandName.Text.Length > 50)
                {
                    MessageBox.Show("Ad boş olamaz ve 50 karakteri geçemez.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtPhotoPath.Text) || txtPhotoPath.Text.Length > 50)
                {
                    MessageBox.Show("Soyad boş olamaz ve 50 karakteri geçemez.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtEmail.Text) || txtEmail.Text.Length > 100 || !txtEmail.Text.Contains("@"))
                {
                    MessageBox.Show("Geçerli ve 100 karakteri aşmayan bir e-posta girin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                selectedUser.UserName = txtBrandName.Text.Trim();
                selectedUser.UserSurname = txtPhotoPath.Text.Trim();
                selectedUser.EmailAddres = txtEmail.Text.Trim();
                selectedUser.IsAdmin = chkIsAdmin.Checked;

                UserManager manager = new UserManager();
                manager.UpdateUser(selectedUser);

                MessageBox.Show("Kullanıcı başarıyla güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

    }
}
