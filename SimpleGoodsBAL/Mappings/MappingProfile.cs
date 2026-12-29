using AutoMapper;
using SimpleGoodsBAL.DTOs.Auth;
using SimpleGoodsBAL.DTOs.Categories;
using SimpleGoodsBAL.DTOs.Products;
using SimpleGoodsBAL.DTOs.Roles;
using SimpleGoodsBAL.DTOs.Sales;
using SimpleGoodsBAL.DTOs.Users;
using SimpleGoodsDAL.Models;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace SimpleGoodsBAL.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // Auth
            CreateMap<RegisterUserDto, User>()
                .ForMember(dest => dest.Password, opt => opt.Ignore());

            CreateMap<User, UserResponseDto>()
                .ForMember(dest => dest.Roles,
                    opt => opt.MapFrom(src => src.UserRoles
                        .Where(ur => ur.Role != null)
                        .Select(ur => ur.Role.RoleName)
                        .ToList()));

            // Categories
            CreateMap<Category, CategoryResponseDto>();
            CreateMap<SaveCategoryDto, Category>();
            CreateMap<Category, CategoryDto>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.CategoryId));

            // Products
            CreateMap<Product, ProductResponseDto>()
                .ForMember(dest => dest.CategoryName,
                    opt => opt.MapFrom(src => src.Category != null ? src.Category.Name : null));
            CreateMap<SaveProductDto, Product>();
            CreateMap<Product, ProductDto>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.ProductId));

            // Roles
            CreateMap<Role, RoleDto>();
            CreateMap<AssignRoleDto, UserRole>();

            // Sales
            CreateMap<SaleItem, SaleItemResponseDto>()
                .ForMember(dest => dest.ProductName,
                    opt => opt.MapFrom(src => src.Product != null ? src.Product.Name : "Unknown"));
            CreateMap<Sale, SaleResponseDto>()
                .ForMember(dest => dest.CustomerName,
                    opt => opt.MapFrom(src => src.User != null ? src.User.UserName : "Unknown"))
                .ForMember(dest => dest.CustomerEmail,
                    opt => opt.MapFrom(src => src.User != null ? src.User.EmailAddress : string.Empty))
                .ForMember(dest => dest.Items,
                    opt => opt.MapFrom(src => src.SaleItems));
            CreateMap<Product, LowStockProductDto>()
                .ForMember(dest => dest.ProductName,
                    opt => opt.MapFrom(src => src.Name));

            // Users
            CreateMap<EditUserDto, User>();
        }
    }
}