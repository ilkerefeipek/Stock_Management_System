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
    public partial class UserAddForm : Form
    {
        public UserAddForm()
        {
            InitializeComponent();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtName.Text) || txtName.Text.Length > 50)
                {
                    MessageBox.Show("Kullanıcı adı boş bırakılamaz ve 50 karakteri geçemez.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtSurname.Text) || txtSurname.Text.Length > 50)
                {
                    MessageBox.Show("Soyad boş bırakılamaz ve 50 karakteri geçemez.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!string.IsNullOrWhiteSpace(txtEmail.Text) && txtEmail.Text.Length > 100)
                {
                    MessageBox.Show("E-posta 100 karakteri geçemez.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                User newUser = new User
                {
                    UserName = txtName.Text.Trim(),
                    UserSurname = txtSurname.Text.Trim(),
                    EmailAddres = txtEmail.Text.Trim(),
                    IsAdmin = chkIsAdmin.Checked
                };

                UserManager userManager = new UserManager();
                userManager.AddUser(newUser);

                MessageBox.Show("Kullanıcı başarıyla eklendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void UserAddForm_Load(object sender, EventArgs e)
        {

        }
    }
}
