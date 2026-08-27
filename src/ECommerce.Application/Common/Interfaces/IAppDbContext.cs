using ECommerce.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Application.Common.Interfaces
{
    public interface IAppDbContext
    {
         DbSet<Product> Products { get; }
         DbSet<Customer> Customers { get; }
         DbSet<Order> Orders { get; }
         DbSet<OrderItem> OrderItems { get; }
         DbSet<Coupon> Coupons { get; }
         DbSet<Payment> Payments { get; }
        Task<int> SaveChanges(CancellationToken cancellationToken = default);
    }
}
