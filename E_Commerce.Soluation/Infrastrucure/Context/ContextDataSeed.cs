using Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Infrastrucure.Context
{
    public static class ContextDataSeed
    {

        private static DBContext _dbContext;
        public static void Seed(DBContext appDbContext)
        {
            _dbContext = appDbContext;
            _dbContext.Database.EnsureCreated();



            SeedProduct();

        }
        private static void SeedProduct()
        {
            string ProductJson = File.ReadAllText(@"SeedData" + Path.DirectorySeparatorChar + "ProductSeedData.json");
            var ProductsJson = JsonSerializer.Deserialize<List<Product>>(ProductJson);

            if (ProductsJson != null && ProductsJson.Any())
            {
                _dbContext.Database.OpenConnection();
                try
                {
                    if (!_dbContext.Products.Any())
                    {

                        _dbContext.Products.AddRange(ProductsJson);
                        _dbContext.SaveChanges();
                    }
                }
                catch
                {

                }
                finally
                {
                    _dbContext.Database.CloseConnection();
                }
            }
        }
    }
}
