using ilkerefeipek_20232425024.DAL;
using ilkerefeipek_20232425024.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ilkerefeipek_20232425024.BLL
{
    public class SupplierManager
    {
        private SupplierDAL _supplierDal = new SupplierDAL();
        private ProductDAL _productDal = new ProductDAL();

        public SupplierManager()
        {
            _supplierDal = new SupplierDAL();
        }

        public List<Supplier> GetSuppliers()
        {
            return _supplierDal.GetAllSuppliers();
        }

        public void AddSupplier(Supplier supplier)
        {
            _supplierDal.AddSupplier(supplier);
        }

        public void UpdateSupplier(Supplier supplier)
        {
            _supplierDal.UpdateSupplier(supplier);
        }

        public void DeleteSupplier(int supplierId)
        {
            _supplierDal.DeleteSupplier(supplierId);
        }

        public List<Product> GetProductsBySupplierId(int supplierID)
        {
            return _productDal.GetProductsBySupplierId(supplierID);
        }

    }
}
