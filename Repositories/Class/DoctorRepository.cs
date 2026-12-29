using ClinicSystem.Contexts;
using ClinicSystem.Entities;
using ClinicSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ClinicSystem.Repositories.Classes
{
    public class DoctorRepository : GenericRepository<Doctor , int>, IDoctorRepository
    {
        private readonly ClinicDbContext dbContext;

        public DoctorRepository(ClinicDbContext dbContext) : base(dbContext)
        {
            this.dbContext = dbContext;
        }
        public async Task<IEnumerable<Doctor>> GetAllWithClinicAsync(CancellationToken ct = default)
      => await dbContext.Doctors.AsNoTracking()
                  .Include(d => d.Clinic)
                  .OrderBy(d => d.FullName)
                  .ToListAsync(ct);

        public Task<Doctor?> GetByIdWithClinicAsync(int id, CancellationToken ct = default)
            => dbContext.Doctors.Include(d => d.Clinic).FirstOrDefaultAsync(d => d.Id == id, ct);

        public async Task<IEnumerable<Doctor>> GetByClinicAsync(int clinicId, CancellationToken ct = default)
            => await dbContext.Doctors.AsNoTracking()
                        .Include(d => d.Clinic)
                        .Where(d => d.ClinicId == clinicId)
                        .OrderBy(d => d.FullName)
                        .ToListAsync(ct);
    }
}
