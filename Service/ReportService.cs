using System;
using System.Net.Http;
using System.Threading.Tasks;

namespace simla.Service
{
    public class ReportService
    {
        private readonly HttpClient _httpClient;

        public ReportService()
        {
            _httpClient = new HttpClient();
        }

        // Генерация PDF отчета по поездкам через сервер (как в Vue.js)
        public async Task<string> GenerateTripsPdfReportAsync(DateTime startDate, DateTime endDate, string filePath)
        {
            try
            {
                // Формируем параметры запроса как в Vue.js
                var startDateStr = startDate.ToString("yyyy-MM-dd");
                var endDateStr = endDate.ToString("yyyy-MM-dd");
                
                // Отправляем запрос на сервер для генерации PDF (как в Vue.js)
                var response = await _httpClient.GetAsync($"http://localhost:5000/api/reports/trips?startDate={startDateStr}&endDate={endDateStr}&format=pdf");
                
                if (response.IsSuccessStatusCode)
                {
                    // Получаем PDF как byte array (как в Vue.js)
                    var pdfBytes = await response.Content.ReadAsByteArrayAsync();
                    
                    // Сохраняем PDF файл
                    await System.IO.File.WriteAllBytesAsync(filePath, pdfBytes);
                    
                    return filePath;
                }
                else
                {
                    // Получаем детали ошибки от сервера
                    var errorContent = await response.Content.ReadAsStringAsync();
                    throw new Exception($"Сервер вернул ошибку: {response.StatusCode}. Детали: {errorContent}");
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка создания PDF отчета: {ex.Message}", ex);
            }
        }

        // Генерация Excel отчета по поездкам через сервер (как в Vue.js)
        public async Task<string> GenerateTripsExcelReportAsync(DateTime startDate, DateTime endDate, string filePath)
        {
            try
            {
                // Формируем параметры запроса как в Vue.js
                var startDateStr = startDate.ToString("yyyy-MM-dd");
                var endDateStr = endDate.ToString("yyyy-MM-dd");
                
                // Отправляем запрос на сервер для генерации Excel (как в Vue.js)
                var response = await _httpClient.GetAsync($"http://localhost:5000/api/reports/trips?startDate={startDateStr}&endDate={endDateStr}&format=excel");
                
                if (response.IsSuccessStatusCode)
                {
                    // Получаем Excel как byte array (как в Vue.js)
                    var excelBytes = await response.Content.ReadAsByteArrayAsync();
                    
                    // Сохраняем Excel файл
                    await System.IO.File.WriteAllBytesAsync(filePath, excelBytes);
                    
                    return filePath;
                }
                else
                {
                    // Получаем детали ошибки от сервера
                    var errorContent = await response.Content.ReadAsStringAsync();
                    throw new Exception($"Сервер вернул ошибку: {response.StatusCode}. Детали: {errorContent}");
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка создания Excel отчета: {ex.Message}", ex);
            }
        }

        // Генерация PDF отчета по ремонтам через сервер (как в Vue.js)
        public async Task<string> GenerateRepairsPdfReportAsync(DateTime startDate, DateTime endDate, string filePath)
        {
            try
            {
                // Формируем параметры запроса как в Vue.js
                var startDateStr = startDate.ToString("yyyy-MM-dd");
                var endDateStr = endDate.ToString("yyyy-MM-dd");
                
                // Отправляем запрос на сервер для генерации PDF (как в Vue.js)
                var response = await _httpClient.GetAsync($"http://localhost:5000/api/reports/repairs?startDate={startDateStr}&endDate={endDateStr}&format=pdf");
                
                if (response.IsSuccessStatusCode)
                {
                    // Получаем PDF как byte array (как в Vue.js)
                    var pdfBytes = await response.Content.ReadAsByteArrayAsync();
                    
                    // Сохраняем PDF файл
                    await System.IO.File.WriteAllBytesAsync(filePath, pdfBytes);
                    
                    return filePath;
                }
                else
                {
                    // Получаем детали ошибки от сервера
                    var errorContent = await response.Content.ReadAsStringAsync();
                    throw new Exception($"Сервер вернул ошибку: {response.StatusCode}. Детали: {errorContent}");
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка создания PDF отчета: {ex.Message}", ex);
            }
        }

        // Генерация Excel отчета по ремонтам через сервер (как в Vue.js)
        public async Task<string> GenerateRepairsExcelReportAsync(DateTime startDate, DateTime endDate, string filePath)
        {
            try
            {
                // Формируем параметры запроса как в Vue.js
                var startDateStr = startDate.ToString("yyyy-MM-dd");
                var endDateStr = endDate.ToString("yyyy-MM-dd");
                
                // Отправляем запрос на сервер для генерации Excel (как в Vue.js)
                var response = await _httpClient.GetAsync($"http://localhost:5000/api/reports/repairs?startDate={startDateStr}&endDate={endDateStr}&format=excel");
                
                if (response.IsSuccessStatusCode)
                {
                    // Получаем Excel как byte array (как в Vue.js)
                    var excelBytes = await response.Content.ReadAsByteArrayAsync();
                    
                    // Сохраняем Excel файл
                    await System.IO.File.WriteAllBytesAsync(filePath, excelBytes);
                    
                    return filePath;
                }
                else
                {
                    // Получаем детали ошибки от сервера
                    var errorContent = await response.Content.ReadAsStringAsync();
                    throw new Exception($"Сервер вернул ошибку: {response.StatusCode}. Детали: {errorContent}");
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка создания Excel отчета: {ex.Message}", ex);
            }
        }

        // Генерация акта о поездке (печатная форма)
        public async Task<string> GenerateTripActAsync(int tripId, string filePath)
        {
            try
            {
                // Отправляем запрос на сервер для генерации акта о поездке
                var response = await _httpClient.GetAsync($"http://localhost:5000/api/reports/trip-act/{tripId}?format=pdf");
                
                if (response.IsSuccessStatusCode)
                {
                    // Получаем PDF как byte array
                    var pdfBytes = await response.Content.ReadAsByteArrayAsync();
                    
                    // Сохраняем PDF файл
                    await System.IO.File.WriteAllBytesAsync(filePath, pdfBytes);
                    
                    return filePath;
                }
                else
                {
                    // Получаем детали ошибки от сервера
                    var errorContent = await response.Content.ReadAsStringAsync();
                    throw new Exception($"Сервер вернул ошибку: {response.StatusCode}. Детали: {errorContent}");
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка создания акта о поездке: {ex.Message}", ex);
            }
        }

        // Генерация акта о ремонте (печатная форма)
        public async Task<string> GenerateRepairActAsync(int repairId, string filePath)
        {
            try
            {
                // Отправляем запрос на сервер для генерации акта о ремонте
                var response = await _httpClient.GetAsync($"http://localhost:5000/api/reports/repair-act/{repairId}?format=pdf");
                
                if (response.IsSuccessStatusCode)
                {
                    // Получаем PDF как byte array
                    var pdfBytes = await response.Content.ReadAsByteArrayAsync();
                    
                    // Сохраняем PDF файл
                    await System.IO.File.WriteAllBytesAsync(filePath, pdfBytes);
                    
                    return filePath;
                }
                else
                {
                    // Получаем детали ошибки от сервера
                    var errorContent = await response.Content.ReadAsStringAsync();
                    throw new Exception($"Сервер вернул ошибку: {response.StatusCode}. Детали: {errorContent}");
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка создания акта о ремонте: {ex.Message}", ex);
            }
        }

        // Генерация PDF отчета по автомобилям
        public async Task<string> GenerateCarsPdfReportAsync(DateTime startDate, DateTime endDate, string filePath)
        {
            try
            {
                // Формируем параметры запроса
                var startDateStr = startDate.ToString("yyyy-MM-dd");
                var endDateStr = endDate.ToString("yyyy-MM-dd");
                
                // Отправляем запрос на сервер для генерации PDF
                var response = await _httpClient.GetAsync($"http://localhost:5000/api/reports/cars?startDate={startDateStr}&endDate={endDateStr}&format=pdf");
                
                if (response.IsSuccessStatusCode)
                {
                    // Получаем PDF как byte array
                    var pdfBytes = await response.Content.ReadAsByteArrayAsync();
                    
                    // Сохраняем PDF файл
                    await System.IO.File.WriteAllBytesAsync(filePath, pdfBytes);
                    
                    return filePath;
                }
                else
                {
                    // Получаем детали ошибки от сервера
                    var errorContent = await response.Content.ReadAsStringAsync();
                    throw new Exception($"Сервер вернул ошибку: {response.StatusCode}. Детали: {errorContent}");
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка создания PDF отчета по автомобилям: {ex.Message}", ex);
            }
        }

        // Генерация Excel отчета по автомобилям
        public async Task<string> GenerateCarsExcelReportAsync(DateTime startDate, DateTime endDate, string filePath)
        {
            try
            {
                // Формируем параметры запроса
                var startDateStr = startDate.ToString("yyyy-MM-dd");
                var endDateStr = endDate.ToString("yyyy-MM-dd");
                
                // Отправляем запрос на сервер для генерации Excel
                var response = await _httpClient.GetAsync($"http://localhost:5000/api/reports/cars?startDate={startDateStr}&endDate={endDateStr}&format=excel");
                
                if (response.IsSuccessStatusCode)
                {
                    // Получаем Excel как byte array
                    var excelBytes = await response.Content.ReadAsByteArrayAsync();
                    
                    // Сохраняем Excel файл
                    await System.IO.File.WriteAllBytesAsync(filePath, excelBytes);
                    
                    return filePath;
                }
                else
                {
                    // Получаем детали ошибки от сервера
                    var errorContent = await response.Content.ReadAsStringAsync();
                    throw new Exception($"Сервер вернул ошибку: {response.StatusCode}. Детали: {errorContent}");
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка создания Excel отчета по автомобилям: {ex.Message}", ex);
            }
        }

        // Генерация PDF отчета по водителям
        public async Task<string> GenerateDriversPdfReportAsync(DateTime startDate, DateTime endDate, string filePath)
        {
            try
            {
                // Формируем параметры запроса
                var startDateStr = startDate.ToString("yyyy-MM-dd");
                var endDateStr = endDate.ToString("yyyy-MM-dd");
                
                // Отправляем запрос на сервер для генерации PDF
                var response = await _httpClient.GetAsync($"http://localhost:5000/api/reports/drivers?startDate={startDateStr}&endDate={endDateStr}&format=pdf");
                
                if (response.IsSuccessStatusCode)
                {
                    // Получаем PDF как byte array
                    var pdfBytes = await response.Content.ReadAsByteArrayAsync();
                    
                    // Сохраняем PDF файл
                    await System.IO.File.WriteAllBytesAsync(filePath, pdfBytes);
                    
                    return filePath;
                }
                else
                {
                    // Получаем детали ошибки от сервера
                    var errorContent = await response.Content.ReadAsStringAsync();
                    throw new Exception($"Сервер вернул ошибку: {response.StatusCode}. Детали: {errorContent}");
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка создания PDF отчета по водителям: {ex.Message}", ex);
            }
        }

        // Генерация Excel отчета по водителям
        public async Task<string> GenerateDriversExcelReportAsync(DateTime startDate, DateTime endDate, string filePath)
        {
            try
            {
                // Формируем параметры запроса
                var startDateStr = startDate.ToString("yyyy-MM-dd");
                var endDateStr = endDate.ToString("yyyy-MM-dd");
                
                // Отправляем запрос на сервер для генерации Excel
                var response = await _httpClient.GetAsync($"http://localhost:5000/api/reports/drivers?startDate={startDateStr}&endDate={endDateStr}&format=excel");
                
                if (response.IsSuccessStatusCode)
                {
                    // Получаем Excel как byte array
                    var excelBytes = await response.Content.ReadAsByteArrayAsync();
                    
                    // Сохраняем Excel файл
                    await System.IO.File.WriteAllBytesAsync(filePath, excelBytes);
                    
                    return filePath;
                }
                else
                {
                    // Получаем детали ошибки от сервера
                    var errorContent = await response.Content.ReadAsStringAsync();
                    throw new Exception($"Сервер вернул ошибку: {response.StatusCode}. Детали: {errorContent}");
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка создания Excel отчета по водителям: {ex.Message}", ex);
            }
        }

        // Генерация PDF отчета по клиентам
        public async Task<string> GenerateClientsPdfReportAsync(DateTime startDate, DateTime endDate, string filePath)
        {
            try
            {
                // Формируем параметры запроса
                var startDateStr = startDate.ToString("yyyy-MM-dd");
                var endDateStr = endDate.ToString("yyyy-MM-dd");
                
                // Отправляем запрос на сервер для генерации PDF
                var response = await _httpClient.GetAsync($"http://localhost:5000/api/reports/clients?startDate={startDateStr}&endDate={endDateStr}&format=pdf");
                
                if (response.IsSuccessStatusCode)
                {
                    // Получаем PDF как byte array
                    var pdfBytes = await response.Content.ReadAsByteArrayAsync();
                    
                    // Сохраняем PDF файл
                    await System.IO.File.WriteAllBytesAsync(filePath, pdfBytes);
                    
                    return filePath;
                }
                else
                {
                    // Получаем детали ошибки от сервера
                    var errorContent = await response.Content.ReadAsStringAsync();
                    throw new Exception($"Сервер вернул ошибку: {response.StatusCode}. Детали: {errorContent}");
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка создания PDF отчета по клиентам: {ex.Message}", ex);
            }
        }

        // Генерация Excel отчета по клиентам
        public async Task<string> GenerateClientsExcelReportAsync(DateTime startDate, DateTime endDate, string filePath)
        {
            try
            {
                // Формируем параметры запроса
                var startDateStr = startDate.ToString("yyyy-MM-dd");
                var endDateStr = endDate.ToString("yyyy-MM-dd");
                
                // Отправляем запрос на сервер для генерации Excel
                var response = await _httpClient.GetAsync($"http://localhost:5000/api/reports/clients?startDate={startDateStr}&endDate={endDateStr}&format=excel");
                
                if (response.IsSuccessStatusCode)
                {
                    // Получаем Excel как byte array
                    var excelBytes = await response.Content.ReadAsByteArrayAsync();
                    
                    // Сохраняем Excel файл
                    await System.IO.File.WriteAllBytesAsync(filePath, excelBytes);
                    
                    return filePath;
                }
                else
                {
                    // Получаем детали ошибки от сервера
                    var errorContent = await response.Content.ReadAsStringAsync();
                    throw new Exception($"Сервер вернул ошибку: {response.StatusCode}. Детали: {errorContent}");
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка создания Excel отчета по клиентам: {ex.Message}", ex);
            }
        }

        // Генерация PDF отчета по сотрудникам
        public async Task<string> GenerateEmployeesPdfReportAsync(DateTime startDate, DateTime endDate, string filePath)
        {
            try
            {
                // Формируем параметры запроса
                var startDateStr = startDate.ToString("yyyy-MM-dd");
                var endDateStr = endDate.ToString("yyyy-MM-dd");
                
                // Отправляем запрос на сервер для генерации PDF
                var response = await _httpClient.GetAsync($"http://localhost:5000/api/reports/employees?startDate={startDateStr}&endDate={endDateStr}&format=pdf");
                
                if (response.IsSuccessStatusCode)
                {
                    // Получаем PDF как byte array
                    var pdfBytes = await response.Content.ReadAsByteArrayAsync();
                    
                    // Сохраняем PDF файл
                    await System.IO.File.WriteAllBytesAsync(filePath, pdfBytes);
                    
                    return filePath;
                }
                else
                {
                    // Получаем детали ошибки от сервера
                    var errorContent = await response.Content.ReadAsStringAsync();
                    throw new Exception($"Сервер вернул ошибку: {response.StatusCode}. Детали: {errorContent}");
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка создания PDF отчета по сотрудникам: {ex.Message}", ex);
            }
        }

        // Генерация Excel отчета по сотрудникам
        public async Task<string> GenerateEmployeesExcelReportAsync(DateTime startDate, DateTime endDate, string filePath)
        {
            try
            {
                // Формируем параметры запроса
                var startDateStr = startDate.ToString("yyyy-MM-dd");
                var endDateStr = endDate.ToString("yyyy-MM-dd");
                
                // Отправляем запрос на сервер для генерации Excel
                var response = await _httpClient.GetAsync($"http://localhost:5000/api/reports/employees?startDate={startDateStr}&endDate={endDateStr}&format=excel");
                
                if (response.IsSuccessStatusCode)
                {
                    // Получаем Excel как byte array
                    var excelBytes = await response.Content.ReadAsByteArrayAsync();
                    
                    // Сохраняем Excel файл
                    await System.IO.File.WriteAllBytesAsync(filePath, excelBytes);
                    
                    return filePath;
                }
                else
                {
                    // Получаем детали ошибки от сервера
                    var errorContent = await response.Content.ReadAsStringAsync();
                    throw new Exception($"Сервер вернул ошибку: {response.StatusCode}. Детали: {errorContent}");
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка создания Excel отчета по сотрудникам: {ex.Message}", ex);
            }
        }

        // Генерация PDF отчета по пассажирам
        public async Task<string> GeneratePassengersPdfReportAsync(DateTime startDate, DateTime endDate, string filePath)
        {
            try
            {
                // Формируем параметры запроса
                var startDateStr = startDate.ToString("yyyy-MM-dd");
                var endDateStr = endDate.ToString("yyyy-MM-dd");
                
                // Отправляем запрос на сервер для генерации PDF
                var response = await _httpClient.GetAsync($"http://localhost:5000/api/reports/passengers?startDate={startDateStr}&endDate={endDateStr}&format=pdf");
                
                if (response.IsSuccessStatusCode)
                {
                    // Получаем PDF как byte array
                    var pdfBytes = await response.Content.ReadAsByteArrayAsync();
                    
                    // Сохраняем PDF файл
                    await System.IO.File.WriteAllBytesAsync(filePath, pdfBytes);
                    
                    return filePath;
                }
                else
                {
                    // Получаем детали ошибки от сервера
                    var errorContent = await response.Content.ReadAsStringAsync();
                    throw new Exception($"Сервер вернул ошибку: {response.StatusCode}. Детали: {errorContent}");
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка создания PDF отчета по пассажирам: {ex.Message}", ex);
            }
        }

        // Генерация Excel отчета по пассажирам
        public async Task<string> GeneratePassengersExcelReportAsync(DateTime startDate, DateTime endDate, string filePath)
        {
            try
            {
                // Формируем параметры запроса
                var startDateStr = startDate.ToString("yyyy-MM-dd");
                var endDateStr = endDate.ToString("yyyy-MM-dd");
                
                // Отправляем запрос на сервер для генерации Excel
                var response = await _httpClient.GetAsync($"http://localhost:5000/api/reports/passengers?startDate={startDateStr}&endDate={endDateStr}&format=excel");
                
                if (response.IsSuccessStatusCode)
                {
                    // Получаем Excel как byte array
                    var excelBytes = await response.Content.ReadAsByteArrayAsync();
                    
                    // Сохраняем Excel файл
                    await System.IO.File.WriteAllBytesAsync(filePath, excelBytes);
                    
                    return filePath;
                }
                else
                {
                    // Получаем детали ошибки от сервера
                    var errorContent = await response.Content.ReadAsStringAsync();
                    throw new Exception($"Сервер вернул ошибку: {response.StatusCode}. Детали: {errorContent}");
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка создания Excel отчета по пассажирам: {ex.Message}", ex);
            }
        }

        // Генерация PDF отчета по поставщикам
        public async Task<string> GenerateSuppliersPdfReportAsync(DateTime startDate, DateTime endDate, string filePath)
        {
            try
            {
                // Формируем параметры запроса
                var startDateStr = startDate.ToString("yyyy-MM-dd");
                var endDateStr = endDate.ToString("yyyy-MM-dd");
                
                // Отправляем запрос на сервер для генерации PDF
                var response = await _httpClient.GetAsync($"http://localhost:5000/api/reports/suppliers?startDate={startDateStr}&endDate={endDateStr}&format=pdf");
                
                if (response.IsSuccessStatusCode)
                {
                    // Получаем PDF как byte array
                    var pdfBytes = await response.Content.ReadAsByteArrayAsync();
                    
                    // Сохраняем PDF файл
                    await System.IO.File.WriteAllBytesAsync(filePath, pdfBytes);
                    
                    return filePath;
                }
                else
                {
                    // Получаем детали ошибки от сервера
                    var errorContent = await response.Content.ReadAsStringAsync();
                    throw new Exception($"Сервер вернул ошибку: {response.StatusCode}. Детали: {errorContent}");
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка создания PDF отчета по поставщикам: {ex.Message}", ex);
            }
        }

        // Генерация Excel отчета по поставщикам
        public async Task<string> GenerateSuppliersExcelReportAsync(DateTime startDate, DateTime endDate, string filePath)
        {
            try
            {
                // Формируем параметры запроса
                var startDateStr = startDate.ToString("yyyy-MM-dd");
                var endDateStr = endDate.ToString("yyyy-MM-dd");
                
                // Отправляем запрос на сервер для генерации Excel
                var response = await _httpClient.GetAsync($"http://localhost:5000/api/reports/suppliers?startDate={startDateStr}&endDate={endDateStr}&format=excel");
                
                if (response.IsSuccessStatusCode)
                {
                    // Получаем Excel как byte array
                    var excelBytes = await response.Content.ReadAsByteArrayAsync();
                    
                    // Сохраняем Excel файл
                    await System.IO.File.WriteAllBytesAsync(filePath, excelBytes);
                    
                    return filePath;
                }
                else
                {
                    // Получаем детали ошибки от сервера
                    var errorContent = await response.Content.ReadAsStringAsync();
                    throw new Exception($"Сервер вернул ошибку: {response.StatusCode}. Детали: {errorContent}");
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка создания Excel отчета по поставщикам: {ex.Message}", ex);
            }
        }
    }
}
