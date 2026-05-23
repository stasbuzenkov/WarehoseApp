using WarehouseApp.Data;
using WarehouseApp.Models;
using System;

namespace WarehouseApp.Services
{
    public class InventoryService
    {
        private readonly WarehouseContext _db;
        public InventoryService(WarehouseContext db) => _db = db;

        public void Change(int productId, int amount, string type)
        {
            var product = _db.Products.Find(productId);
            if (product != null)
            {
                product.Quantity += amount;
                _db.StockMovements.Add(new StockMovement
                {
                    ProductId = productId,
                    Amount = Math.Abs(amount),
                    Type = type,
                    Date = DateTime.Now
                });
                _db.SaveChanges();
            }
        }
    }
}