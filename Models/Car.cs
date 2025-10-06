using Newtonsoft.Json;

namespace simla.Models
{
    public class Car
{
    [JsonProperty("id")]
    public int Id { get; set; }
    
    [JsonProperty("driver_id")]
    public int DriverId { get; set; } // Поле "driver_id" из JSON
    
    [JsonProperty("car_number")]
    public string CarNumber { get; set; } = string.Empty; // Поле "car_number" из JSON
    
    [JsonProperty("seats_count")]
    public int SeatsCount { get; set; } // Поле "seats_count" из JSON

    // Добавьте это для форматирования выводимых данных, если нужно
    public string DriverFullName { get; set; } = string.Empty;
}
}
