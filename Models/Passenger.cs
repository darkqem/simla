using Newtonsoft.Json;

namespace simla.Models
{
    public class Passenger
    {
        [JsonProperty("id")]
        public int Id { get; set; }
        
        [JsonProperty("full_name")]
        public string FullName { get; set; } = string.Empty;
        
        [JsonProperty("phone_number")]
        public string PhoneNumber { get; set; } = string.Empty;
    }
}
