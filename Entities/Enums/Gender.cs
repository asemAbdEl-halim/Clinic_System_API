using System.Text.Json.Serialization;

namespace ClinicSystem.Entities.Enums
{
    [JsonConverter(typeof(JsonStringEnumConverter))] // Enum -> String
    public enum Gender
    {
        Male = 1,
        Female
    }
}
