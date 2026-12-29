using ClinicSystem.Entities.Enums;
using System.ComponentModel.DataAnnotations;

namespace ClinicSystem.DTOs.Patient
{
    public class CreatePatientDto
    {
        public string FullName { get; set; }
        public string Phone { get; set; }
        public string? Email { get; set; }
        public DateOnly DateOfBirth { get; set; }
        public Gender Gender { get; set; }

    }
}
