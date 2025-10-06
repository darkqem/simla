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
    /// Логика взаимодействия для RepairPage.xaml
    /// </summary>
    public partial class RepairPage : Page
    {
        // Состояние данных
        private int _repairId = 0; // Текущий ID ремонта
        private Repair? _currentRepair; // Текущий ремонт
        private bool _showAddForm = false; // Показывать ли форму добавления
        private List<Repair> _repairs = new List<Repair>(); // Список всех ремонтов
        private Repair _newRepair = new Repair(); // Новый ремонт для добавления
        private List<Client> _allClients = new List<Client>(); // Список всех клиентов
        private List<Employee> _allMechanics = new List<Employee>(); // Список всех механиков
        private List<Request> _allRequests = new List<Request>(); // Список всех заявок

        private readonly HttpClient _httpClient;
        private const string BaseUrl = "http://localhost:5000/api";

        public RepairPage()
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
            await FetchAllRepairsAsync();
            await FetchAllClientsAsync();
            await FetchAllMechanicsAsync();
            await FetchAllRequestsAsync();
            
            // Устанавливаем первый ремонт как текущий, если есть данные
            if (_repairs.Count > 0)
            {
                _repairId = _repairs[0].Id;
                _currentRepair = _repairs[0];
            }

            DisplayCurrentRepair();
        }

        // Вспомогательный метод для отладки JSON ответов
        private void LogJsonResponse(string endpoint, string json)
        {
            System.Diagnostics.Debug.WriteLine($"API Response from {endpoint}:");
            System.Diagnostics.Debug.WriteLine(json);
        }

        // Загрузка всех ремонтов
        private async Task FetchAllRepairsAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync($"{BaseUrl}/repairs");
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    LogJsonResponse("/repairs", json);

                    // API возвращает массив ремонтов напрямую
                    _repairs = JsonConvert.DeserializeObject<List<Repair>>(json) ?? new List<Repair>();

                    // Находим текущий ремонт по ID
                    _currentRepair = _repairs.FirstOrDefault(r => r.Id == _repairId);
                }
                else
                {
                    _repairs = new List<Repair>();
                    _currentRepair = null;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки ремонтов: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                _repairs = new List<Repair>();
                _currentRepair = null;
            }
        }

        // Загрузка данных конкретного ремонта по ID
        private async Task FetchRepairDataAsync(int id)
        {
            try
            {
                var response = await _httpClient.GetAsync($"{BaseUrl}/repairs/{id}");
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    LogJsonResponse($"/repairs/{id}", json);

                    // API возвращает объект ремонта напрямую
                    _currentRepair = JsonConvert.DeserializeObject<Repair>(json);
                    _repairId = _currentRepair?.Id ?? id;
                    DisplayCurrentRepair();
                }
                else
                {
                    _currentRepair = null;
                    DisplayCurrentRepair();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки ремонта: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                _currentRepair = null;
                DisplayCurrentRepair();
            }
        }

        // Отображение текущего ремонта
        private void DisplayCurrentRepair()
        {
            if (_currentRepair != null)
            {
                // Основная информация о ремонте
                txtRepairId.Text = _currentRepair.Id.ToString();
                txtRequestId.Text = _currentRepair.RequestId.ToString();
                txtMechanicId.Text = _currentRepair.MechanicId.ToString();
                txtWorkDescription.Text = _currentRepair.WorkDescription ?? "";
                txtRepairCost.Text = _currentRepair.RepairCost;
                dpStartDate.SelectedDate = _currentRepair.StartDate;
                dpEndDate.SelectedDate = _currentRepair.EndDate;

                // Информация о заявке
                txtFaultDescription.Text = _currentRepair.FaultDescription ?? "";
                dpRequestCreationDate.SelectedDate = _currentRepair.RequestCreationDate;
                
                // Устанавливаем статус заявки в ComboBox
                if (_currentRepair.RequestStatus == "Оплачена")
                {
                    cmbRequestStatus.SelectedIndex = 1; // "Оплачена"
                }
                else
                {
                    cmbRequestStatus.SelectedIndex = 0; // "Не оплачена"
                }
                
                txtCarNumber.Text = _currentRepair.CarNumber;
                dpRepairPaymentDate.SelectedDate = _currentRepair.RepairPaymentDate;

                // Устанавливаем выбранного клиента
                if (_currentRepair.ClientId > 0)
                {
                    txtClientId.Text = _currentRepair.ClientId.ToString();
                    cmbClient.SelectedValue = _currentRepair.ClientId;
                }

                // Устанавливаем выбранного механика
                if (_currentRepair.MechanicId > 0)
                {
                    cmbMechanic.SelectedValue = _currentRepair.MechanicId;
                }
            }
            else
            {
                // Очищаем все поля
                txtRepairId.Text = "";
                txtRequestId.Text = "";
                txtClientId.Text = "";
                txtMechanicId.Text = "";
                txtWorkDescription.Text = "";
                txtRepairCost.Text = "";
                dpStartDate.SelectedDate = null;
                dpEndDate.SelectedDate = null;
                cmbClient.SelectedValue = null;
                cmbMechanic.SelectedValue = null;
                
                // Очищаем поля заявки
                txtFaultDescription.Text = "";
                dpRequestCreationDate.SelectedDate = null;
                // Статус заявки теперь обрабатывается в ComboBox
                txtCarNumber.Text = "";
                dpRepairPaymentDate.SelectedDate = null;
            }
        }

        // Обновление ремонта
        private async void UpdateRepair()
        {
            if (_currentRepair == null) return;

            try
            {
                // Создаем объект только с полями для обновления (без Id)
                var updateData = new
                {
                    request_id = _currentRepair.RequestId,
                    client_id = _currentRepair.ClientId,
                    mechanic_id = _currentRepair.MechanicId,
                    work_description = _currentRepair.WorkDescription,
                    repair_cost = _currentRepair.RepairCost,
                    start_date = _currentRepair.StartDate,
                    end_date = _currentRepair.EndDate
                };

                var json = JsonConvert.SerializeObject(updateData);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PutAsync($"{BaseUrl}/repairs/{_currentRepair.Id}", content);
                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Данные обновлены!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

                    // Обновляем ремонт в локальном списке
                    var index = _repairs.FindIndex(r => r.Id == _currentRepair.Id);
                    if (index >= 0)
                    {
                        _repairs[index] = _currentRepair;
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

        // Удаление ремонта
        private async void DeleteRepair()
        {
            if (_currentRepair == null) return;

            var result = MessageBox.Show("Вы уверены, что хотите удалить этот ремонт?",
                "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    var response = await _httpClient.DeleteAsync($"{BaseUrl}/repairs/{_currentRepair.Id}");
                    if (response.IsSuccessStatusCode)
                    {
                        MessageBox.Show("Ремонт удалён!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

                        // Удаляем ремонт из локального списка
                        _repairs.RemoveAll(r => r.Id == _currentRepair.Id);

                        // Переходим к следующему ремонту
                        GoToNext();

                        // Если это был последний ремонт, переходим к предыдущему
                        if (_currentRepair == null && _repairs.Count > 0)
                        {
                            _repairId = _repairs.Last().Id;
                            _currentRepair = _repairs.Last();
                            DisplayCurrentRepair();
                        }
                    }
                    else
                    {
                        MessageBox.Show("Не удалось удалить ремонт", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка удаления: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        // Переход к следующему ремонту
        private void GoToNext()
        {
            var currentIndex = _repairs.FindIndex(r => r.Id == _repairId);
            if (currentIndex >= 0 && currentIndex < _repairs.Count - 1)
            {
                _repairId = _repairs[currentIndex + 1].Id;
                _currentRepair = _repairs[currentIndex + 1];
                DisplayCurrentRepair();
            }
        }

        // Переход к предыдущему ремонту
        private void GoToPrevious()
        {
            var currentIndex = _repairs.FindIndex(r => r.Id == _repairId);
            if (currentIndex > 0)
            {
                _repairId = _repairs[currentIndex - 1].Id;
                _currentRepair = _repairs[currentIndex - 1];
                DisplayCurrentRepair();
            }
        }

        // Переключение формы добавления
        private void ToggleAddForm()
        {
            _showAddForm = !_showAddForm;
            grpAddForm.Visibility = _showAddForm ? Visibility.Visible : Visibility.Collapsed;

            if (_showAddForm)
            {
                PrepareNewRepair();
            }
        }

        // Подготовка нового ремонта
        private async void PrepareNewRepair()
        {
            try
            {
                var response = await _httpClient.GetAsync($"{BaseUrl}/count/repairs");
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    var result = JsonConvert.DeserializeObject<CountResponse>(json);
                    var maxId = result?.MaxId ?? 0;

                    // Если есть текущий ремонт, используем его данные как основу
                    if (_currentRepair != null)
                    {
                        _newRepair = new Repair
                        {
                            Id = maxId,
                            RequestId = _currentRepair.RequestId,
                            MechanicId = _currentRepair.MechanicId,
                            WorkDescription = _currentRepair.WorkDescription ?? "",
                            RepairCost = _currentRepair.RepairCost,
                            StartDate = _currentRepair.StartDate,
                            EndDate = _currentRepair.EndDate
                        };
                    }
                    else
                    {
                        _newRepair = new Repair
                        {
                            Id = maxId,
                            RequestId = 0,
                            MechanicId = 0,
                            WorkDescription = "",
                            RepairCost = "0.00",
                            StartDate = DateTime.Now,
                            EndDate = null
                        };
                    }

                    DisplayNewRepair();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при получении количества записей: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Отображение формы нового ремонта
        private void DisplayNewRepair()
        {
            txtNewRepairId.Text = _newRepair.Id.ToString();
            txtNewRequestId.Text = _newRepair.RequestId.ToString();
            txtNewMechanicId.Text = _newRepair.MechanicId.ToString();
            txtNewWorkDescription.Text = _newRepair.WorkDescription ?? "";
            txtNewRepairCost.Text = _newRepair.RepairCost;
            dpNewStartDate.SelectedDate = _newRepair.StartDate;
            dpNewEndDate.SelectedDate = _newRepair.EndDate;
        }

        // Добавление нового ремонта
        private async void AddNewRepair()
        {
            try
            {
                var json = JsonConvert.SerializeObject(_newRepair);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync($"{BaseUrl}/repairs", content);
                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Ремонт добавлен!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

                    // Добавляем новый ремонт в локальный список
                    _repairs.Add(_newRepair);

                    // Переходим к новому ремонту
                    _repairId = _newRepair.Id;
                    _currentRepair = _newRepair;
                    DisplayCurrentRepair();

                    _showAddForm = false;
                    grpAddForm.Visibility = Visibility.Collapsed;
                }
                else
                {
                    MessageBox.Show("Не удалось добавить ремонт", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при добавлении ремонта: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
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
            // Обновляем данные текущего ремонта из полей ввода
            if (_currentRepair != null)
            {
                if (int.TryParse(txtRequestId.Text, out int requestId))
                    _currentRepair.RequestId = requestId;
                if (int.TryParse(txtClientId.Text, out int clientId))
                    _currentRepair.ClientId = clientId;
                if (int.TryParse(txtMechanicId.Text, out int mechanicId))
                    _currentRepair.MechanicId = mechanicId;
                _currentRepair.WorkDescription = string.IsNullOrEmpty(txtWorkDescription.Text) ? null : txtWorkDescription.Text;
                _currentRepair.RepairCost = txtRepairCost.Text;
                _currentRepair.StartDate = dpStartDate.SelectedDate ?? DateTime.Now;
                _currentRepair.EndDate = dpEndDate.SelectedDate;
            }
            UpdateRepair();
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            DeleteRepair();
        }

        private void BtnAddSave_Click(object sender, RoutedEventArgs e)
        {
            // Обновляем данные нового ремонта из полей ввода
            if (int.TryParse(txtNewRequestId.Text, out int requestId))
                _newRepair.RequestId = requestId;
            if (int.TryParse(txtNewMechanicId.Text, out int mechanicId))
                _newRepair.MechanicId = mechanicId;
            _newRepair.WorkDescription = string.IsNullOrEmpty(txtNewWorkDescription.Text) ? null : txtNewWorkDescription.Text;
            _newRepair.RepairCost = txtNewRepairCost.Text;
            _newRepair.StartDate = dpNewStartDate.SelectedDate ?? DateTime.Now;
            _newRepair.EndDate = dpNewEndDate.SelectedDate;

            AddNewRepair();
        }

        private void BtnAddCancel_Click(object sender, RoutedEventArgs e)
        {
            ToggleAddForm();
        }

        // Обработчик кнопки формирования отчета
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
                string fileName = $"repairs_report_{startDate:yyyy-MM-dd}_{endDate:yyyy-MM-dd}.{fileExtension}";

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

                    // Формируем отчет по ремонтам
                    if (format == "pdf")
                    {
                        resultPath = await reportService.GenerateRepairsPdfReportAsync(startDate, endDate, saveFileDialog.FileName);
                    }
                    else
                    {
                        resultPath = await reportService.GenerateRepairsExcelReportAsync(startDate, endDate, saveFileDialog.FileName);
                    }

                    MessageBox.Show($"Отчет успешно сохранен: {resultPath}", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при формировании отчета: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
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
                    _allClients = JsonConvert.DeserializeObject<List<Client>>(json) ?? new List<Client>();
                    
                    // Заполняем ComboBox клиентов
                    cmbClient.ItemsSource = _allClients;
                    cmbClient.DisplayMemberPath = "FullName";
                    cmbClient.SelectedValuePath = "Id";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки клиентов: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Загрузка всех механиков (сотрудников)
        private async Task FetchAllMechanicsAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync($"{BaseUrl}/employees");
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    _allMechanics = JsonConvert.DeserializeObject<List<Employee>>(json) ?? new List<Employee>();
                    
                    // Заполняем ComboBox механиков
                    cmbMechanic.ItemsSource = _allMechanics;
                    cmbMechanic.DisplayMemberPath = "FullName";
                    cmbMechanic.SelectedValuePath = "Id";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки механиков: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Обработчик изменения ID клиента
        private void TxtClientId_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (int.TryParse(txtClientId.Text, out int clientId))
            {
                var client = _allClients.FirstOrDefault(c => c.Id == clientId);
                if (client != null)
                {
                    cmbClient.SelectedValue = clientId;
                }
            }
        }

        // Обработчик изменения ID механика
        private void TxtMechanicId_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (int.TryParse(txtMechanicId.Text, out int mechanicId))
            {
                var mechanic = _allMechanics.FirstOrDefault(m => m.Id == mechanicId);
                if (mechanic != null)
                {
                    cmbMechanic.SelectedValue = mechanicId;
                }
            }
        }

        // Обработчик изменения выбора клиента
        private void CmbClient_SelectionChanged(object sender, RoutedEventArgs e)
        {
            if (cmbClient.SelectedValue != null && int.TryParse(cmbClient.SelectedValue.ToString(), out int clientId))
            {
                txtClientId.Text = clientId.ToString();
            }
        }

        // Обработчик изменения выбора механика
        private void CmbMechanic_SelectionChanged(object sender, RoutedEventArgs e)
        {
            if (cmbMechanic.SelectedValue != null && int.TryParse(cmbMechanic.SelectedValue.ToString(), out int mechanicId))
            {
                txtMechanicId.Text = mechanicId.ToString();
            }
        }

        // Загрузка всех заявок
        private async Task FetchAllRequestsAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync($"{BaseUrl}/repairs/requests");
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    _allRequests = JsonConvert.DeserializeObject<List<Request>>(json) ?? new List<Request>();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки заявок: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Генерация акта о ремонте
        private async Task GenerateRepairAct(int repairId)
        {
            try
            {
                // Создаем имя файла для акта
                string fileName = $"Акт_о_ремонте_{repairId}_{DateTime.Now:yyyy-MM-dd_HH-mm-ss}.pdf";
                string filePath = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), fileName);

                // Создаем сервис отчетов
                var reportService = new Service.ReportService();
                
                // Генерируем акт о ремонте
                await reportService.GenerateRepairActAsync(repairId, filePath);
                
                // Показываем сообщение о сохранении
                MessageBox.Show($"Акт о ремонте сохранен: {filePath}", "Акт сгенерирован", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при генерации акта о ремонте: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Обработчик кнопки "Сгенерировать акт"
        private async void BtnGenerateAct_Click(object sender, RoutedEventArgs e)
        {
            if (_repairId > 0)
            {
                await GenerateRepairAct(_repairId);
            }
            else
            {
                MessageBox.Show("Выберите ремонт для генерации акта", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        // Обработчик изменения статуса заявки
        private void CmbRequestStatus_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cmbRequestStatus.SelectedItem != null && dpRepairPaymentDate != null)
            {
                var selectedStatus = ((ComboBoxItem)cmbRequestStatus.SelectedItem).Content.ToString();
                
                // Если статус "Оплачена", устанавливаем текущую дату
                if (selectedStatus == "Оплачена")
                {
                    dpRepairPaymentDate.SelectedDate = DateTime.Now;
                }
                else
                {
                    dpRepairPaymentDate.SelectedDate = null;
                }
            }
        }

        // Обработчик кнопки "Обновить статус заявки"
        private async void BtnUpdateRequestStatus_Click(object sender, RoutedEventArgs e)
        {
            if (_repairId <= 0)
            {
                MessageBox.Show("Выберите ремонт для обновления статуса заявки", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                var selectedStatus = ((ComboBoxItem)cmbRequestStatus.SelectedItem)?.Content?.ToString();
                if (string.IsNullOrEmpty(selectedStatus))
                {
                    MessageBox.Show("Выберите статус заявки", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Получаем ID заявки из текущего ремонта
                var repair = _repairs.FirstOrDefault(r => r.Id == _repairId);
                if (repair == null)
                {
                    MessageBox.Show("Ремонт не найден", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                // Обновляем статус заявки на сервере
                var updateData = new
                {
                    request_status = selectedStatus,
                    repair_payment_date = selectedStatus == "Оплачена" ? dpRepairPaymentDate.SelectedDate?.ToString("yyyy-MM-dd") : null
                };

                var json = JsonConvert.SerializeObject(updateData);
                var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");

                var response = await _httpClient.PutAsync($"{BaseUrl}/repairs/requests/{repair.RequestId}", content);

                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Статус заявки успешно обновлен", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                    
                    // Обновляем отображение
                    await FetchAllRepairsAsync();
                    DisplayCurrentRepair();
                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    MessageBox.Show($"Ошибка обновления статуса заявки: {errorContent}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при обновлении статуса заявки: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}