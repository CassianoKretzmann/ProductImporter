using AutoMapper;
using ProductImporter.Application.DTOs;
using ProductImporter.Domain.Entities;

namespace ProductImporter.Application.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Product, ProductDto>().ReverseMap();
            CreateMap<ExchangeRate, ExchangeRateDto>().ReverseMap();
        }
    }
}
