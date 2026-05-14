using Microsoft.AspNetCore.Mvc;
using ProductImporter.Application.DTOs;
using ProductImporter.Application.Interfaces.Services;

namespace ProductImporter.Api.Controllers
{
    /// <summary>
    /// Product management operations including retrieval with filtering and CSV import
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class ProductController(IProductService productService) : ControllerBase
    {
        private readonly IProductService _productService = productService;

        /// <summary>
        /// Retrieve products with advanced filtering, sorting, and pagination
        /// </summary>
        /// <param name="filters">Query parameters for filtering, sorting, and pagination</param>
        /// <returns>A paginated list of products with total count</returns>
        /// <response code="200">Returns the paginated product list</response>
        /// <response code="400">If the request parameters are invalid</response>
        [HttpGet]
        [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public IActionResult GetProducts(
            [FromQuery] ProductFiltersDto filters)
        {
            var (products, total) = _productService.GetProductsAsync(filters);
            return Ok(new
            {
                Items = products,
                Total = total
            });
        }

        /// <summary>
        /// Import products from a CSV file
        /// </summary>
        /// <param name="file">CSV file containing product data</param>
        /// <returns>Import result with count of processed products</returns>
        /// <remarks>
        /// Expected CSV format:
        /// Name,Price,ExpirationDate
        /// "Product A",29.99,2024-12-31T23:59:59Z
        /// "Product B",15.50,2025-06-15T12:00:00Z
        /// </remarks>
        /// <response code="200">Returns the number of imported products</response>
        /// <response code="400">If the file is invalid or empty</response>
        /// <response code="500">If there's an error processing the file</response>
        [HttpPost("import")]
        [ProducesResponseType(typeof(ImportResultDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> ImportProducts(IFormFile file)
        {
            if (file is null || file.Length == 0)
                return BadRequest(new { Error = "A valid CSV file is required." });

            if (!file.FileName.EndsWith(".csv", StringComparison.OrdinalIgnoreCase))
                return BadRequest(new { Error = "Only CSV files are supported." });

            var result = await _productService.ImportProductsFromCsvAsync(file.OpenReadStream());

            if (result.Success)
                return Ok(result);
            else
                return StatusCode(500, new { Error = result.Message });
        }
    }
}
