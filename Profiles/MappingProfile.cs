using AutoMapper;
using ClinicSystem.DTOs.Clinic;
using ClinicSystem.DTOs.Patient;
using ClinicSystem.Entities;

namespace ClinicSystem.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            MapClinics();
            MapPatients();
        }

        private void MapClinics()
        {
            CreateMap<Clinic, ClinicDto>();
            CreateMap<CreateClinicDto, Clinic>().ReverseMap();
            CreateMap<UpdateClinicDto, Clinic>();
        }
        private void MapPatients()
        {
            CreateMap<Patient, PatientDto>();
            CreateMap<CreatePatientDto, Patient>();
            CreateMap<UpdatePatientDto, Patient>();
        }

    }
}
