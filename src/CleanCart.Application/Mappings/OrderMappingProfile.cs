using AutoMapper;
using CleanCart.Application.DTOs;
using CleanCart.Domain.Entities;

namespace CleanCart.Application.Mappings;

public class OrderMappingProfile : Profile
{
    public OrderMappingProfile()
    {
        CreateMap<Order, OrderDto>()
            .ForMember(d => d.Items, o => o.MapFrom(s => s.Items));
        CreateMap<OrderItem, OrderItemDto>();
    }
}
