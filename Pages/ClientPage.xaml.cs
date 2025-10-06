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
    /// Логика взаимодействия для ClientPage.xaml
    /// </summary>
    public partial class ClientPage : Page
    {
        // Состояние данных
        private int _clientId = 0; // Текущий ID клиента
        private Client? _currentClient; // Текущий клиент
        private bool _showAddForm = false; // Показывать ли форму добавления
        private List<Client> _clients = new List<Client>(); // Список всех клиентов
        private Client _newClient = new Client(); // Новый клиент для добавления

        private readonly HttpClient _httpClient;
        private const string BaseUrl = "http://localhost:5000/api";

        public ClientPage()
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
            await FetchAllClientsAsync();
            
            // Устанавливаем первого клиента как текущего, если есть данные
            if (_clients.Count > 0)
            {
                _clientId = _clients[0].Id;
                _currentClient = _clients[0];
            }
            
            DisplayCurrentClient();
        }

        // Вспомогательный метод для отладки JSON ответов
        private void LogJsonResponse(string endpoint, string json)
        {
            System.Diagnostics.Debug.WriteLine($"API Response from {endpoint}:");
            System.Diagnostics.Debug.WriteLine(json);
        }

        // Загрузка всех клиентов
        private async Task FetchAllClientsAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync($"{BaseUrl}/clients");
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    LogJsonResponse("/clients", json);

                    // API возвращает массив клиентов напрямую
                    _clients = JsonConvert.DeserializeObject<List<Client>>(json) ?? new List<Client>();

                    // Находим текущего клиента по ID
                    _currentClient = _clients.FirstOrDefault(c => c.Id == _clientId);
                }
                else
                {
                    _clients = new List<Client>();
                    _currentClient = null;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки клиентов: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                _clients = new List<Client>();
                _currentClient = null;
            }
        }

        // Загрузка данных конкретного клиента по ID
        private async Task FetchClientDataAsync(int id)
        {
            try
            {
                var response = await _httpClient.GetAsync($"{BaseUrl}/clients/{id}");
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    LogJsonResponse($"/clients/{id}", json);

                    // API возвращает объект клиента напрямую
                    _currentClient = JsonConvert.DeserializeObject<Client>(json);
                    _clientId = _currentClient?.Id ?? id;
                    DisplayCurrentClient();
                }
                else
                {
                    _currentClient = null;
                    DisplayCurrentClient();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки клиента: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                _currentClient = null;
                DisplayCurrentClient();
            }
        }

        // Отображение текущего клиента
        private void DisplayCurrentClient()
        {
            if (_currentClient != null)
            {
                txtClientId.Text = _currentClient.Id.ToString();
                txtFullName.Text = _currentClient.FullName;
                txtPhoneNumber.Text = _currentClient.PhoneNumber;
            }
            else
            {
                txtClientId.Text = "";
                txtFullName.Text = "";
                txtPhoneNumber.Text = "";
            }
        }

        // Обновление клиента
        private async void UpdateClient()
        {
            if (_currentClient == null) return;

            try
            {
                // Создаем объект только с полями для обновления (без Id)
                var updateData = new
                {
                    full_name = _currentClient.FullName,
                    phone_number = _currentClient.PhoneNumber
                };

                var json = JsonConvert.SerializeObject(updateData);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PutAsync($"{BaseUrl}/clients/{_currentClient.Id}", content);
                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Данные обновлены!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

                    // Обновляем клиента в локальном списке
                    var index = _clients.FindIndex(c => c.Id == _currentClient.Id);
                    if (index >= 0)
                    {
                        _clients[index] = _currentClient;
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

        // Удаление клиента
        private async void DeleteClient()
        {
            if (_currentClient == null) return;

            var result = MessageBox.Show("Вы уверены, что хотите удалить этого клиента?",
                "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    var response = await _httpClient.DeleteAsync($"{BaseUrl}/clients/{_currentClient.Id}");
                    if (response.IsSuccessStatusCode)
                    {
                        MessageBox.Show("Клиент удалён!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

                        // Удаляем клиента из локального списка
                        _clients.RemoveAll(c => c.Id == _currentClient.Id);

                        // Переходим к следующему клиенту
                        GoToNext();

                        // Если это был последний клиент, переходим к предыдущему
                        if (_currentClient == null && _clients.Count > 0)
                        {
                            _clientId = _clients.Last().Id;
                            _currentClient = _clients.Last();
                            DisplayCurrentClient();
                        }
                    }
                    else
                    {
                        MessageBox.Show("Не удалось удалить клиента", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка удаления: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        // Переход к следующему клиенту
        private void GoToNext()
        {
            var currentIndex = _clients.FindIndex(c => c.Id == _clientId);
            if (currentIndex >= 0 && currentIndex < _clients.Count - 1)
            {
                _clientId = _clients[currentIndex + 1].Id;
                _currentClient = _clients[currentIndex + 1];
                DisplayCurrentClient();
            }
        }

        // Переход к предыдущему клиенту
        private void GoToPrevious()
        {
            var currentIndex = _clients.FindIndex(c => c.Id == _clientId);
            if (currentIndex > 0)
            {
                _clientId = _clients[currentIndex - 1].Id;
                _currentClient = _clients[currentIndex - 1];
                DisplayCurrentClient();
            }
        }

        // Переключение формы добавления
        private void ToggleAddForm()
        {
            _showAddForm = !_showAddForm;
            grpAddForm.Visibility = _showAddForm ? Visibility.Visible : Visibility.Collapsed;

            if (_showAddForm)
            {
                PrepareNewClient();
            }
        }

        // Подготовка нового клиента
        private async void PrepareNewClient()
        {
            try
            {
                var response = await _httpClient.GetAsync($"{BaseUrl}/count/clients");
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    var result = JsonConvert.DeserializeObject<CountResponse>(json);
                    var maxId = result?.MaxId ?? 0;

                    _newClient = new Client
                    {
                        Id = maxId,
                        FullName = "",
                        PhoneNumber = ""
                    };

                    DisplayNewClient();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при получении количества записей: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Отображение формы нового клиента
        private void DisplayNewClient()
        {
            txtNewClientId.Text = _newClient.Id.ToString();
            txtNewFullName.Text = _newClient.FullName;
            txtNewPhoneNumber.Text = _newClient.PhoneNumber;
        }

        // Добавление нового клиента
        private async void AddNewClient()
        {
            try
            {
                var json = JsonConvert.SerializeObject(_newClient);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync($"{BaseUrl}/clients", content);
                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Клиент добавлен!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

                    // Добавляем нового клиента в локальный список
                    _clients.Add(_newClient);

                    // Переходим к новому клиенту
                    _clientId = _newClient.Id;
                    _currentClient = _newClient;
                    DisplayCurrentClient();

                    _showAddForm = false;
                    grpAddForm.Visibility = Visibility.Collapsed;
                }
                else
                {
                    MessageBox.Show("Не удалось добавить клиента", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при добавлении клиента: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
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
            // Обновляем данные текущего клиента из полей ввода
            if (_currentClient != null)
            {
                _currentClient.FullName = txtFullName.Text;
                _currentClient.PhoneNumber = txtPhoneNumber.Text;
            }
            UpdateClient();
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            DeleteClient();
        }

        private void BtnAddSave_Click(object sender, RoutedEventArgs e)
        {
            // Обновляем данные нового клиента из полей ввода
            _newClient.FullName = txtNewFullName.Text;
            _newClient.PhoneNumber = txtNewPhoneNumber.Text;

            AddNewClient();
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
                string fileName = $"clients_report_{startDate:yyyy-MM-dd}_{endDate:yyyy-MM-dd}.{fileExtension}";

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

                    // Формируем отчет по клиентам
                    if (format == "pdf")
                    {
                        resultPath = await reportService.GenerateClientsPdfReportAsync(startDate, endDate, saveFileDialog.FileName);
                    }
                    else
                    {
                        resultPath = await reportService.GenerateClientsExcelReportAsync(startDate, endDate, saveFileDialog.FileName);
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