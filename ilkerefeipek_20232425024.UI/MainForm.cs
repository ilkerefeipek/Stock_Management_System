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
    public partial class MainForm : Form
    {
        private User _loggedInUser;

        public MainForm(User user)
        {
            InitializeComponent();
            _loggedInUser = user;
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            lblUserInfo.Text = $"Giriş yapan: {_loggedInUser.UserName} {_loggedInUser.UserSurname}";
            lblIsAdmin.Text = $"{(_loggedInUser.IsAdmin ? " (Admin)" : "")}";
            if (!_loggedInUser.IsAdmin)
            {
                btnProducts.Visible = false;
                btnSuppliers.Visible = false;
                btnUsers.Visible = false;
            }
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            LoginForm loginForm = new LoginForm();
            loginForm.Show();
            this.Close();
        }

        private void btnUsers_Click(object sender, EventArgs e)
        {
            UserForm userForm = new UserForm();
            userForm.ShowDialog();
        }

        private void btnSuppliers_Click(object sender, EventArgs e)
        {
            SupplierForm supplierForm = new SupplierForm();
            supplierForm.ShowDialog();
        }

        private void btnProducts_Click(object sender, EventArgs e)
        {
            ProductForm productForm = new ProductForm();
            productForm.ShowDialog();
        }

        private void btnOrders_Click(object sender, EventArgs e)
        {
            OrderForm orderForm = new OrderForm();
            orderForm.ShowDialog();
        }
    }
}
