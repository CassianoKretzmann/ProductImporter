namespace ProductImporter.Application.DTOs
{
    public class ProductFiltersDto
    {
        public string? Name { get; set; }

        public decimal? MinPrice { get; set; }

        public decimal? MaxPrice { get; set; }

        public DateTime? ExpirationFrom { get; set; }

        public DateTime? ExpirationTo { get; set; }

        public string? SortBy { get; set; } = "name";

        public string? Order { get; set; } = "asc";

        public int Page { get; set; } = 1;
        
        public int PageSize { get; set; } = 50;
    }
}
