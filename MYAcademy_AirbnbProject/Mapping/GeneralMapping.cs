using AutoMapper;
using MYAcademy_AirbnbProject.Dtos.AdminDtos;
using MYAcademy_AirbnbProject.Dtos.AmenityDtos;
using MYAcademy_AirbnbProject.Dtos.AppUserDtos;
using MYAcademy_AirbnbProject.Dtos.CategoryDtos;
using MYAcademy_AirbnbProject.Dtos.DistrictDtos;
using MYAcademy_AirbnbProject.Dtos.HouseDtos;
using MYAcademy_AirbnbProject.Dtos.ReservationDtos;
using MYAcademy_AirbnbProject.Dtos.ReviewDtos;
using MYAcademy_AirbnbProject.Entities;

namespace MYAcademy_AirbnbProject.Mapping
{
    public class GeneralMapping : Profile
    {
        public GeneralMapping() {

            CreateMap<Category, CreateCategoryDto>().ReverseMap();
            CreateMap<Category, UpdateCategoryDto>().ReverseMap();
            CreateMap<Category, ResultCategoryDto>().ReverseMap();

            CreateMap<House, CreateHouseDto>().ReverseMap();
            CreateMap<House, UpdateHouseDto>().ReverseMap();
            CreateMap<House, ResultHouseDto>().ReverseMap();

            CreateMap<District, CreateDistrictDto>().ReverseMap();
            CreateMap<District, UpdateDistrictDto>().ReverseMap();
            CreateMap<District, ResultDistrictDto>().ReverseMap();

            CreateMap<Review, CreateReviewDto>().ReverseMap();
            CreateMap<Review, UpdateReviewDto>().ReverseMap();
            CreateMap<Review, GetByIdReviewDto>().ReverseMap();
            CreateMap<Review, ResultReviewDto>().ReverseMap();

            CreateMap<AppUser, CreateAppUserDto>().ReverseMap();
            CreateMap<AppUser, UpdateAppUserDto>().ReverseMap();
            CreateMap<AppUser, ResultAppUserDto>().ReverseMap();

            CreateMap<Review, ResultReviewWithAppUserDto>().ForMember(x=>x.FirstName, opt => opt.Ignore()).ForMember(x => x.LastName, opt => opt.Ignore());

            CreateMap<Reservation, UpdateReservationDto>();
            CreateMap<Reservation, ResultReservationDto>()
                .ForMember(x => x.HouseDisplayTitle, opt => opt.Ignore())
                .ForMember(x => x.CustomerFullName, opt => opt.Ignore());

            CreateMap<Amenity, CreateAmenityDto>().ReverseMap();
            CreateMap<Amenity, UpdateAmenityDto>().ReverseMap();
            CreateMap<Amenity, ResultAmenityDto>().ReverseMap();

            CreateMap<Admin, ResultAdminDto>().ReverseMap();

        }
    }
}
