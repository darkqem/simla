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
    /// Логика взаимодействия для EmployeePage.xaml
    /// </summary>
    public partial class EmployeePage : Page
    {
        // Состояние данных
        private int _employeeId = 0; // Текущий ID сотрудника
        private Employee? _currentEmployee; // Текущий сотрудник
        private bool _showAddForm = false; // Показывать ли форму добавления
        private List<Employee> _employees = new List<Employee>(); // Список всех сотрудников
        private Employee _newEmployee = new Employee(); // Новый сотрудник для добавления

        private readonly HttpClient _httpClient;
        private const string BaseUrl = "http://localhost:5000/api";

        public EmployeePage()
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
            await FetchAllEmployeesAsync();
            
            // Устанавливаем первого сотрудника как текущего, если есть данные
            if (_employees.Count > 0)
            {
                _employeeId = _employees[0].Id;
                _currentEmployee = _employees[0];
            }
            
            DisplayCurrentEmployee();
        }

        // Вспомогательный метод для отладки JSON ответов
        private void LogJsonResponse(string endpoint, string json)
        {
            System.Diagnostics.Debug.WriteLine($"API Response from {endpoint}:");
            System.Diagnostics.Debug.WriteLine(json);
        }

        // Загрузка всех сотрудников
        private async Task FetchAllEmployeesAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync($"{BaseUrl}/employees");
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    LogJsonResponse("/employees", json);

                    // API возвращает массив сотрудников напрямую
                    _employees = JsonConvert.DeserializeObject<List<Employee>>(json) ?? new List<Employee>();

                    // Находим текущего сотрудника по ID
                    _currentEmployee = _employees.FirstOrDefault(e => e.Id == _employeeId);
                }
                else
                {
                    _employees = new List<Employee>();
                    _currentEmployee = null;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки сотрудников: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                _employees = new List<Employee>();
                _currentEmployee = null;
            }
        }

        // Загрузка данных конкретного сотрудника по ID
        private async Task FetchEmployeeDataAsync(int id)
        {
            try
            {
                var response = await _httpClient.GetAsync($"{BaseUrl}/employees/{id}");
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    LogJsonResponse($"/employees/{id}", json);

                    // API возвращает объект сотрудника напрямую
                    _currentEmployee = JsonConvert.DeserializeObject<Employee>(json);
                    _employeeId = _currentEmployee?.Id ?? id;
                    DisplayCurrentEmployee();
                }
                else
                {
                    _currentEmployee = null;
                    DisplayCurrentEmployee();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки сотрудника: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                _currentEmployee = null;
                DisplayCurrentEmployee();
            }
        }

        // Отображение текущего сотрудника
        private void DisplayCurrentEmployee()
        {
            if (_currentEmployee != null)
            {
                txtEmployeeId.Text = _currentEmployee.Id.ToString();
                txtLastName.Text = _currentEmployee.LastName;
                txtFirstName.Text = _currentEmployee.FirstName;
                txtMiddleName.Text = _currentEmployee.MiddleName;
                dpBirthDate.SelectedDate = _currentEmployee.BirthDate;
                txtPhoneNumber.Text = _currentEmployee.PhoneNumber;
                dpStartDate.SelectedDate = _currentEmployee.StartDate;
                txtPosition.Text = _currentEmployee.Position;
            }
            else
            {
                txtEmployeeId.Text = "";
                txtLastName.Text = "";
                txtFirstName.Text = "";
                txtMiddleName.Text = "";
                dpBirthDate.SelectedDate = null;
                txtPhoneNumber.Text = "";
                dpStartDate.SelectedDate = null;
                txtPosition.Text = "";
            }
        }

        // Обновление сотрудника
        private async void UpdateEmployee()
        {
            if (_currentEmployee == null) return;

            try
            {
                // Создаем объект только с полями для обновления (без Id)
                var updateData = new
                {
                    last_name = _currentEmployee.LastName,
                    first_name = _currentEmployee.FirstName,
                    middle_name = _currentEmployee.MiddleName,
                    birth_date = _currentEmployee.BirthDate,
                    phone_number = _currentEmployee.PhoneNumber,
                    start_date = _currentEmployee.StartDate,
                    position = _currentEmployee.Position,
                    company_id = _currentEmployee.CompanyId
                };

                var json = JsonConvert.SerializeObject(updateData);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PutAsync($"{BaseUrl}/employees/{_currentEmployee.Id}", content);
                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Данные обновлены!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

                    // Обновляем сотрудника в локальном списке
                    var index = _employees.FindIndex(e => e.Id == _currentEmployee.Id);
                    if (index >= 0)
                    {
                        _employees[index] = _currentEmployee;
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

        // Удаление сотрудника
        private async void DeleteEmployee()
        {
            if (_currentEmployee == null) return;

            var result = MessageBox.Show("Вы уверены, что хотите удалить этого сотрудника?",
                "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    var response = await _httpClient.DeleteAsync($"{BaseUrl}/employees/{_currentEmployee.Id}");
                    if (response.IsSuccessStatusCode)
                    {
                        MessageBox.Show("Сотрудник удалён!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

                        // Удаляем сотрудника из локального списка
                        _employees.RemoveAll(e => e.Id == _currentEmployee.Id);

                        // Переходим к следующему сотруднику
                        GoToNext();

                        // Если это был последний сотрудник, переходим к предыдущему
                        if (_currentEmployee == null && _employees.Count > 0)
                        {
                            _employeeId = _employees.Last().Id;
                            _currentEmployee = _employees.Last();
                            DisplayCurrentEmployee();
                        }
                    }
                    else
                    {
                        MessageBox.Show("Не удалось удалить сотрудника", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка удаления: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        // Переход к следующему сотруднику
        private void GoToNext()
        {
            var currentIndex = _employees.FindIndex(e => e.Id == _employeeId);
            if (currentIndex >= 0 && currentIndex < _employees.Count - 1)
            {
                _employeeId = _employees[currentIndex + 1].Id;
                _currentEmployee = _employees[currentIndex + 1];
                DisplayCurrentEmployee();
            }
        }

        // Переход к предыдущему сотруднику
        private void GoToPrevious()
        {
            var currentIndex = _employees.FindIndex(e => e.Id == _employeeId);
            if (currentIndex > 0)
            {
                _employeeId = _employees[currentIndex - 1].Id;
                _currentEmployee = _employees[currentIndex - 1];
                DisplayCurrentEmployee();
            }
        }

        // Переключение формы добавления
        private void ToggleAddForm()
        {
            _showAddForm = !_showAddForm;
            grpAddForm.Visibility = _showAddForm ? Visibility.Visible : Visibility.Collapsed;

            if (_showAddForm)
            {
                PrepareNewEmployee();
            }
        }

        // Подготовка нового сотрудника
        private async void PrepareNewEmployee()
        {
            try
            {
                var response = await _httpClient.GetAsync($"{BaseUrl}/count/employees");
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    var result = JsonConvert.DeserializeObject<CountResponse>(json);
                    var maxId = result?.MaxId ?? 0;

                    _newEmployee = new Employee
                    {
                        Id = maxId,
                        LastName = "",
                        FirstName = "",
                        MiddleName = "",
                        BirthDate = DateTime.Now,
                        PhoneNumber = "",
                        StartDate = DateTime.Now,
                        Position = "",
                        CompanyId = null
                    };

                    DisplayNewEmployee();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при получении количества записей: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Отображение формы нового сотрудника
        private void DisplayNewEmployee()
        {
            txtNewEmployeeId.Text = _newEmployee.Id.ToString();
            txtNewLastName.Text = _newEmployee.LastName;
            txtNewFirstName.Text = _newEmployee.FirstName;
            txtNewMiddleName.Text = _newEmployee.MiddleName;
            dpNewBirthDate.SelectedDate = _newEmployee.BirthDate;
            txtNewPhoneNumber.Text = _newEmployee.PhoneNumber;
            dpNewStartDate.SelectedDate = _newEmployee.StartDate;
            txtNewPosition.Text = _newEmployee.Position;
        }

        // Добавление нового сотрудника
        private async void AddNewEmployee()
        {
            try
            {
                var json = JsonConvert.SerializeObject(_newEmployee);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync($"{BaseUrl}/employees", content);
                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Сотрудник добавлен!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

                    // Добавляем нового сотрудника в локальный список
                    _employees.Add(_newEmployee);

                    // Переходим к новому сотруднику
                    _employeeId = _newEmployee.Id;
                    _currentEmployee = _newEmployee;
                    DisplayCurrentEmployee();

                    _showAddForm = false;
                    grpAddForm.Visibility = Visibility.Collapsed;
                }
                else
                {
                    MessageBox.Show("Не удалось добавить сотрудника", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при добавлении сотрудника: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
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
            // Обновляем данные текущего сотрудника из полей ввода
            if (_currentEmployee != null)
            {
                _currentEmployee.LastName = txtLastName.Text;
                _currentEmployee.FirstName = txtFirstName.Text;
                _currentEmployee.MiddleName = txtMiddleName.Text;
                _currentEmployee.BirthDate = dpBirthDate.SelectedDate ?? DateTime.Now;
                _currentEmployee.PhoneNumber = txtPhoneNumber.Text;
                _currentEmployee.StartDate = dpStartDate.SelectedDate ?? DateTime.Now;
                _currentEmployee.Position = txtPosition.Text;
            }
            UpdateEmployee();
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            DeleteEmployee();
        }

        private void BtnAddSave_Click(object sender, RoutedEventArgs e)
        {
            // Обновляем данные нового сотрудника из полей ввода
            _newEmployee.LastName = txtNewLastName.Text;
            _newEmployee.FirstName = txtNewFirstName.Text;
            _newEmployee.MiddleName = txtNewMiddleName.Text;
            _newEmployee.BirthDate = dpNewBirthDate.SelectedDate ?? DateTime.Now;
            _newEmployee.PhoneNumber = txtNewPhoneNumber.Text;
            _newEmployee.StartDate = dpNewStartDate.SelectedDate ?? DateTime.Now;
            _newEmployee.Position = txtNewPosition.Text;

            AddNewEmployee();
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
                string fileName = $"employees_report_{startDate:yyyy-MM-dd}_{endDate:yyyy-MM-dd}.{fileExtension}";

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

                    // Формируем отчет по сотрудникам
                    if (format == "pdf")
                    {
                        resultPath = await reportService.GenerateEmployeesPdfReportAsync(startDate, endDate, saveFileDialog.FileName);
                    }
                    else
                    {
                        resultPath = await reportService.GenerateEmployeesExcelReportAsync(startDate, endDate, saveFileDialog.FileName);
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