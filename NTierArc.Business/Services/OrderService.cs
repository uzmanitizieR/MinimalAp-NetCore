using Microsoft.EntityFrameworkCore;
using NTierArc.DataAccess.Context;
using NTierArc.Entity.Dtos;
using NTierArc.Entity.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NTierArc.Business.Services
{
    public sealed class OrderService(ApplicationDbContext dbContext)
    {
        public async Task CreateAsync(CreateOrderDto request, CancellationToken cancellationToken)
        {
            bool productExists = await dbContext.Products.AnyAsync(p => p.Id == request.ProductId && p.IsDeleted == false, cancellationToken);
            if (!productExists)
            {
                throw new Exception("bu id'li urun bulunamadi");
            }

            Order order = new()
            {
                OrderDate = request.OrderDate,
                Quantity = request.Quantity,
                ProductId = request.ProductId
            };

            dbContext.Orders.Add(order);
            await dbContext.SaveChangesAsync(cancellationToken);
        }

        public async Task<List<OrderDto>> GetAllAsync(CancellationToken cancellationToken)
        {
            List<Order> orders = await dbContext.Orders.Where(p => p.IsDeleted == false).ToListAsync(cancellationToken);
            return orders.Select(p => new OrderDto(p.Id, p.OrderDate, p.Quantity, p.ProductId)).ToList();
        }

        public async Task<OrderDto> GetByIdAsync(Guid id, CancellationToken cancellationToken)
        {
            Order order = await dbContext.Orders.FirstOrDefaultAsync(p => p.Id == id && p.IsDeleted == false, cancellationToken);
            if (order == null)
            {
                throw new Exception("bu id'li siparis bulunamadi");
            }
            return new OrderDto(order.Id, order.OrderDate, order.Quantity, order.ProductId);
        }

        public async Task UpdateAsync(Guid id, UpdateOrderDto request, CancellationToken cancellationToken)
        {
            Order order = await dbContext.Orders.FirstOrDefaultAsync(p => p.Id == id && p.IsDeleted == false, cancellationToken);
            if (order == null)
            {
                throw new Exception("bu id'li siparis bulunamadi");
            }

            bool productExists = await dbContext.Products.AnyAsync(p => p.Id == request.ProductId && p.IsDeleted == false, cancellationToken);
            if (!productExists)
            {
                throw new Exception("bu id'li urun bulunamadi");
            }

            order.OrderDate = request.OrderDate;
            order.Quantity = request.Quantity;
            order.ProductId = request.ProductId;

            await dbContext.SaveChangesAsync(cancellationToken);
        }

        public async Task DeleteAsync(Guid id, CancellationToken cancellationToken)
        {
            Order order = await dbContext.Orders.FirstOrDefaultAsync(p => p.Id == id && p.IsDeleted == false, cancellationToken);
            if (order == null)
            {
                throw new Exception("bu id'li siparis bulunamadi");
            }
            order.IsDeleted = true;
            await dbContext.SaveChangesAsync(cancellationToken);
        }
    }
}
