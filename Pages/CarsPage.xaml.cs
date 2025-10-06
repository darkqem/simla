using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Net.Http;
using Newtonsoft.Json;
using simla.Models;
using Microsoft.Win32;

namespace simla
{
    /// <summary>
    /// Логика взаимодействия для CarsPage.xaml
    /// </summary>
    public partial class CarsPage : Page
    {
        // Состояние данных (аналог data() из Vue.js)
        private int _carId = 0; // Текущий ID автомобиля
        private Car? _currentCar; // Текущий автомобиль
        private bool _showAddForm = false; // Показывать ли форму добавления
        private List<Driver> _drivers = new List<Driver>(); // Список водителей
        private List<Car> _cars = new List<Car>(); // Список всех автомобилей
        private Car _newCar = new Car(); // Новый автомобиль для добавления

        private readonly HttpClient _httpClient;
        private const string BaseUrl = "http://localhost:5000/api";

        public CarsPage()
        {
            InitializeComponent();
            _httpClient = new HttpClient();
            
            // Устанавливаем значения по умолчанию для дат отчетов
            dpReportStart.SelectedDate = new DateTime(2023, 1, 1);
            dpReportEnd.SelectedDate = new DateTime(2025, 1, 1);
            
            LoadInitialData(); // Загрузка начальных данных
        }

        // Загрузка начальных данных (аналог created() из Vue.js)
        private async void LoadInitialData()
        {
            await FetchDriversAsync();
            await FetchAllCarsAsync();
            
            // Устанавливаем первый автомобиль как текущий, если есть данные
            if (_cars.Count > 0)
            {
                _carId = _cars[0].Id;
                _currentCar = _cars[0];
            }
            
            DisplayCurrentCar();
        }

        // Вспомогательный метод для отладки JSON ответов
        private void LogJsonResponse(string endpoint, string json)
        {
            System.Diagnostics.Debug.WriteLine($"API Response from {endpoint}:");
            System.Diagnostics.Debug.WriteLine(json);
        }

        // Загрузка водителей (аналог fetchDrivers() из Vue.js)
        private async Task FetchDriversAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync($"{BaseUrl}/drivers");
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    LogJsonResponse("/drivers", json);

