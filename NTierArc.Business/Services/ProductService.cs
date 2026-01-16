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
    public sealed class ProductService(ApplicationDbContext dbContext)
    {
        public async Task CreateAsync(CreateProductDto request, CancellationToken cancellationToken)
        {
            bool isNameExist = await dbContext.Products.AnyAsync(p => p.Name == request.Name && p.IsDeleted == false);

            if (isNameExist)
            {
                throw new Exception("bu ad kullanılmıs");
            }

            bool categoryExists = await dbContext.Categories.AnyAsync(p => p.Id == request.CategoryId && p.IsDeleted == false, cancellationToken);
            if (!categoryExists)
            {
                throw new Exception("bu id'li kategori bulunamadi");
            }

            Product product = new()
            {
                Name = request.Name,
                UnitPrice = request.UnitPrice,
                CategpryId = request.CategoryId
            };

            dbContext.Products.Add(product);
            await dbContext.SaveChangesAsync(cancellationToken);
        }

        public async Task<List<ProductDto>> GetAllAsync(CancellationToken cancellationToken)
        {
            List<Product> products = await dbContext.Products.Where(p => p.IsDeleted == false).ToListAsync(cancellationToken);
            return products.Select(p => new ProductDto(p.Id, p.Name, p.UnitPrice, p.CategpryId)).ToList();
        }

        public async Task<ProductDto> GetByIdAsync(Guid id, CancellationToken cancellationToken)
        {
            Product product = await dbContext.Products.FirstOrDefaultAsync(p => p.Id == id && p.IsDeleted == false, cancellationToken);
            if (product == null)
            {
                throw new Exception("bu id'li urun bulunamadi");
            }
            return new ProductDto(product.Id, product.Name, product.UnitPrice, product.CategpryId);
        }

        public async Task UpdateAsync(Guid id, UpdateProductDto request, CancellationToken cancellationToken)
        {
            Product product = await dbContext.Products.FirstOrDefaultAsync(p => p.Id == id && p.IsDeleted == false, cancellationToken);
            if (product == null)
            {
                throw new Exception("bu id'li urun bulunamadi");
            }

            bool categoryExists = await dbContext.Categories.AnyAsync(p => p.Id == request.CategoryId && p.IsDeleted == false, cancellationToken);
            if (!categoryExists)
            {
                throw new Exception("bu id'li kategori bulunamadi");
            }

            product.Name = request.Name;
            product.UnitPrice = request.UnitPrice;
            product.CategpryId = request.CategoryId;

            await dbContext.SaveChangesAsync(cancellationToken);
        }

        public async Task DeleteAsync(Guid id, CancellationToken cancellationToken)
        {
            Product product = await dbContext.Products.FirstOrDefaultAsync(p => p.Id == id && p.IsDeleted == false, cancellationToken);
            if (product == null)
            {
                throw new Exception("bu id'li urun bulunamadi");
            }
            product.IsDeleted = true;
            await dbContext.SaveChangesAsync(cancellationToken);
        }
    }
}
