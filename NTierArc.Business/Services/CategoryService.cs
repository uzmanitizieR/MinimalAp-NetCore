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
    public sealed  class CategoryService (ApplicationDbContext dbContext)
    {

        public async Task CreateAsync(CreateCategoryDto request, CancellationToken cancellationToken)
        {
            bool isNameexist = await dbContext.Categories.AnyAsync(p => p.Name == request.Name);

            if (isNameexist)
            {
                throw new Exception("bu ad kullanılmıs");
            }
            Category category = new()
            {
                Name = request.Name
            };

            dbContext.Categories.Add(category);
            await dbContext.SaveChangesAsync(cancellationToken);
        }
        

        public async Task<List<CategoryDto>> GetAllAsync(CancellationToken cancellationToken)
        {
            List<Category> categories = await dbContext.Categories.Where(p => p.IsDeleted == false).ToListAsync(cancellationToken);
            return categories.Select(p => new CategoryDto(p.Id, p.Name)).ToList();
        }

        public async Task<CategoryDto> GetByIdAsync(Guid id, CancellationToken cancellationToken)
        {
            Category category = await dbContext.Categories.FirstOrDefaultAsync(p => p.Id == id && p.IsDeleted == false, cancellationToken);
            if (category == null)
            {
                throw new Exception("bu id'li kategori bulunamadi");
            }
            return new CategoryDto(category.Id, category.Name);
        }

        public async Task UpdateAsync(Guid id, UpdateCategoryDto request, CancellationToken cancellationToken)
        {
            Category category = await dbContext.Categories.FirstOrDefaultAsync(p => p.Id == id && p.IsDeleted == false, cancellationToken);
            if (category == null)
            {
                throw new Exception("bu id'li kategori bulunamadi");
            }
            category.Name = request.Name;
            await dbContext.SaveChangesAsync(cancellationToken);
        }

        public async Task DeleteAsync(Guid id, CancellationToken cancellationToken)
        {
            Category category = await dbContext.Categories.FirstOrDefaultAsync(p => p.Id == id && p.IsDeleted == false, cancellationToken);
            if (category == null)
            {
                throw new Exception("bu id'li kategori bulunamadi");
            }
            category.IsDeleted = true;
            await dbContext.SaveChangesAsync(cancellationToken);
        }
    }
}
