using Newtonsoft.Json;

namespace simla.Models
{
    public class Request
    {
        [JsonProperty("id")]
        public int Id { get; set; }
        
        [JsonProperty("client_id")]
        public int ClientId { get; set; }
        
        [JsonProperty("fault_description")]
        public string? FaultDescription { get; set; }
        
        [JsonProperty("request_creation_date")]
        public DateTime RequestCreationDate { get; set; }
        
        [JsonProperty("employee_id")]
        public int EmployeeId { get; set; }
        
        [JsonProperty("request_status")]
        public string RequestStatus { get; set; } = string.Empty;
        
        [JsonProperty("repair_payment_date")]
        public DateTime? RepairPaymentDate { get; set; }
        
        [JsonProperty("car_number")]
        public string CarNumber { get; set; } = string.Empty;
        
        [JsonProperty("repair_cost")]
        public string RepairCost { get; set; } = string.Empty;
    }
}
