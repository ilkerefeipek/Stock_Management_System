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
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string email = txtEmail.Text.Trim();

            if (string.IsNullOrWhiteSpace(email))
            {
                MessageBox.Show("Lütfen sisteme kayıtlı olan E-postanızı giriniz.");
                return;
            }

            UserManager userManager = new UserManager();
            var users = DataLoader.GetUsers();
            var user = users.FirstOrDefault(u => u.EmailAddres.Equals(email, StringComparison.OrdinalIgnoreCase));

            if (user != null)
            {
                MessageBox.Show("Hoşgeldiniz, " + user.UserName, "Oturum Açılıyor...",MessageBoxButtons.OK,MessageBoxIcon.Information );
                MainForm main = new MainForm(user);
                main.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Kullanıcı bulunamadı.");
            }
        }
    }
}
