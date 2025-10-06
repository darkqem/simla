using Newtonsoft.Json;

namespace simla.Models
{
    public class TripPassenger
    {
        [JsonProperty("id")]
        public int Id { get; set; }
        
        [JsonProperty("trip_id")]
        public int TripId { get; set; }
        
        // В API поле id содержит passenger_id
        public int PassengerId => Id;
        
        // Дополнительные свойства для отображения
        public string? PassengerName { get; set; }
        public string? PassengerPhone { get; set; }
    }
}
