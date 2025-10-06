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
    /// Логика взаимодействия для DriverPage.xaml
    /// </summary>
    public partial class DriverPage : Page
    {
        // Состояние данных
        private int _driverId = 0; // Текущий ID водителя
        private Driver? _currentDriver; // Текущий водитель
        private bool _showAddForm = false; // Показывать ли форму добавления
        private List<Driver> _drivers = new List<Driver>(); // Список всех водителей
        private Driver _newDriver = new Driver(); // Новый водитель для добавления

        private readonly HttpClient _httpClient;
        private const string BaseUrl = "http://localhost:5000/api";

        public DriverPage()
        {
            InitializeComponent();
            _httpClient = new HttpClient();
            
            // Устанавливаем значения по умолчанию для дат отчетов
            dpReportStart.SelectedDate = new DateTime(2023, 1, 1);
            dpReportEnd.SelectedDate = new DateTime(2025, 1, 1);
            
            LoadInitialData(); // Загрузка начальных данных
        }

        // Загрузка начальных данных
        private async void LoadInitialData()
        {
            await FetchAllDriversAsync();
            
            // Устанавливаем первого водителя как текущего, если есть данные
            if (_drivers.Count > 0)
            {
                _driverId = _drivers[0].Id;
                _currentDriver = _drivers[0];
            }
            
            DisplayCurrentDriver();
        }

        // Вспомогательный метод для отладки JSON ответов
        private void LogJsonResponse(string endpoint, string json)
        {
            System.Diagnostics.Debug.WriteLine($"API Response from {endpoint}:");
            System.Diagnostics.Debug.WriteLine(json);
        }

        // Загрузка всех водителей
        private async Task FetchAllDriversAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync($"{BaseUrl}/drivers");
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    LogJsonResponse("/drivers", json);

                    // API возвращает массив водителей напрямую
                    _drivers = JsonConvert.DeserializeObject<List<Driver>>(json) ?? new List<Driver>();

                    // Находим текущего водителя по ID
                    _currentDriver = _drivers.FirstOrDefault(d => d.Id == _driverId);
                }
                else
                {
                    _drivers = new List<Driver>();
                    _currentDriver = null;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки водителей: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                _drivers = new List<Driver>();
                _currentDriver = null;
            }
        }

        // Загрузка данных конкретного водителя по ID
        private async Task FetchDriverDataAsync(int id)
        {
            try
            {
                var response = await _httpClient.GetAsync($"{BaseUrl}/drivers/{id}");
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    LogJsonResponse($"/drivers/{id}", json);

                    // API возвращает объект водителя напрямую
                    _currentDriver = JsonConvert.DeserializeObject<Driver>(json);
                    _driverId = _currentDriver?.Id ?? id;
                    DisplayCurrentDriver();
                }
                else
                {
                    _currentDriver = null;
                    DisplayCurrentDriver();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки водителя: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                _currentDriver = null;
                DisplayCurrentDriver();
            }
        }

        // Отображение текущего водителя
        private void DisplayCurrentDriver()
        {
            if (_currentDriver != null)
            {
                txtDriverId.Text = _currentDriver.Id.ToString();
                txtLastName.Text = _currentDriver.LastName;
                txtFirstName.Text = _currentDriver.FirstName;
                txtMiddleName.Text = _currentDriver.MiddleName;
                txtPhoneNumber.Text = _currentDriver.PhoneNumber;
            }
            else
            {
                txtDriverId.Text = "";
                txtLastName.Text = "";
                txtFirstName.Text = "";
                txtMiddleName.Text = "";
                txtPhoneNumber.Text = "";
            }
        }

        // Обновление водителя
        private async void UpdateDriver()
        {
            if (_currentDriver == null) return;

            try
            {
                // Создаем объект только с полями для обновления (без Id)
                var updateData = new
                {
                    last_name = _currentDriver.LastName,
                    first_name = _currentDriver.FirstName,
                    middle_name = _currentDriver.MiddleName,
                    phone_number = _currentDriver.PhoneNumber
                };

                var json = JsonConvert.SerializeObject(updateData);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PutAsync($"{BaseUrl}/drivers/{_currentDriver.Id}", content);
                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Данные обновлены!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

                    // Обновляем водителя в локальном списке
                    var index = _drivers.FindIndex(d => d.Id == _currentDriver.Id);
                    if (index >= 0)
                    {
                        _drivers[index] = _currentDriver;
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

        // Удаление водителя
        private async void DeleteDriver()
        {
            if (_currentDriver == null) return;

            var result = MessageBox.Show("Вы уверены, что хотите удалить этого водителя?",
                "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    var response = await _httpClient.DeleteAsync($"{BaseUrl}/drivers/{_currentDriver.Id}");
                    if (response.IsSuccessStatusCode)
                    {
                        MessageBox.Show("Водитель удалён!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

                        // Удаляем водителя из локального списка
                        _drivers.RemoveAll(d => d.Id == _currentDriver.Id);

                        // Переходим к следующему водителю
                        GoToNext();

                        // Если это был последний водитель, переходим к предыдущему
                        if (_currentDriver == null && _drivers.Count > 0)
                        {
                            _driverId = _drivers.Last().Id;
                            _currentDriver = _drivers.Last();
                            DisplayCurrentDriver();
                        }
                    }
                    else
                    {
                        MessageBox.Show("Не удалось удалить водителя", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка удаления: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        // Переход к следующему водителю
        private void GoToNext()
        {
            var currentIndex = _drivers.FindIndex(d => d.Id == _driverId);
            if (currentIndex >= 0 && currentIndex < _drivers.Count - 1)
            {
                _driverId = _drivers[currentIndex + 1].Id;
                _currentDriver = _drivers[currentIndex + 1];
                DisplayCurrentDriver();
            }
        }

        // Переход к предыдущему водителю
        private void GoToPrevious()
        {
            var currentIndex = _drivers.FindIndex(d => d.Id == _driverId);
            if (currentIndex > 0)
            {
                _driverId = _drivers[currentIndex - 1].Id;
                _currentDriver = _drivers[currentIndex - 1];
                DisplayCurrentDriver();
            }
        }

        // Переключение формы добавления
        private void ToggleAddForm()
        {
            _showAddForm = !_showAddForm;
            grpAddForm.Visibility = _showAddForm ? Visibility.Visible : Visibility.Collapsed;

            if (_showAddForm)
            {
                PrepareNewDriver();
            }
        }

        // Подготовка нового водителя
        private async void PrepareNewDriver()
        {
            try
            {
                var response = await _httpClient.GetAsync($"{BaseUrl}/count/drivers");
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    var result = JsonConvert.DeserializeObject<CountResponse>(json);
                    var maxId = result?.MaxId ?? 0;

                    _newDriver = new Driver
                    {
                        Id = maxId,
                        LastName = "",
                        FirstName = "",
                        MiddleName = "",
                        PhoneNumber = ""
                    };

                    DisplayNewDriver();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при получении количества записей: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Отображение формы нового водителя
        private void DisplayNewDriver()
        {
            txtNewDriverId.Text = _newDriver.Id.ToString();
            txtNewLastName.Text = _newDriver.LastName;
            txtNewFirstName.Text = _newDriver.FirstName;
            txtNewMiddleName.Text = _newDriver.MiddleName;
            txtNewPhoneNumber.Text = _newDriver.PhoneNumber;
        }

        // Добавление нового водителя
        private async void AddNewDriver()
        {
            try
            {
                var json = JsonConvert.SerializeObject(_newDriver);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync($"{BaseUrl}/drivers", content);
                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Водитель добавлен!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

                    // Добавляем нового водителя в локальный список
                    _drivers.Add(_newDriver);

                    // Переходим к новому водителю
                    _driverId = _newDriver.Id;
                    _currentDriver = _newDriver;
                    DisplayCurrentDriver();

                    _showAddForm = false;
                    grpAddForm.Visibility = Visibility.Collapsed;
                }
                else
                {
                    MessageBox.Show("Не удалось добавить водителя", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при добавлении водителя: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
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
            // Обновляем данные текущего водителя из полей ввода
            if (_currentDriver != null)
            {
                _currentDriver.LastName = txtLastName.Text;
                _currentDriver.FirstName = txtFirstName.Text;
                _currentDriver.MiddleName = txtMiddleName.Text;
                _currentDriver.PhoneNumber = txtPhoneNumber.Text;
            }
            UpdateDriver();
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            DeleteDriver();
        }

        private void BtnAddSave_Click(object sender, RoutedEventArgs e)
        {
            // Обновляем данные нового водителя из полей ввода
            _newDriver.LastName = txtNewLastName.Text;
            _newDriver.FirstName = txtNewFirstName.Text;
            _newDriver.MiddleName = txtNewMiddleName.Text;
            _newDriver.PhoneNumber = txtNewPhoneNumber.Text;

            AddNewDriver();
        }

        private void BtnAddCancel_Click(object sender, RoutedEventArgs e)
        {
            ToggleAddForm();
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
                string fileName = $"drivers_report_{startDate:yyyy-MM-dd}_{endDate:yyyy-MM-dd}.{fileExtension}";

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

                    // Формируем отчет по водителям
                    if (format == "pdf")
                    {
                        resultPath = await reportService.GenerateDriversPdfReportAsync(startDate, endDate, saveFileDialog.FileName);
                    }
                    else
                    {
                        resultPath = await reportService.GenerateDriversExcelReportAsync(startDate, endDate, saveFileDialog.FileName);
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
}