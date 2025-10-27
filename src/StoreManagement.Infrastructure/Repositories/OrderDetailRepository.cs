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
    public class OrderDetailRepository : IOrderDetailRepository
    {
        private readonly StoreManagementDbContext _db;
        public OrderDetailRepository(StoreManagementDbContext db) => _db = db;

        public async Task AddAsync(OrderDetail orderDetail) { _db.OrderDetails.Add(orderDetail); await _db.SaveChangesAsync(); }
        public async Task DeleteAsync(Guid id) { var od = await _db.OrderDetails.FindAsync(id); if (od != null) { _db.OrderDetails.Remove(od); await _db.SaveChangesAsync(); } }
        public async Task<IEnumerable<OrderDetail>> GetAllAsync() => await _db.OrderDetails.AsNoTracking().ToListAsync();
        public async Task<OrderDetail?> GetByIdAsync(Guid id) => await _db.OrderDetails.AsNoTracking().FirstOrDefaultAsync(od => od.Id == id);
        public async Task<IEnumerable<OrderDetail>> GetByOrderIdAsync(Guid orderId) => await _db.OrderDetails.AsNoTracking().Where(od => od.OrderId == orderId).ToListAsync();
        public async Task UpdateAsync(OrderDetail orderDetail) { _db.OrderDetails.Update(orderDetail); await _db.SaveChangesAsync(); }
    }
}
