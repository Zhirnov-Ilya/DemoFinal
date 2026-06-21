using Microsoft.EntityFrameworkCore;
using ShoesShop.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;


namespace ShoesShop.Services
{
    internal class DatabaseService
    {

        public DatabaseService()
        {

        }

        public async Task<bool> TestConnection()
        {
            try
            {
                using var context = new AppDbContext();
                return await context.Database.CanConnectAsync();
            }
            catch
            {
                return false;
            }
        }

        public async Task<User?> GetUserByLoginPassword(string login, string password)
        {
            using var context = new AppDbContext();
            return await context.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.Login == login && u.PasswordUser == password);
        }

        public async Task<List<Order>> GetAllOrders()
        {
            using var context = new AppDbContext();
            return await context.Orders
                .Include(p => p.PickUpPoint)
                .Include(p => p.Status)
                .ToListAsync();
        }


        public async Task<Order?> GetOrderById(int id)
        {
            using var context = new AppDbContext();
            return await context.Orders
                .Include(o => o.Status)
                .Include(o => o.PickUpPoint)
                .FirstOrDefaultAsync(o => o.Id == id);
        }

        public async Task<List<Status>> GetAllStatuses()
        {
            using var context = new AppDbContext();
            return await context.Statuses.ToListAsync();
        }

        public async Task<List<PickUpPoint>> GetAllPickUpPoints()
        {
            using var context = new AppDbContext();
            return await context.PickUpPoints.ToListAsync();
        }

        public async Task AddOrder(Order order)
        {
            using var context = new AppDbContext();
            await context.Orders.AddAsync(order);
            await context.SaveChangesAsync();
        }

        public async Task UpdateOrder(Order order)
        {
            using var context = new AppDbContext();
            var existing = await context.Orders.FindAsync(order.Id);
            if (existing != null)
            {
                existing.StatusId = order.StatusId;
                existing.PickUpPointId = order.PickUpPointId;
                existing.DateDelivery = order.DateDelivery;

                await context.SaveChangesAsync();
            }
        }

        public async Task<bool> DeleteOrder(int id)
        {
            using var context = new AppDbContext();
            var order = await context.Orders.FindAsync(id);
            if (order != null)
            {
                context.Orders.Remove(order);
                await context.SaveChangesAsync();
                return true;
            }
            return false;
        }
        public async Task<List<Product>> GetAllProducts()
        {
            using var context = new AppDbContext();
            return await context.Products
                .Include(p => p.NameProduct)    
                .Include(p => p.Category)
                .Include(p => p.Producer)
                .Include(p => p.Supplier)
                .Include(p => p.Unit)
                .ToListAsync();
        }

        public async Task<List<Category>> GetAllCategories()
        {
            using var context = new AppDbContext();
            return await context.Categories.ToListAsync();
        }

        public async Task<List<Producer>> GetAllProducers()
        {
            using var context = new AppDbContext();
            return await context.Producers.ToListAsync();
        }

        public async Task<List<Supplier>> GetAllSuppliers()
        {
            using var context = new AppDbContext();
            return await context.Suppliers.ToListAsync();
        }

        public async Task<List<Unit>> GetAllUnits()
        {
            using var context = new AppDbContext();
            return await context.Units.ToListAsync();
        }

        public async Task<List<GoodsName>> GetAllGoodsNames()
        {
            using var context = new AppDbContext();
            return await context.GoodsNames.ToListAsync();
        }

        public async Task<Product?> GetProductByArticle(string article)
        {
            using var context = new AppDbContext();
            return await context.Products
                .Include(p => p.NameProduct)     
                .Include(p => p.Category)
                .Include(p => p.Producer)
                .Include(p => p.Supplier)
                .Include(p => p.Unit)
                .FirstOrDefaultAsync(p => p.Article == article);
        }

        public async Task AddProduct(Product product)
        {
            using var context = new AppDbContext();

            product.Article = Guid.NewGuid().ToString();

            await context.Products.AddAsync(product);
            await context.SaveChangesAsync();
        }

        public async Task UpdateProduct(Product product)
        {
            using var context = new AppDbContext();

            var existing = await context.Products.FindAsync(product.Article);
            if (existing != null)
            {
                existing.NameProductId = product.NameProductId;
                existing.UnitId = product.UnitId;
                existing.Price = product.Price;
                existing.SupplierId = product.SupplierId;
                existing.ProducerId = product.ProducerId;
                existing.CategoryId = product.CategoryId;
                existing.Discount = product.Discount;
                existing.Remains = product.Remains;
                existing.Description = product.Description;
                existing.ImagePath = product.ImagePath;

                await context.SaveChangesAsync();
            }
        }

        public async Task<bool> DeleteProduct(string article)
        {
            using var context = new AppDbContext();

            var hasOrders = await context.OrderItems
                .AnyAsync(oi => oi.ProductId == article);

            if (hasOrders)
                return false;

            var product = await context.Products.FindAsync(article);
            if (product != null)
            {
                if (!string.IsNullOrEmpty(product.ImagePath))
                {
                    var fullPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, product.ImagePath);
                    if (System.IO.File.Exists(fullPath))
                        System.IO.File.Delete(fullPath);
                }

                context.Products.Remove(product);
                await context.SaveChangesAsync();
                return true;
            }
            return false;
        }

        public async Task<bool> IsProductInOrders(string article)
        {
            using var context = new AppDbContext();
            return await context.OrderItems
                .AnyAsync(oi => oi.ProductId == article);
        }
    }
}
