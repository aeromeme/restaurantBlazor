using AutoMapper;

namespace Restaurant.Services
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // Example: Map from OrderDto to CreateOrderDto and vice versa
            CreateMap<OrderDto, CreateOrderDto>().ReverseMap();
            CreateMap<OrderDetailDto, CreateOrderDetailDto>().ReverseMap();
            // Add other mappings as needed
        }
    }
}