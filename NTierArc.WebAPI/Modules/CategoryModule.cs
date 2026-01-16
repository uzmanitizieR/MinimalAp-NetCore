using Carter;
using Microsoft.AspNetCore.Http.HttpResults;
using NTierArc.Business.Services;
using NTierArc.Entity.Dtos;

namespace NTierArc.WebAPI.Modules
{
    public class CategoryModule : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/api/categories").WithTags("Categories");

            group.MapGet("/", async (CategoryService categoryService, CancellationToken cancellationToken) =>
            {
                var categories = await categoryService.GetAllAsync(cancellationToken);
                return Results.Ok(categories);
            })
            .WithName("GetAllCategories")
            .WithSummary("Tüm kategorileri getirir")
            .Produces<List<CategoryDto>>(StatusCodes.Status200OK);

            group.MapGet("/{id:guid}", async (Guid id, CategoryService categoryService, CancellationToken cancellationToken) =>
            {
                try
                {
                    var category = await categoryService.GetByIdAsync(id, cancellationToken);
                    return Results.Ok(category);
                }
                catch (Exception ex)
                {
                    return Results.NotFound(new { message = ex.Message });
                }
            })
            .WithName("GetCategoryById")
            .WithSummary("ID'ye göre kategori getirir")
            .Produces<CategoryDto>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status404NotFound);

            group.MapPost("/", async (CreateCategoryDto request, CategoryService categoryService, CancellationToken cancellationToken) =>
            {
                try
                {
                    await categoryService.CreateAsync(request, cancellationToken);
                    return Results.Created($"/api/categories", request);
                }
                catch (Exception ex)
                {
                    return Results.BadRequest(new { message = ex.Message });
                }
            })
            .WithName("CreateCategory")
            .WithSummary("Yeni kategori oluşturur")
            .Accepts<CreateCategoryDto>("application/json")
            .Produces(StatusCodes.Status201Created)
            .Produces(StatusCodes.Status400BadRequest);

            group.MapPut("/{id:guid}", async (Guid id, UpdateCategoryDto request, CategoryService categoryService, CancellationToken cancellationToken) =>
            {
                try
                {
                    await categoryService.UpdateAsync(id, request, cancellationToken);
                    return Results.NoContent();
                }
                catch (Exception ex)
                {
                    return Results.BadRequest(new { message = ex.Message });
                }
            })
            .WithName("UpdateCategory")
            .WithSummary("Kategori günceller")
            .Accepts<UpdateCategoryDto>("application/json")
            .Produces(StatusCodes.Status204NoContent)
            .Produces(StatusCodes.Status400BadRequest)
            .Produces(StatusCodes.Status404NotFound);

            group.MapDelete("/{id:guid}", async (Guid id, CategoryService categoryService, CancellationToken cancellationToken) =>
            {
                try
                {
                    await categoryService.DeleteAsync(id, cancellationToken);
                    return Results.NoContent();
                }
                catch (Exception ex)
                {
                    return Results.BadRequest(new { message = ex.Message });
                }
            })
            .WithName("DeleteCategory")
            .WithSummary("Kategori siler (soft delete)")
            .Produces(StatusCodes.Status204NoContent)
            .Produces(StatusCodes.Status400BadRequest)
            .Produces(StatusCodes.Status404NotFound);
        }
    }
}
