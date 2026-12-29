using AutoMapper;
using ClinicSystem.DTOs.Clinic;
using ClinicSystem.Entities;
using ClinicSystem.Exceptions;
using ClinicSystem.Repositories.Interfaces;
using ClinicSystem.Services.Interfaces;

namespace ClinicSystem.Services.Classes
{
    public class ClinicService // Primary CTOR
        (IGenericRepository<Clinic , int> clinicRepo , IMapper mapper) : IClinicService
    {
        public async Task<IEnumerable<ClinicDto>> GetAllAsync(CancellationToken ct = default)
        {
            var clinics = await clinicRepo.GetAllAsync(ct);
            return mapper.Map<IEnumerable<ClinicDto>>(clinics);
        }
        public async Task<ClinicDto?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            var clinic = await clinicRepo.GetByIdAsync(id, ct);
            return mapper.Map<ClinicDto>(clinic);
        }
        public async Task<ClinicDto?> CreateAsync(CreateClinicDto dto, CancellationToken ct = default)
        {
            if (await clinicRepo.AnyAsync(C => C.Name == dto.Name, ct))
                throw new ConflictException($"CLinic With Name: {dto.Name} is already exist");

            var clinic = mapper.Map<Clinic>(dto);
            await clinicRepo.AddAsync(clinic);
            return mapper.Map<ClinicDto>(clinic);
        }
        public async Task<bool> UpdateAsync(int id, UpdateClinicDto dto, CancellationToken ct = default)
        {
            var clinic = await clinicRepo.GetByIdAsync(id, ct);
            if (clinic is null) 
                throw new NotFoundException("NotFound");

            if (await clinicRepo.AnyAsync(C => C.Name == dto.Name && dto.Id != id, ct))
                throw new ConflictException($"Clinic With Name:{dto.Name} is already exist");

            mapper.Map(dto, clinic);
            return await clinicRepo.UpdateAsync(clinic) > 0;
        }
        public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
        {
            var clinic = await clinicRepo.GetByIdAsync(id, ct);
            if (clinic is null) return false;
            return await clinicRepo.DeleteAsync(clinic) > 0;
        }
        public async Task<bool> ChangeStatusAsync(int id, UpdateClinicStatusDto dto, CancellationToken ct = default)
        {
            var clinic = await clinicRepo.GetByIdAsync(id, ct);
            if (clinic is null) return false;
            clinic.IsActive = dto.IsActive;
            return await clinicRepo.UpdateAsync(clinic) > 0;

        }


    }
}
