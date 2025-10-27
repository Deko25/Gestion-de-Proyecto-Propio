using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using StoreManagement.Domain.Entities;
using StoreManagement.Domain.Interfaces;
using StoreManagement.Infrastructure.Data;

namespace StoreManagement.Infrastructure.Repositories
{
    public class OrderRepository : IOrderRepository
    {
        private readonly StoreManagementDbContext _db;
        public OrderRepository(StoreManagementDbContext db) => _db = db;

        public async Task AddAsync(Order order) { _db.Orders.Add(order); await _db.SaveChangesAsync(); }
        public async Task DeleteAsync(Guid id) { var o = await _db.Orders.FindAsync(id); if (o != null) { _db.Orders.Remove(o); await _db.SaveChangesAsync(); } }
        public async Task<IEnumerable<Order>> GetAllAsync() => await _db.Orders.Include(o => o.Items).AsNoTracking().ToListAsync();
        public async Task<Order?> GetByIdAsync(Guid id) => await _db.Orders.Include(o => o.Items).AsNoTracking().FirstOrDefaultAsync(o => o.Id == id);
        public async Task UpdateAsync(Order order) { _db.Orders.Update(order); await _db.SaveChangesAsync(); }
    }
}
