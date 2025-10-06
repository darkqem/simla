using System;
using System.Net.Http;
using System.Threading.Tasks;
using Newtonsoft.Json;
using System.Collections.Generic;
using simla.Models;

public class CarService
{
    private readonly HttpClient _httpClient;

    public CarService()
    {
        _httpClient = new HttpClient();
        _httpClient.BaseAddress = new Uri("http://localhost:5000/api/"); // URL вашего сервера
    }

    // Получить все автомобили
    public async Task<List<Car>> GetCarsAsync()
    {
        try
        {
            var response = await _httpClient.GetStringAsync("cars");
            return JsonConvert.DeserializeObject<List<Car>>(response);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Ошибка при загрузке автомобилей: " + ex.Message);
            return new List<Car>();
        }
    }

    // Получить автомобиль по ID
    public async Task<Car> GetCarByIdAsync(int id)
    {
        try
        {
            var response = await _httpClient.GetStringAsync($"cars/{id}");
            return JsonConvert.DeserializeObject<Car>(response);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Ошибка при загрузке автомобиля: " + ex.Message);
            return null;
        }
    }
}
