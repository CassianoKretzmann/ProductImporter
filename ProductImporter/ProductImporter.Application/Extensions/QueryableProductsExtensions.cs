using ProductImporter.Application.DTOs;
using ProductImporter.Domain.Entities;

public static class QueryableProductsExtensions
{
    public static IQueryable<Product> ApplyFilters(
        this IQueryable<Product> query,
        ProductFiltersDto filters)
    {
        if (!string.IsNullOrWhiteSpace(filters.Name))
            query = query.Where(p => p.Name.Contains(filters.Name));

        if (filters.MinPrice.HasValue)
            query = query.Where(p => p.Price >= filters.MinPrice.Value);

        if (filters.MaxPrice.HasValue)
            query = query.Where(p => p.Price <= filters.MaxPrice.Value);

        if (filters.ExpirationFrom.HasValue)
            query = query.Where(p => p.Expiration >= filters.ExpirationFrom.Value);

        if (filters.ExpirationTo.HasValue)
            query = query.Where(p => p.Expiration <= filters.ExpirationTo.Value);

        return query;
    }

    public static IQueryable<Product> ApplySorting(
        this IQueryable<Product> query,
        ProductFiltersDto filters)
    {
        var isDesc = filters.Order?.ToLower() == "desc";

        return filters.SortBy?.ToLower() switch
        {
            "price" => isDesc ? query.OrderByDescending(p => p.Price) : query.OrderBy(p => p.Price),
            "expiration" => isDesc ? query.OrderByDescending(p => p.Expiration) : query.OrderBy(p => p.Expiration),
            _ => isDesc ? query.OrderByDescending(p => p.Name) : query.OrderBy(p => p.Name),
        };
    }

    public static IQueryable<Product> ApplyPagination(
        this IQueryable<Product> query,
        ProductFiltersDto filters)
    {
        return query
            .Skip((filters.Page - 1) * filters.PageSize)
            .Take(filters.PageSize);
    }
}