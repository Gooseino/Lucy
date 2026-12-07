using API1.DTOs;
using API1.Models;
using AutoMapper;

namespace API1.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<int?, int>().ConvertUsing((src, dest) => src ?? dest);
            CreateMap<decimal?, decimal>().ConvertUsing((src, dest) => src ?? dest);

            CreateMap<Role, RoleDTO>()
                .ForMember(d => d.Id, o => o.MapFrom(s => s.IdRole));
            CreateMap<CreateRoleDTO, Role>()
                .ForMember(d => d.CreatedAt, o => o.MapFrom(_ => DateTime.UtcNow));
            CreateMap<UpdateRoleDTO, Role>();
            CreatePatchMap<PatchRoleDTO, Role>();

            CreateMap<Category, CategoryDTO>()
                .ForMember(d => d.Id, o => o.MapFrom(s => s.IdCategory));
            CreateMap<CreateCategoryDTO, Category>()
                .ForMember(d => d.CreatedAt, o => o.MapFrom(_ => DateTime.UtcNow));
            CreateMap<UpdateCategoryDTO, Category>();
            CreatePatchMap<PatchCategoryDTO, Category>();

            CreateMap<OrderStatus, OrderStatusDTO>()
                .ForMember(d => d.Id, o => o.MapFrom(s => s.IdStatus));
            CreateMap<CreateOrderStatusDTO, OrderStatus>()
                .ForMember(d => d.CreatedAt, o => o.MapFrom(_ => DateTime.UtcNow));
            CreateMap<UpdateOrderStatusDTO, OrderStatus>();
            CreatePatchMap<PatchOrderStatusDTO, OrderStatus>();

            CreateMap<Product, ProductDTO>()
                .ForMember(d => d.Id, o => o.MapFrom(s => s.IdProduct));
            CreateMap<CreateProductDTO, Product>()
                .ForMember(d => d.CreatedAt, o => o.MapFrom(_ => DateTime.UtcNow));
            CreateMap<UpdateProductDTO, Product>();
            CreatePatchMap<PatchProductDTO, Product>();

            CreateMap<User, UserDTO>()
                .ForMember(d => d.Id, o => o.MapFrom(s => s.IdUser));
            CreateMap<CreateUserDTO, User>()
                .ForMember(d => d.Password, o => o.Ignore())
                .ForMember(d => d.RegistrationDate, o => o.MapFrom(_ => DateOnly.FromDateTime(DateTime.UtcNow)))
                .ForMember(d => d.CreatedAt, o => o.MapFrom(_ => DateTime.UtcNow));
            CreateMap<UpdateUserDTO, User>()
                .ForMember(d => d.Password, o => o.Ignore());
            CreatePatchMap<PatchUserDTO, User>()
                .ForMember(d => d.Password, o => o.Ignore());

            CreateMap<Order, OrderDTO>()
                .ForMember(d => d.Id, o => o.MapFrom(s => s.IdOrder))
                .ForMember(d => d.Items, o => o.MapFrom(s => s.OrderItems));
            CreateMap<CreateOrderDTO, Order>()
                .ForMember(d => d.OrderDate, o => o.MapFrom(_ => DateOnly.FromDateTime(DateTime.UtcNow)))
                .ForMember(d => d.CreatedAt, o => o.MapFrom(_ => DateTime.UtcNow));
            CreateMap<UpdateOrderDTO, Order>();
            CreatePatchMap<PatchOrderDTO, Order>();

            CreateMap<OrderItem, OrderItemDTO>()
                .ForMember(d => d.Id, o => o.MapFrom(s => s.IdOrderItem));
            CreateMap<CreateOrderItemDTO, OrderItem>()
                .ForMember(d => d.CreatedAt, o => o.MapFrom(_ => DateTime.UtcNow));
            CreateMap<UpdateOrderItemDTO, OrderItem>();
            CreatePatchMap<PatchOrderItemDTO, OrderItem>();

            CreateMap<Cart, CartDTO>()
                .ForMember(d => d.Id, o => o.MapFrom(s => s.IdCart))
                .ForMember(d => d.Items, o => o.MapFrom(s => s.CartItems));
            CreateMap<CreateCartDTO, Cart>()
                .ForMember(d => d.CreatedDate, o => o.MapFrom(_ => DateOnly.FromDateTime(DateTime.UtcNow)))
                .ForMember(d => d.CreatedAt, o => o.MapFrom(_ => DateTime.UtcNow));
            CreateMap<UpdateCartDTO, Cart>();
            CreatePatchMap<PatchCartDTO, Cart>();

            CreateMap<CartItem, CartItemDTO>()
                .ForMember(d => d.Id, o => o.MapFrom(s => s.IdCartItem));
            CreateMap<CreateCartItemDTO, CartItem>()
                .ForMember(d => d.CreatedAt, o => o.MapFrom(_ => DateTime.UtcNow));
            CreateMap<UpdateCartItemDTO, CartItem>();
            CreatePatchMap<PatchCartItemDTO, CartItem>();

            CreateMap<Reservation, ReservationDTO>()
                .ForMember(d => d.Id, o => o.MapFrom(s => s.IdReservation))
                .ForMember(d => d.IsActive, o => o.MapFrom(s => s.CancelledAt == null));
            CreateMap<CreateReservationDTO, Reservation>()
                .ForMember(d => d.ReservedAt, o => o.MapFrom(_ => DateTime.UtcNow));
        }

        private IMappingExpression<TSource, TDestination> CreatePatchMap<TSource, TDestination>()
        {
            var map = CreateMap<TSource, TDestination>();
            map.ForAllMembers(o => o.Condition((src, dest, srcMember) => srcMember != null));
            return map;
        }
    }
}
