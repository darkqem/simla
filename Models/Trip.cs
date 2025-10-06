using Newtonsoft.Json;

namespace simla.Models
{
    public class Trip
    {
        [JsonProperty("id")]
        public int Id { get; set; }
        
        [JsonProperty("trip_status")]
        public string TripStatus { get; set; } = string.Empty;
        
        [JsonProperty("departure_point")]
        public string DeparturePoint { get; set; } = string.Empty;
        
        [JsonProperty("arrival_point")]
        public string ArrivalPoint { get; set; } = string.Empty;
        
        [JsonProperty("start_datetime")]
        public DateTime StartDateTime { get; set; }
        
        [JsonProperty("end_datetime")]
        public DateTime EndDateTime { get; set; }
        
        [JsonProperty("trip_cost")]
        public string TripCost { get; set; } = string.Empty;
        
        [JsonProperty("employee_id")]
        public int EmployeeId { get; set; }
        
        [JsonProperty("driver_id")]
        public int DriverId { get; set; }
        
        [JsonProperty("commission")]
        public string Commission { get; set; } = string.Empty;
        
        [JsonProperty("commission_collection_date")]
        public DateTime CommissionCollectionDate { get; set; }
        
        [JsonProperty("car_id")]
        public int? CarId { get; set; }
    }
}
