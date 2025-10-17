using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
<<<<<<< HEAD
using BusinessObject;
=======
using BusinessObjects;
>>>>>>> C-Sharp-project1/master

namespace Services
{
    public interface IProductService
    {
<<<<<<< HEAD
        public void GenerateSampleDataset();
        public List<Product> GetProducts();
        public bool SaveProduct(Product product);
=======
        void SaveProduct(Product p);
        void DeleteProduct(Product p); 
        void UpdateProduct(Product p);  
        List<Product> GetProducts();
        Product GetProductById(int id);
>>>>>>> C-Sharp-project1/master
    }
}
