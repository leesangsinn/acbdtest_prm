using AutoMapper;
using BusinessObject.Models;
using DataAccess.DTO.OrderDetails;
using DataAccess.DTO.Orders;
using DataAccess.DTO.Products;
using DataAccess.DTO.Users;

namespace eStoreAPI.Mapper
{
    public class MapperConfig : Profile
    {
        public MapperConfig()
        {
            CreateMap<Product, CreateProductRequest>().ReverseMap();
            CreateMap<Product, UpdateProductRequest>().ReverseMap();
            CreateMap<Order, CreateOrderRequest>()
           .ForMember(dest => dest.OrderDetails, opt => opt.MapFrom(src => src.OrderDetails))
           .ReverseMap();

            CreateMap<Order, UpdateOrderRequest>()
           .ForMember(dest => dest.OrderDetails, opt => opt.MapFrom(src => src.OrderDetails))
           .ReverseMap();

            CreateMap<OrderDetail, CreateOrderDetailRequest>().ReverseMap();
            CreateMap<OrderDetail, UpdateOrderDetailRequest>().ReverseMap();

            CreateMap<AspNetUser, CreateUserRequest>().ReverseMap();
            CreateMap<AspNetUser, LoginRequest>().ReverseMap();
            CreateMap<AspNetUser, UpdateUserRequest>().ReverseMap();
        }
    }
}
