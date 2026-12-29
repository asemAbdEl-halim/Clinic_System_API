namespace ClinicSystem.DTOs.Clinic
{
    public class UpdateClinicDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string Specialty { get; set; } = null!;
        public string Location { get; set; } = null!;
        public string Phone { get; set; } = null!;

    }
}
