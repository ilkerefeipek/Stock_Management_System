using ilkerefeipek_20232425024.BLL;
using ilkerefeipek_20232425024.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ilkerefeipek_20232425024.UI
{
    public partial class UserForm : Form
    {
        private void LoadUsers()
        {
            dgvUsers.DataSource = null;
            dgvUsers.DataSource = DataLoader.GetUsers();
            FormatGrid();
        }
        private void FormatGrid()
        {
            dgvUsers.Columns["UserID"].Visible = false;
            dgvUsers.Columns["Active"].Visible = false;
            dgvUsers.Columns["IsAdmin"].HeaderText = "Yönetici mi?";
            dgvUsers.Columns["UserName"].HeaderText = "Ad";
            dgvUsers.Columns["UserSurname"].HeaderText = "Soyad";
            dgvUsers.Columns["EmailAddres"].HeaderText = "E-posta";
        }

        public UserForm()
        {
            InitializeComponent();
        }

        private void UserForm_Load(object sender, EventArgs e)
        {
            LoadUsers();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            UserAddForm addForm = new UserAddForm();
            addForm.ShowDialog();
            LoadUsers();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dgvUsers.CurrentRow != null)
            {
                User selectedUser = (User)dgvUsers.CurrentRow.DataBoundItem;
                UserUpdateForm updateForm = new UserUpdateForm(selectedUser);
                updateForm.ShowDialog();
                LoadUsers();
            }
            else
            {
                MessageBox.Show("Lütfen Güncellemek için bir kullanıcı seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvUsers.CurrentRow != null)
            {
                var selectedUser = (User)dgvUsers.CurrentRow.DataBoundItem;

                DialogResult result = MessageBox.Show(
                    $"“{selectedUser.UserName} {selectedUser.UserSurname}” adlı kullanıcıyı tüm verileriyle silmek istiyor musunuz?",
                    "Silme Onayı",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                );

                if (result == DialogResult.Yes)
                {
                    try
                    {
                        UserManager manager = new UserManager();
                        manager.DeleteUserCascade(selectedUser.UserID);

                        MessageBox.Show("Kullanıcı ve tüm ilişkili kayıtlar silindi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadUsers();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Lütfen silmek için bir kullanıcı seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

        }
    }
}
