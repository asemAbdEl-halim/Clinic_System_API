using System.Text.Json.Serialization;

namespace ClinicSystem.Entities.Enums
{
    [JsonConverter(typeof(JsonStringEnumConverter))] // Enum -> String

    public enum DoctorTitle
    {
        Consultant,
        Specialist,
        Resident
    }
}
