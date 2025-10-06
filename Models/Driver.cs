using Newtonsoft.Json;

namespace simla.Models
{
    public class Driver
    {
        [JsonProperty("id")]
        public int Id { get; set; }
        
        [JsonProperty("last_name")]
        public string LastName { get; set; } = string.Empty;
        
        [JsonProperty("first_name")]
        public string FirstName { get; set; } = string.Empty;
        
        [JsonProperty("middle_name")]
        public string MiddleName { get; set; } = string.Empty;
        
        [JsonProperty("phone_number")]
        public string PhoneNumber { get; set; } = string.Empty;
        
        // Вычисляемое свойство для полного имени
        public string FullName => $"{LastName} {FirstName} {MiddleName}";
    }
}