                    // API возвращает массив водителей напрямую, а не обернутый в ApiResponse
                    _drivers = JsonConvert.DeserializeObject<List<Driver>>(json) ?? new List<Driver>();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки водителей: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                _drivers = new List<Driver>();
            }
        }

        // Получение ФИО водителя (аналог getDriverFio() из Vue.js)
        private string GetDriverFio(int driverId)
        {
            var driver = _drivers.FirstOrDefault(d => d.Id == driverId);
            if (driver == null) return "Водитель не найден";
            return $"{driver.LastName} {driver.FirstName} {driver.MiddleName}";
        }

        // Загрузка всех автомобилей (аналог fetchCarData() из Vue.js)
        private async Task FetchAllCarsAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync($"{BaseUrl}/cars");
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    LogJsonResponse("/cars", json);

                    // API возвращает массив автомобилей напрямую
                    _cars = JsonConvert.DeserializeObject<List<Car>>(json) ?? new List<Car>();

                    // Находим текущий автомобиль по ID
                    _currentCar = _cars.FirstOrDefault(c => c.Id == _carId);
                }
                else
                {
                    _cars = new List<Car>();
                    _currentCar = null;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки автомобилей: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                _cars = new List<Car>();
                _currentCar = null;
            }
        }

        // Загрузка данных конкретного автомобиля по ID
        private async Task FetchCarDataAsync(int id)
        {
            try
            {
                var response = await _httpClient.GetAsync($"{BaseUrl}/cars/{id}");
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    LogJsonResponse($"/cars/{id}", json);

                    // API возвращает объект автомобиля напрямую
                    _currentCar = JsonConvert.DeserializeObject<Car>(json);
                    _carId = _currentCar?.Id ?? id;
                    DisplayCurrentCar();
                }
                else
                {
                    _currentCar = null;
                    DisplayCurrentCar();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки автомобиля: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                _currentCar = null;
                DisplayCurrentCar();
            }
        }

        // Отображение текущего автомобиля
        private void DisplayCurrentCar()
        {
            if (_currentCar != null)
            {
                txtCarId.Text = _currentCar.Id.ToString();
                txtDriverId.Text = _currentCar.DriverId.ToString();
                txtDriverFio.Text = GetDriverFio(_currentCar.DriverId);
                txtCarNumber.Text = _currentCar.CarNumber;
                txtSeatsCount.Text = _currentCar.SeatsCount.ToString();
            }
            else
            {
                txtCarId.Text = "";
                txtDriverId.Text = "";
                txtDriverFio.Text = "Автомобиль не найден";
                txtCarNumber.Text = "";
                txtSeatsCount.Text = "";
            }
        }

        // Обновление автомобиля (аналог updateCar() из Vue.js)
        private async void UpdateCar()
        {
            if (_currentCar == null) return;

            try
            {
                // Создаем объект только с полями для обновления (без Id)
                var updateData = new
                {
                    driver_id = _currentCar.DriverId,
                    car_number = _currentCar.CarNumber,
                    seats_count = _currentCar.SeatsCount
                };

                var json = JsonConvert.SerializeObject(updateData);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PutAsync($"{BaseUrl}/cars/{_currentCar.Id}", content);
                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Данные обновлены!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

                    // Обновляем автомобиль в локальном списке
                    var index = _cars.FindIndex(c => c.Id == _currentCar.Id);
                    if (index >= 0)
                    {
                        _cars[index] = _currentCar;
                    }
                }
                else
                {
                    MessageBox.Show("Не удалось обновить данные", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка обновления: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Удаление автомобиля (аналог deleteCar() из Vue.js)
        private async void DeleteCar()
        {
            if (_currentCar == null) return;

            var result = MessageBox.Show("Вы уверены, что хотите удалить этот автомобиль?",
                "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    var response = await _httpClient.DeleteAsync($"{BaseUrl}/cars/{_currentCar.Id}");
                    if (response.IsSuccessStatusCode)
                    {
                        MessageBox.Show("Автомобиль удалён!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

                        // Удаляем автомобиль из локального списка
                        _cars.RemoveAll(c => c.Id == _currentCar.Id);

                        // Переходим к следующему автомобилю
                        GoToNext();

                        // Если это был последний автомобиль, переходим к предыдущему
                        if (_currentCar == null && _cars.Count > 0)
                        {
                            _carId = _cars.Last().Id;
                            _currentCar = _cars.Last();
                            DisplayCurrentCar();
                        }
                    }
                    else
                    {
                        MessageBox.Show("Не удалось удалить автомобиль", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка удаления: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        // Переход к следующему автомобилю (аналог goToNext() из Vue.js)
        private void GoToNext()
        {
            var currentIndex = _cars.FindIndex(c => c.Id == _carId);
            if (currentIndex >= 0 && currentIndex < _cars.Count - 1)
            {
                _carId = _cars[currentIndex + 1].Id;
                _currentCar = _cars[currentIndex + 1];
                DisplayCurrentCar();
            }
        }

        // Переход к предыдущему автомобилю (аналог goToPrevious() из Vue.js)
        private void GoToPrevious()
        {
            var currentIndex = _cars.FindIndex(c => c.Id == _carId);
            if (currentIndex > 0)
            {
                _carId = _cars[currentIndex - 1].Id;
                _currentCar = _cars[currentIndex - 1];
                DisplayCurrentCar();
            }
        }

        // Переключение формы добавления (аналог toggleAddForm() из Vue.js)
        private void ToggleAddForm()
        {
            _showAddForm = !_showAddForm;
            grpAddForm.Visibility = _showAddForm ? Visibility.Visible : Visibility.Collapsed;

            if (_showAddForm)
            {
                PrepareNewCar();
            }
        }

        // Подготовка нового автомобиля (аналог prepareNewCar() из Vue.js)
        private async void PrepareNewCar()
        {
            try
            {
                var response = await _httpClient.GetAsync($"{BaseUrl}/count/cars");
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    // API возвращает объект с maxId напрямую, а не обернутый в ApiResponse
                    var result = JsonConvert.DeserializeObject<CountResponse>(json);
                    var maxId = result?.MaxId ?? 0;

                    _newCar = new Car
                    {
                        Id = maxId,
                        DriverId = 0,
                        CarNumber = "",
                        SeatsCount = 0
                    };

                    DisplayNewCar();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при получении количества записей: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Отображение формы нового автомобиля
        private void DisplayNewCar()
        {
            txtNewCarId.Text = _newCar.Id.ToString();
            txtNewDriverId.Text = _newCar.DriverId.ToString();
            txtNewDriverFio.Text = GetDriverFio(_newCar.DriverId);
            txtNewCarNumber.Text = _newCar.CarNumber;
            txtNewSeatsCount.Text = _newCar.SeatsCount.ToString();
        }

        // Добавление нового автомобиля (аналог addNewCar() из Vue.js)
        private async void AddNewCar()
        {
            try
            {
                var json = JsonConvert.SerializeObject(_newCar);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync($"{BaseUrl}/cars", content);
                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Автомобиль добавлен!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

                    // Добавляем новый автомобиль в локальный список
                    _cars.Add(_newCar);

                    // Переходим к новому автомобилю
                    _carId = _newCar.Id;
                    _currentCar = _newCar;
                    DisplayCurrentCar();

                    _showAddForm = false;
                    grpAddForm.Visibility = Visibility.Collapsed;
                }
                else
                {
                    MessageBox.Show("Не удалось добавить автомобиль", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при добавлении автомобиля: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Обработчики событий кнопок
        private void BtnPrevious_Click(object sender, RoutedEventArgs e)
        {
            GoToPrevious();
        }

        private void BtnNext_Click(object sender, RoutedEventArgs e)
        {
            GoToNext();
        }

        private void BtnToggleAdd_Click(object sender, RoutedEventArgs e)
        {
            ToggleAddForm();
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            // Обновляем данные текущего автомобиля из полей ввода
            if (_currentCar != null)
            {
                if (int.TryParse(txtDriverId.Text, out int driverId))
                    _currentCar.DriverId = driverId;
                _currentCar.CarNumber = txtCarNumber.Text;
                if (int.TryParse(txtSeatsCount.Text, out int seatsCount))
                    _currentCar.SeatsCount = seatsCount;
            }
            UpdateCar();
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            DeleteCar();
        }

        private void BtnAddNew_Click(object sender, RoutedEventArgs e)
        {
            // Обновляем данные нового автомобиля из полей ввода
            if (int.TryParse(txtNewDriverId.Text, out int driverId))
                _newCar.DriverId = driverId;
            _newCar.CarNumber = txtNewCarNumber.Text;
            if (int.TryParse(txtNewSeatsCount.Text, out int seatsCount))
                _newCar.SeatsCount = seatsCount;

            AddNewCar();
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            ToggleAddForm();
        }

        // Обработчики изменения полей для обновления ФИО водителя
        private void TxtDriverId_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (int.TryParse(txtDriverId.Text, out int driverId))
            {
                txtDriverFio.Text = GetDriverFio(driverId);
            }
        }

        private void TxtNewDriverId_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (int.TryParse(txtNewDriverId.Text, out int driverId))
            {
                txtNewDriverFio.Text = GetDriverFio(driverId);
            }
        }

        // Обработчик кнопки генерации отчета
        private async void BtnGenerateReport_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Проверяем, что даты выбраны
                if (dpReportStart.SelectedDate == null || dpReportEnd.SelectedDate == null)
                {
                    MessageBox.Show("Выберите период для отчета", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Проверяем, что начальная дата не больше конечной
                if (dpReportStart.SelectedDate > dpReportEnd.SelectedDate)
                {
                    MessageBox.Show("Начальная дата не может быть больше конечной", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                // Получаем параметры отчета
                DateTime startDate = dpReportStart.SelectedDate.Value;
                DateTime endDate = dpReportEnd.SelectedDate.Value;
                string format = ((ComboBoxItem)cmbReportFormat.SelectedItem)?.Content?.ToString()?.ToLower() ?? "pdf";

                // Определяем расширение файла
                string fileExtension = format == "excel" ? "xlsx" : "pdf";
                string fileName = $"cars_report_{startDate:yyyy-MM-dd}_{endDate:yyyy-MM-dd}.{fileExtension}";

                // Выбираем место сохранения файла
                var saveFileDialog = new SaveFileDialog
                {
                    FileName = fileName,
                    DefaultExt = fileExtension,
                    Filter = format == "excel" 
                        ? "Excel файлы (*.xlsx)|*.xlsx|Все файлы (*.*)|*.*"
                        : "PDF файлы (*.pdf)|*.pdf|Все файлы (*.*)|*.*"
                };

                if (saveFileDialog.ShowDialog() == true)
                {
                    // Показываем сообщение о начале формирования отчета
                    MessageBox.Show("Формирование отчета...", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);

                    // Создаем сервис отчетов
                    var reportService = new Service.ReportService();
                    string resultPath = "";

                    // Формируем отчет по автомобилям
                    if (format == "pdf")
                    {
                        resultPath = await reportService.GenerateCarsPdfReportAsync(startDate, endDate, saveFileDialog.FileName);
                    }
                    else
                    {
                        resultPath = await reportService.GenerateCarsExcelReportAsync(startDate, endDate, saveFileDialog.FileName);
                    }

                    MessageBox.Show($"Отчет успешно сохранен: {resultPath}", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при формировании отчета: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }

    // Вспомогательные классы для работы с API
    public class ApiResponse<T>
    {
        public T? Data { get; set; }
        public bool Ok { get; set; }
        public int Status { get; set; }
    }

    public class CountResponse
    {
        public int MaxId { get; set; }
    }
}
