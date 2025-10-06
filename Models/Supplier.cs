using Newtonsoft.Json;

namespace simla.Models
{
    public class Supplier
    {
        [JsonProperty("id")]
        public int Id { get; set; }
        
        [JsonProperty("supplier_name")]
        public string SupplierName { get; set; } = string.Empty;
        
        [JsonProperty("supplier_address")]
        public string SupplierAddress { get; set; } = string.Empty;
        
        [JsonProperty("supplier_phone_number")]
        public string SupplierPhoneNumber { get; set; } = string.Empty;
    }
}
