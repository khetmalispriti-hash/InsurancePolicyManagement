using Insurance.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;

namespace Insurance.Infrastructure.Persistence
{
    public class InsuranceDbContext : DbContext
    {
        public InsuranceDbContext(DbContextOptions<InsuranceDbContext> options) : base(options) { }

        public DbSet<Policy> Policies { get; set; }
        public DbSet<Customer> Customers { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Policy>().HasKey(p => p.Id);
            modelBuilder.Entity<Customer>().HasKey(c => c.Id);

            modelBuilder.Entity<Customer>().HasData(
                new Customer { Id = Guid.Parse("11111111-1111-1111-1111-111111111111"), FirstName = "John", LastName = "Doe", Email = "john.doe@example.com", Phone = "1234567890" }
            );

            modelBuilder.Entity<Policy>().HasData(
                new Policy { Id = Guid.Parse("22222222-2222-2222-2222-222222222222"), PolicyNumber = "POL-0001", Type = Domain.Entities.PolicyType.Auto, CustomerId = Guid.Parse("11111111-1111-1111-1111-111111111111"), Premium = 500.00M, EffectiveDate = DateTime.UtcNow.Date, ExpiryDate = DateTime.UtcNow.Date.AddYears(1), Status = "Active" }
            );
        }
    }
}
