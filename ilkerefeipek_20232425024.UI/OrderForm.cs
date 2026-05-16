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
    public partial class OrderForm : Form
    {
        public OrderForm()
        {
            InitializeComponent();
        }

        private void OrderForm_Load(object sender, EventArgs e)
        {
            LoadOrders();
        }

        private void LoadOrders()
        {
            dgvOrders.DataSource = null;
            OrderManager manager = new OrderManager();
            dgvOrders.DataSource = manager.GetOrderView();
            dgvOrders.DataSource = manager.GetAllOrders();

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            OrderAddForm addForm = new OrderAddForm();
            addForm.ShowDialog();
            LoadOrders();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dgvOrders.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen güncellenecek bir sipariş seçin.");
                return;
            }

            int selectedOrderId = Convert.ToInt32(dgvOrders.SelectedRows[0].Cells["OrderID"].Value);

            OrderManager orderManager = new OrderManager();
            Order selectedOrder = orderManager.GetOrderById(selectedOrderId);

            if (selectedOrder == null)
            {
                MessageBox.Show("Sipariş bulunamadı!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            OrderUpdateForm frm = new OrderUpdateForm(selectedOrder);
            frm.ShowDialog();

            LoadOrders();

        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvOrders.CurrentRow == null)
            {
                MessageBox.Show("Lütfen silmek için bir sipariş seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var selectedOrder = (Order)dgvOrders.CurrentRow.DataBoundItem;

            var result = MessageBox.Show($"“{selectedOrder.OrderID}” ID'li siparişi silmek istiyor musunuz?",
                "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                try
                {
                    OrderManager manager = new OrderManager();
                    manager.Delete(selectedOrder.OrderID);

                    MessageBox.Show("Sipariş silindi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadOrders();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

    }
}
