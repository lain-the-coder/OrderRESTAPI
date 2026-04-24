using AutoMapper;
using OrderManagement.Repository.Models.Domain;
using OrderManagement.Services.DTOs;

namespace OrderManagement.Services.Mappings;

/// <summary>
/// AutoMapper profile defining mappings between Order entities and DTOs.
/// </summary>
public class AutoMapperProfile : Profile
{
    /// <summary>
    /// Initializes mapping configurations for order operations.
    /// </summary>
    public AutoMapperProfile()
    {
        // CreateOrderDTO → Order (ignores server-set fields)
        CreateMap<CreateOrderDTO, Order>()
            .ForMember(dest => dest.OrderId, opt => opt.Ignore())
            .ForMember(dest => dest.OrderDate, opt => opt.Ignore())
            .ForMember(dest => dest.Status, opt => opt.Ignore())
            .ForMember(dest => dest.IsActive, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedDate, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedDate, opt => opt.Ignore());

        // UpdateOrderDTO → Order (ignores identity and audit fields)
        CreateMap<UpdateOrderDTO, Order>()
            .ForMember(dest => dest.OrderId, opt => opt.Ignore())
            .ForMember(dest => dest.OrderDate, opt => opt.Ignore())
            .ForMember(dest => dest.IsActive, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedDate, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedDate, opt => opt.Ignore());

        // Order → OrderDTO (direct mapping, all fields)
        CreateMap<Order, OrderDTO>();
    }
}