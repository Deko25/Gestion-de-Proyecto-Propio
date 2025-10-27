using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using StoreManagement.Application.Interfaces;
using StoreManagement.Domain.Entities;
using StoreManagement.Domain.Interfaces;
using StoreManagement.Domain;

namespace StoreManagement.Application.Services
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _orderRepo;
        public OrderService(IOrderRepository orderRepo)
        {
            _orderRepo = orderRepo;
        }

        public Task<IEnumerable<Order>> GetAllAsync() => _orderRepo.GetAllAsync();
        public Task<Order?> GetByIdAsync(Guid id) => _orderRepo.GetByIdAsync(id);
        public Task CreateAsync(Order order) => _orderRepo.AddAsync(order);
        public Task UpdateAsync(Order order)
        {
            if (order.Status == OrderStatus.Cancelled)
                throw new InvalidOperationException("No se puede actualizar un pedido cancelado.");
            return _orderRepo.UpdateAsync(order);
        }
        public Task DeleteAsync(Guid id) => _orderRepo.DeleteAsync(id);
    }
}
