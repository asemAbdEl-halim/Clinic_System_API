using ClinicSystem.Entities.Enums;

namespace ClinicSystem.Entities
{
    public class Appointment : BaseEntity<int>
    {
        public Patient Patient { get; set; }
        public Doctor Doctor { get; set; }
        public int PatientId { get; set; }
        public int DoctorId { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public AppointmentStatus Status { get; set; } = AppointmentStatus.Scheduled;
    }
}
