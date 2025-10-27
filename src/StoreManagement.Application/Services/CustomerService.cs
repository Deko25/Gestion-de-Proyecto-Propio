using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using StoreManagement.Application.Interfaces;
using StoreManagement.Domain.Entities;
using StoreManagement.Domain.Interfaces;

namespace StoreManagement.Application.Services
{
    public class CustomerService : ICustomerService
    {
        private readonly ICustomerRepository _repo;
        public CustomerService(ICustomerRepository repo)
        {
            _repo = repo;
        }

        public Task<IEnumerable<Customer>> GetAllAsync() => _repo.GetAllAsync();
        public Task<Customer?> GetByIdAsync(Guid id) => _repo.GetByIdAsync(id);
        public Task CreateAsync(Customer customer) => _repo.AddAsync(customer);
        public Task UpdateAsync(Customer customer) => _repo.UpdateAsync(customer);
        public Task DeleteAsync(Guid id) => _repo.DeleteAsync(id);
    }
}
