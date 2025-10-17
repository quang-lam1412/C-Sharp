using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
<<<<<<< HEAD
using BusinessObject;
using Repository;
=======
using BusinessObjects;
using Repositories;
>>>>>>> C-Sharp-project1/master

namespace Services
{
    public class ProductService : IProductService
    {
<<<<<<< HEAD
        IProductRepository irepository;
        public ProductService()
        {
            irepository = new ProductRepository();
        }
        public void GenerateSampleData()
        {
            irepository.GenerateSampleDataset();
        }

        public void GenerateSampleDataset()
        {
            throw new NotImplementedException();
        }

        public List<Product> GetProducts()
        {
            return irepository.GetProducts();
        }

        

        public bool SaveProduct(Product product)
        {
            return irepository.SaveProduct(product);
=======
        private readonly IProductRepository iProductRepository;

        public ProductService()
        {
            iProductRepository = new ProductRepository();
        }

        public void SaveProduct(Product p)
        {
            iProductRepository.SaveProduct(p);
        }
        public void DeleteProduct(Product p)
        {
            iProductRepository.DeleteProduct(p);
        }
        public void UpdateProduct(Product p)
        {
            iProductRepository.UpdateProduct(p);
        }
        public List<Product> GetProducts()
        {
            return iProductRepository.GetProducts();
        }
        public Product GetProductById(int id)
        {
            return iProductRepository.GetProductById(id);
>>>>>>> C-Sharp-project1/master
        }
    }
}
