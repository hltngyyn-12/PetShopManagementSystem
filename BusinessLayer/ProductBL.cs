using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using TransferObject;
using DataLayer;
using System.Xml.Linq;

namespace BusinessLayer
{
    public class ProductBL
    {
        private ProductDL productDL;
        public ProductBL()
        {
            productDL = new ProductDL();
        }
        public int AddProduct(Products product)
        {
            try
            {
                return productDL.AddProduct(product);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public int UpdateProduct(Products product)
        {
            try
            {
                return productDL.UpdateProduct(product);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public int DeleteProduct(int id)
        {
            try
            {
                return productDL.DeleteProduct(id);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public List<Products> FindProducts(string name)
        {
            try
            {
                return productDL.FindProducts(name);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public List<Products> GetProducts()
        {
            try
            {
                return productDL.GetProducts();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public List<string> GetProductName()
        {
            try
            {
                return productDL.GetProductName();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public string FindCategoryProduct(string Name)
        {
            try
            {
                return productDL.FindCategoryProduct(Name);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public decimal FindPriceProduct(string Name)
        {
            try
            {
                return productDL.FindPriceProduct(Name);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public int MinusQuantity(int qty, string name)
        {
            try
            {
                return productDL.MinusQuantity(qty, name);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public int GetQuantity(string name)
        {
            try
            {
                return productDL.GetQuantity(name);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
