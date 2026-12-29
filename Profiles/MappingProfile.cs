using AutoMapper;
using ClinicSystem.DTOs.Clinic;
using ClinicSystem.Entities;

namespace ClinicSystem.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            MapClinics();
        }

        private void MapClinics()
        {
            CreateMap<Clinic, ClinicDto>();
            CreateMap<CreateClinicDto, Clinic>().ReverseMap();
            CreateMap<UpdateClinicDto, Clinic>();
        }
      
    }
}
