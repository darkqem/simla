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
    /// Логика взаимодействия для PassengerPage.xaml
    /// </summary>
    public partial class PassengerPage : Page
    {
        // Состояние данных
        private int _passengerId = 0; // Текущий ID пассажира
        private Passenger? _currentPassenger; // Текущий пассажир
        private bool _showAddForm = false; // Показывать ли форму добавления
        private List<Passenger> _passengers = new List<Passenger>(); // Список всех пассажиров
        private Passenger _newPassenger = new Passenger(); // Новый пассажир для добавления

        private readonly HttpClient _httpClient;
        private const string BaseUrl = "http://localhost:5000/api";

        public PassengerPage()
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
            await FetchAllPassengersAsync();
            
            // Устанавливаем первого пассажира как текущего, если есть данные
            if (_passengers.Count > 0)
            {
                _passengerId = _passengers[0].Id;
                _currentPassenger = _passengers[0];
            }
            
            DisplayCurrentPassenger();
        }

        // Вспомогательный метод для отладки JSON ответов
        private void LogJsonResponse(string endpoint, string json)
        {
            System.Diagnostics.Debug.WriteLine($"API Response from {endpoint}:");
            System.Diagnostics.Debug.WriteLine(json);
        }

        // Загрузка всех пассажиров
        private async Task FetchAllPassengersAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync($"{BaseUrl}/passengers");
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    LogJsonResponse("/passengers", json);

                    // API возвращает массив пассажиров напрямую
                    _passengers = JsonConvert.DeserializeObject<List<Passenger>>(json) ?? new List<Passenger>();

                    // Находим текущего пассажира по ID
                    _currentPassenger = _passengers.FirstOrDefault(p => p.Id == _passengerId);
                }
                else
                {
                    _passengers = new List<Passenger>();
                    _currentPassenger = null;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки пассажиров: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                _passengers = new List<Passenger>();
                _currentPassenger = null;
            }
        }

        // Загрузка данных конкретного пассажира по ID
        private async Task FetchPassengerDataAsync(int id)
        {
            try
            {
                var response = await _httpClient.GetAsync($"{BaseUrl}/passengers/{id}");
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    LogJsonResponse($"/passengers/{id}", json);

                    // API возвращает объект пассажира напрямую
                    _currentPassenger = JsonConvert.DeserializeObject<Passenger>(json);
                    _passengerId = _currentPassenger?.Id ?? id;
                    DisplayCurrentPassenger();
                }
                else
                {
                    _currentPassenger = null;
                    DisplayCurrentPassenger();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки пассажира: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                _currentPassenger = null;
                DisplayCurrentPassenger();
            }
        }

        // Отображение текущего пассажира
        private void DisplayCurrentPassenger()
        {
            if (_currentPassenger != null)
            {
                txtPassengerId.Text = _currentPassenger.Id.ToString();
                txtFullName.Text = _currentPassenger.FullName;
                txtPhoneNumber.Text = _currentPassenger.PhoneNumber;
            }
            else
            {
                txtPassengerId.Text = "";
                txtFullName.Text = "";
                txtPhoneNumber.Text = "";
            }
        }

        // Обновление пассажира
        private async void UpdatePassenger()
        {
            if (_currentPassenger == null) return;

            try
            {
                // Создаем объект только с полями для обновления (без Id)
                var updateData = new
                {
                    full_name = _currentPassenger.FullName,
                    phone_number = _currentPassenger.PhoneNumber
                };

                var json = JsonConvert.SerializeObject(updateData);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PutAsync($"{BaseUrl}/passengers/{_currentPassenger.Id}", content);
                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Данные обновлены!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

                    // Обновляем пассажира в локальном списке
                    var index = _passengers.FindIndex(p => p.Id == _currentPassenger.Id);
                    if (index >= 0)
                    {
                        _passengers[index] = _currentPassenger;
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

        // Удаление пассажира
        private async void DeletePassenger()
        {
            if (_currentPassenger == null) return;

            var result = MessageBox.Show("Вы уверены, что хотите удалить этого пассажира?",
                "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    var response = await _httpClient.DeleteAsync($"{BaseUrl}/passengers/{_currentPassenger.Id}");
                    if (response.IsSuccessStatusCode)
                    {
                        MessageBox.Show("Пассажир удалён!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

                        // Удаляем пассажира из локального списка
                        _passengers.RemoveAll(p => p.Id == _currentPassenger.Id);

                        // Переходим к следующему пассажиру
                        GoToNext();

                        // Если это был последний пассажир, переходим к предыдущему
                        if (_currentPassenger == null && _passengers.Count > 0)
                        {
                            _passengerId = _passengers.Last().Id;
                            _currentPassenger = _passengers.Last();
                            DisplayCurrentPassenger();
                        }
                    }
                    else
                    {
                        MessageBox.Show("Не удалось удалить пассажира", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка удаления: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        // Переход к следующему пассажиру
        private void GoToNext()
        {
            var currentIndex = _passengers.FindIndex(p => p.Id == _passengerId);
            if (currentIndex >= 0 && currentIndex < _passengers.Count - 1)
            {
                _passengerId = _passengers[currentIndex + 1].Id;
                _currentPassenger = _passengers[currentIndex + 1];
                DisplayCurrentPassenger();
            }
        }

        // Переход к предыдущему пассажиру
        private void GoToPrevious()
        {
            var currentIndex = _passengers.FindIndex(p => p.Id == _passengerId);
            if (currentIndex > 0)
            {
                _passengerId = _passengers[currentIndex - 1].Id;
                _currentPassenger = _passengers[currentIndex - 1];
                DisplayCurrentPassenger();
            }
        }

        // Переключение формы добавления
        private void ToggleAddForm()
        {
            _showAddForm = !_showAddForm;
            grpAddForm.Visibility = _showAddForm ? Visibility.Visible : Visibility.Collapsed;

            if (_showAddForm)
            {
                PrepareNewPassenger();
            }
        }

        // Подготовка нового пассажира
        private async void PrepareNewPassenger()
        {
            try
            {
                var response = await _httpClient.GetAsync($"{BaseUrl}/count/passengers");
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    var result = JsonConvert.DeserializeObject<CountResponse>(json);
                    var maxId = result?.MaxId ?? 0;

                    _newPassenger = new Passenger
                    {
                        Id = maxId,
                        FullName = "",
                        PhoneNumber = ""
                    };

                    DisplayNewPassenger();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при получении количества записей: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Отображение формы нового пассажира
        private void DisplayNewPassenger()
        {
            txtNewPassengerId.Text = _newPassenger.Id.ToString();
            txtNewFullName.Text = _newPassenger.FullName;
            txtNewPhoneNumber.Text = _newPassenger.PhoneNumber;
        }

        // Добавление нового пассажира
        private async void AddNewPassenger()
        {
            try
            {
                var json = JsonConvert.SerializeObject(_newPassenger);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync($"{BaseUrl}/passengers", content);
                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Пассажир добавлен!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

                    // Добавляем нового пассажира в локальный список
                    _passengers.Add(_newPassenger);

                    // Переходим к новому пассажиру
                    _passengerId = _newPassenger.Id;
                    _currentPassenger = _newPassenger;
                    DisplayCurrentPassenger();

                    _showAddForm = false;
                    grpAddForm.Visibility = Visibility.Collapsed;
                }
                else
                {
                    MessageBox.Show("Не удалось добавить пассажира", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при добавлении пассажира: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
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
            // Обновляем данные текущего пассажира из полей ввода
            if (_currentPassenger != null)
            {
                _currentPassenger.FullName = txtFullName.Text;
                _currentPassenger.PhoneNumber = txtPhoneNumber.Text;
            }
            UpdatePassenger();
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            DeletePassenger();
        }

        private void BtnAddSave_Click(object sender, RoutedEventArgs e)
        {
            // Обновляем данные нового пассажира из полей ввода
            _newPassenger.FullName = txtNewFullName.Text;
            _newPassenger.PhoneNumber = txtNewPhoneNumber.Text;

            AddNewPassenger();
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
                string fileName = $"passengers_report_{startDate:yyyy-MM-dd}_{endDate:yyyy-MM-dd}.{fileExtension}";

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

                    // Формируем отчет по пассажирам
                    if (format == "pdf")
                    {
                        resultPath = await reportService.GeneratePassengersPdfReportAsync(startDate, endDate, saveFileDialog.FileName);
                    }
                    else
                    {
                        resultPath = await reportService.GeneratePassengersExcelReportAsync(startDate, endDate, saveFileDialog.FileName);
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