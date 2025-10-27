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
    public class CustomerRepository : ICustomerRepository
    {
        private readonly StoreManagementDbContext _db;
        public CustomerRepository(StoreManagementDbContext db) => _db = db;

        public async Task AddAsync(Customer customer) { _db.Customers.Add(customer); await _db.SaveChangesAsync(); }
        public async Task DeleteAsync(Guid id) { var c = await _db.Customers.FindAsync(id); if (c != null) { _db.Customers.Remove(c); await _db.SaveChangesAsync(); } }
        public async Task<IEnumerable<Customer>> GetAllAsync() => await _db.Customers.AsNoTracking().ToListAsync();
        public async Task<Customer?> GetByIdAsync(Guid id) => await _db.Customers.AsNoTracking().FirstOrDefaultAsync(c => c.Id == id);
        public async Task UpdateAsync(Customer customer) { _db.Customers.Update(customer); await _db.SaveChangesAsync(); }
    }
}
