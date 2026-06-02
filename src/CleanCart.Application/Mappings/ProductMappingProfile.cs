using AutoMapper;
using CleanCart.Application.DTOs;
using CleanCart.Domain.Entities;

namespace CleanCart.Application.Mappings;

public class ProductMappingProfile : Profile
{
    public ProductMappingProfile()
    {
        CreateMap<Product, ProductDto>();
    }
}
