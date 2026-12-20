using MYAcademy_AirbnbProject.Dtos.HouseDtos;

namespace MYAcademy_AirbnbProject.Dtos.AiDtos
{
   
    public sealed record StayRequestDto(HouseSearchFilterDto Filter, string Explanation);
}
