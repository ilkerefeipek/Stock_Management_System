// OrderUpdateForm.cs
using ilkerefeipek_20232425024.BLL;
using ilkerefeipek_20232425024.Entities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace ilkerefeipek_20232425024.UI
{
    public partial class OrderUpdateForm : Form
    {
        private Order _selectedOrder;
        private List<OrderDetail> tempOrderDetails;


        public OrderUpdateForm(Order selectedOrder)
        {
            InitializeComponent();
            _selectedOrder = selectedOrder;
            tempOrderDetails = new List<OrderDetail>();
            var orderDetails = new OrderManager().GetOrderDetails(selectedOrder.OrderID);

        }

        private void OrderUpdateForm_Load(object sender, EventArgs e)
        {
            var userManager = new UserManager();
            cmbUser.DataSource = userManager.GetAllUser();
            cmbUser.DisplayMember = "FullName";
            cmbUser.ValueMember = "UserID";

            var statusManager = new StatusManager();
            cmbStatus.DataSource = statusManager.GetAll();
            cmbStatus.DisplayMember = "Name";
            cmbStatus.ValueMember = "StatusID";

            var addressManager = new AddressManager();
            cmbBillingAddress.DataSource = addressManager.GetAll();
            cmbBillingAddress.DisplayMember = "AddressLine";
            cmbBillingAddress.ValueMember = "AddressID";

            cmbShippingAddress.DataSource = addressManager.GetAll();
            cmbShippingAddress.DisplayMember = "AddressLine";
            cmbShippingAddress.ValueMember = "AddressID";

            var addressList = addressManager.GetAll();

            cmbBillingAddress.DataSource = addressList;
            cmbBillingAddress.DisplayMember = "AddressLine";
            cmbBillingAddress.ValueMember = "AddressID";

            cmbShippingAddress.DataSource = addressList;
            cmbShippingAddress.DisplayMember = "AddressLine";
            cmbShippingAddress.ValueMember = "AddressID";

            var productManager = new ProductManager();
            cmbProduct.DataSource = productManager.GetAllProducts();
            cmbProduct.DisplayMember = "ProductName";
            cmbProduct.ValueMember = "ProductID";

            cmbUser.SelectedValue = _selectedOrder.UserID;
            cmbStatus.SelectedValue = _selectedOrder.StatusID;
            cmbShippingAddress.SelectedValue = _selectedOrder.ShippingAddressID;
            cmbBillingAddress.SelectedValue = _selectedOrder.BillingAddressID;

            var orderManager = new OrderManager();
            tempOrderDetails = orderManager.GetOrderDetails(_selectedOrder.OrderID);
            dgvOrderDetails.DataSource = null;
            dgvOrderDetails.DataSource = tempOrderDetails;
        }

        private void btnAddProductToOrder_Click(object sender, EventArgs e)
        {
            if (cmbProduct.SelectedItem is Product selectedProduct)
            {
                int quantity = (int)numQuantity.Value;

                OrderDetail detail = new OrderDetail
                {
                    ProductID = selectedProduct.ProductID,
                    Quantity = quantity,
                    UnitPrice = selectedProduct.UnitPrice,
                    Discount = selectedProduct.Discount ?? 0
                };

                tempOrderDetails.Add(detail);
                dgvOrderDetails.DataSource = null;
                dgvOrderDetails.DataSource = tempOrderDetails;
            }
        }


        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbUser.SelectedValue == null || cmbStatus.SelectedValue == null ||
                    cmbBillingAddress.SelectedValue == null || cmbShippingAddress.SelectedValue == null)
                {
                    MessageBox.Show("Lütfen tüm seçimleri yapınız.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                _selectedOrder.UserID = (int)cmbUser.SelectedValue;
                _selectedOrder.StatusID = (int)cmbStatus.SelectedValue;
                _selectedOrder.BillingAddressID = (int)cmbBillingAddress.SelectedValue;
                _selectedOrder.ShippingAddressID = (int)cmbShippingAddress.SelectedValue;
                _selectedOrder.TotalAmount = tempOrderDetails.Sum(od => od.UnitPrice * od.Quantity * (1 - (od.Discount ?? 0) / 100));

                var manager = new OrderManager();
                manager.Update(_selectedOrder);

                manager.DeleteOrderDetails(_selectedOrder.OrderID); // Eski detayları sil
                foreach (var item in tempOrderDetails)
                {
                    item.OrderID = _selectedOrder.OrderID;
                    manager.AddOrderDetail(item); // Yeni detayları ekle
                }

                MessageBox.Show("Sipariş başarıyla güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Güncelleme sırasında hata oluştu:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

    }
}
