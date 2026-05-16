using System.Collections.Generic;
using ilkerefeipek_20232425024.DAL;
using ilkerefeipek_20232425024.Entities;

namespace ilkerefeipek_20232425024.BLL
{
    public class ProductManager
    {
        private ProductDAL _productDal = new ProductDAL();

        public ProductManager()
        {
            _productDal = new ProductDAL();
        }

        public List<Product> GetAllProducts()
        {
            return _productDal.GetAllProducts();
        }

        public void AddProduct(Product product)
        {
            _productDal.AddProduct(product);
        }

        public void UpdateProduct(Product product)
        {
            _productDal.UpdateProduct(product);
        }

        public void DeleteProduct(int productId)
        {
            _productDal.DeleteProduct(productId);
        }

        public List<Product> GetProductsBySupplierId(int supplierID)
        {
            return _productDal.GetProductsBySupplierId(supplierID);
        }

    }
}
