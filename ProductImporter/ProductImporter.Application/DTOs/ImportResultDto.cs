namespace ProductImporter.Application.DTOs
{
    public class ImportResultDto
    {
        public bool Success { get; set; }
        public int ImportedCount { get; set; }
        public required string Message { get; set; }
    }
}
