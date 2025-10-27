using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using StoreManagement.Domain.Entities;

namespace StoreManagement.Domain.Interfaces
{
    public interface IOrderDetailRepository
    {
        Task<IEnumerable<OrderDetail>> GetAllAsync();
        Task<OrderDetail?> GetByIdAsync(Guid id);
        Task<IEnumerable<OrderDetail>> GetByOrderIdAsync(Guid orderId);
        Task AddAsync(OrderDetail orderDetail);
        Task UpdateAsync(OrderDetail orderDetail);
        Task DeleteAsync(Guid id);
    }
}
