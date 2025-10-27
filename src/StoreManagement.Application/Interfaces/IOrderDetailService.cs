using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using StoreManagement.Domain.Entities;

namespace StoreManagement.Application.Interfaces
{
    public interface IOrderDetailService
    {
        Task<IEnumerable<OrderDetail>> GetAllAsync();
        Task<OrderDetail?> GetByIdAsync(Guid id);
        Task<IEnumerable<OrderDetail>> GetByOrderIdAsync(Guid orderId);
        Task CreateAsync(OrderDetail orderDetail);
        Task UpdateAsync(OrderDetail orderDetail);
        Task DeleteAsync(Guid id);
    }
}
