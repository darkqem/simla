using Newtonsoft.Json;

namespace simla.Models
{
    public class Repair
    {
        // Основные поля из таблицы repairs
        [JsonProperty("id")]
        public int Id { get; set; }
        
        [JsonProperty("request_id")]
        public int RequestId { get; set; }
        
        [JsonProperty("mechanic_id")]
        public int MechanicId { get; set; }
        
        [JsonProperty("work_description")]
        public string? WorkDescription { get; set; }
        
        [JsonProperty("repair_cost")]
        public string RepairCost { get; set; } = string.Empty;
        
        [JsonProperty("start_date")]
        public DateTime StartDate { get; set; }
        
        [JsonProperty("end_date")]
        public DateTime? EndDate { get; set; }
        
        // Связанные данные из таблицы requests (через request_id)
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
        
        // Навигационные свойства для удобства
        public Request? Request { get; set; }
        public Client? Client { get; set; }
        public Employee? Mechanic { get; set; }
    }
}
