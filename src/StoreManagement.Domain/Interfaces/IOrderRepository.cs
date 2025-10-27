using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using StoreManagement.Domain.Entities;

namespace StoreManagement.Domain.Interfaces
{
    public interface IOrderRepository
    {
        Task<IEnumerable<Order>> GetAllAsync();
        Task<Order?> GetByIdAsync(Guid id);
        Task AddAsync(Order order);
        Task UpdateAsync(Order order);
        Task DeleteAsync(Guid id);
    }
}
