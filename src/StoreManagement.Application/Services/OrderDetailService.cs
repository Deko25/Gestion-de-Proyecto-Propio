using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using StoreManagement.Application.Interfaces;
using StoreManagement.Domain.Entities;
using StoreManagement.Domain.Interfaces;

namespace StoreManagement.Application.Services
{
    public class OrderDetailService : IOrderDetailService
    {
        private readonly IOrderDetailRepository _repo;
        public OrderDetailService(IOrderDetailRepository repo) => _repo = repo;

        public Task<IEnumerable<OrderDetail>> GetAllAsync() => _repo.GetAllAsync();
        public Task<OrderDetail?> GetByIdAsync(Guid id) => _repo.GetByIdAsync(id);
        public Task<IEnumerable<OrderDetail>> GetByOrderIdAsync(Guid orderId) => _repo.GetByOrderIdAsync(orderId);
        public Task CreateAsync(OrderDetail orderDetail) => _repo.AddAsync(orderDetail);
        public Task UpdateAsync(OrderDetail orderDetail) => _repo.UpdateAsync(orderDetail);
        public Task DeleteAsync(Guid id) => _repo.DeleteAsync(id);
    }
}
