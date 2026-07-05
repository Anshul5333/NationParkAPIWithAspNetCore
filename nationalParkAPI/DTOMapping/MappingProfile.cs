using AutoMapper;
using nationalParkAPI.Models;
using nationalParkAPI.Models.DTOs;

namespace nationalParkAPI.DTOMapping
{
    public class MappingProfile:Profile
    {
        public MappingProfile()
        {
            CreateMap<NationalPrakDto,NationalPark>().ReverseMap();
            CreateMap<TrailDto,Trail>().ReverseMap();
        }
    }
}
