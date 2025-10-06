using Newtonsoft.Json;

namespace simla.Models
{
    public class Employee
    {
        [JsonProperty("id")]
        public int Id { get; set; }
        
        [JsonProperty("last_name")]
        public string LastName { get; set; } = string.Empty;
        
        [JsonProperty("first_name")]
        public string FirstName { get; set; } = string.Empty;
        
        [JsonProperty("middle_name")]
        public string MiddleName { get; set; } = string.Empty;
        
        [JsonProperty("birth_date")]
        public DateTime BirthDate { get; set; }
        
        [JsonProperty("phone_number")]
        public string PhoneNumber { get; set; } = string.Empty;
        
        [JsonProperty("start_date")]
        public DateTime StartDate { get; set; }
        
        [JsonProperty("position")]
        public string Position { get; set; } = string.Empty;
        
        [JsonProperty("company_id")]
        public int? CompanyId { get; set; }
        
        // Вычисляемое свойство для полного имени
        public string FullName => $"{LastName} {FirstName} {MiddleName}";
    }
}
