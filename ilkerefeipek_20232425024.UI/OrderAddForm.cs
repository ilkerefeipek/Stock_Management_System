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
    public partial class OrderAddForm : Form
    {
        public OrderAddForm()
        {
            InitializeComponent();
            cmbUser.SelectedIndexChanged += cmbUser_SelectedIndexChanged;
        }

        private List<Product> allProducts;
        private List<OrderDetail> tempOrderDetails = new List<OrderDetail>();

        private void OrderAddForm_Load(object sender, EventArgs e)
        {
            var addressList = new AddressManager().GetAll();

            cmbBillingAddress.DataSource = addressList.ToList();
            cmbBillingAddress.DisplayMember = "AddressLine";
            cmbBillingAddress.ValueMember = "AddressID";
            cmbBillingAddress.SelectedIndex = 0;

            cmbShippingAddress.DataSource = addressList.ToList();
            cmbShippingAddress.DisplayMember = "AddressLine";
            cmbShippingAddress.ValueMember = "AddressID";
            cmbShippingAddress.SelectedIndex = 0;

            var userManager = new UserManager();
            cmbUser.DataSource = userManager.GetAllUser();
            cmbUser.DisplayMember = "FullName";
            cmbUser.ValueMember = "UserID";

            var statusManager = new StatusManager();
            cmbStatus.DataSource = statusManager.GetAll();
            cmbStatus.DisplayMember = "Name";
            cmbStatus.ValueMember = "StatusID";

            var productManager = new ProductManager();
            cmbProduct.DataSource = productManager.GetAllProducts();
            cmbProduct.DisplayMember = "ProductName";
            cmbProduct.ValueMember = "ProductID";

        }


        private void btnSave_Click(object sender, EventArgs e)
        {
            MessageBox.Show($"Fatura: {cmbBillingAddress.SelectedValue} Teslimat: {cmbShippingAddress.SelectedValue}");

            try
            {
                int billingAddressId = cmbBillingAddress.SelectedValue != null ? (int)cmbBillingAddress.SelectedValue : 0;
                int shippingAddressId = cmbShippingAddress.SelectedValue != null ? (int)cmbShippingAddress.SelectedValue : 0;

                if (cmbBillingAddress.SelectedValue == null || cmbShippingAddress.SelectedValue == null)
                {
                    MessageBox.Show("Fatura ve teslimat adresi seçiniz.");
                    return;
                }
    
                Order newOrder = new Order
                {
                    UserID = (int)cmbUser.SelectedValue,
                    StatusID = (int)cmbStatus.SelectedValue,
                    BillingAddressID = billingAddressId,
                    ShippingAddressID = shippingAddressId,
                    OrderDate = DateTime.Now,
                    TotalAmount = tempOrderDetails.Sum(x => x.UnitPrice * x.Quantity),
                    Active = true
                };

                int orderId = new OrderManager().AddOrderAndReturnId(newOrder);
                foreach (var detail in tempOrderDetails)
                {
                    detail.OrderID = orderId;
                    new OrderManager().AddOrderDetail(detail);
                }

                MessageBox.Show("Sipariş başarıyla kaydedildi.");
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }

        private void cmbUser_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbUser.SelectedValue is int userId)
            {
                var addresses = new AddressManager().GetByUser(userId);
                cmbBillingAddress.DataSource = addresses;
                cmbBillingAddress.DisplayMember = "AddressLine";
                cmbBillingAddress.ValueMember = "AddressID";

                cmbShippingAddress.DataSource = addresses;
                cmbShippingAddress.DisplayMember = "AddressLine";
                cmbShippingAddress.ValueMember = "AddressID";
            }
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
    }
}

