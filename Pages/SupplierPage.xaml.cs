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
    /// Логика взаимодействия для SupplierPage.xaml
    /// </summary>
    public partial class SupplierPage : Page
    {
        // Состояние данных
        private int _supplierId = 0; // Текущий ID поставщика
        private Supplier? _currentSupplier; // Текущий поставщик
        private bool _showAddForm = false; // Показывать ли форму добавления
        private List<Supplier> _suppliers = new List<Supplier>(); // Список всех поставщиков
        private Supplier _newSupplier = new Supplier(); // Новый поставщик для добавления

        private readonly HttpClient _httpClient;
        private const string BaseUrl = "http://localhost:5000/api";

        public SupplierPage()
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
            await FetchAllSuppliersAsync();
            
            // Устанавливаем первого поставщика как текущего, если есть данные
            if (_suppliers.Count > 0)
            {
                _supplierId = _suppliers[0].Id;
                _currentSupplier = _suppliers[0];
            }
            
            DisplayCurrentSupplier();
        }

        // Вспомогательный метод для отладки JSON ответов
        private void LogJsonResponse(string endpoint, string json)
        {
            System.Diagnostics.Debug.WriteLine($"API Response from {endpoint}:");
            System.Diagnostics.Debug.WriteLine(json);
        }

        // Загрузка всех поставщиков
        private async Task FetchAllSuppliersAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync($"{BaseUrl}/suppliers");
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    LogJsonResponse("/suppliers", json);

                    // API возвращает массив поставщиков напрямую
                    _suppliers = JsonConvert.DeserializeObject<List<Supplier>>(json) ?? new List<Supplier>();

                    // Находим текущего поставщика по ID
                    _currentSupplier = _suppliers.FirstOrDefault(s => s.Id == _supplierId);
                }
                else
                {
                    _suppliers = new List<Supplier>();
                    _currentSupplier = null;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки поставщиков: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                _suppliers = new List<Supplier>();
                _currentSupplier = null;
            }
        }

        // Загрузка данных конкретного поставщика по ID
        private async Task FetchSupplierDataAsync(int id)
        {
            try
            {
                var response = await _httpClient.GetAsync($"{BaseUrl}/suppliers/{id}");
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    LogJsonResponse($"/suppliers/{id}", json);

                    // API возвращает объект поставщика напрямую
                    _currentSupplier = JsonConvert.DeserializeObject<Supplier>(json);
                    _supplierId = _currentSupplier?.Id ?? id;
                    DisplayCurrentSupplier();
                }
                else
                {
                    _currentSupplier = null;
                    DisplayCurrentSupplier();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки поставщика: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                _currentSupplier = null;
                DisplayCurrentSupplier();
            }
        }

        // Отображение текущего поставщика
        private void DisplayCurrentSupplier()
        {
            if (_currentSupplier != null)
            {
                txtSupplierId.Text = _currentSupplier.Id.ToString();
                txtSupplierName.Text = _currentSupplier.SupplierName;
                txtSupplierAddress.Text = _currentSupplier.SupplierAddress;
                txtSupplierPhoneNumber.Text = _currentSupplier.SupplierPhoneNumber;
            }
            else
            {
                txtSupplierId.Text = "";
                txtSupplierName.Text = "";
                txtSupplierAddress.Text = "";
                txtSupplierPhoneNumber.Text = "";
            }
        }

        // Обновление поставщика
        private async void UpdateSupplier()
        {
            if (_currentSupplier == null) return;

            try
            {
                // Создаем объект только с полями для обновления (без Id)
                var updateData = new
                {
                    supplier_name = _currentSupplier.SupplierName,
                    supplier_address = _currentSupplier.SupplierAddress,
                    supplier_phone_number = _currentSupplier.SupplierPhoneNumber
                };

                var json = JsonConvert.SerializeObject(updateData);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PutAsync($"{BaseUrl}/suppliers/{_currentSupplier.Id}", content);
                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Данные обновлены!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

                    // Обновляем поставщика в локальном списке
                    var index = _suppliers.FindIndex(s => s.Id == _currentSupplier.Id);
                    if (index >= 0)
                    {
                        _suppliers[index] = _currentSupplier;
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

        // Удаление поставщика
        private async void DeleteSupplier()
        {
            if (_currentSupplier == null) return;

            var result = MessageBox.Show("Вы уверены, что хотите удалить этого поставщика?",
                "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    var response = await _httpClient.DeleteAsync($"{BaseUrl}/suppliers/{_currentSupplier.Id}");
                    if (response.IsSuccessStatusCode)
                    {
                        MessageBox.Show("Поставщик удалён!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

                        // Удаляем поставщика из локального списка
                        _suppliers.RemoveAll(s => s.Id == _currentSupplier.Id);

                        // Переходим к следующему поставщику
                        GoToNext();

                        // Если это был последний поставщик, переходим к предыдущему
                        if (_currentSupplier == null && _suppliers.Count > 0)
                        {
                            _supplierId = _suppliers.Last().Id;
                            _currentSupplier = _suppliers.Last();
                            DisplayCurrentSupplier();
                        }
                    }
                    else
                    {
                        MessageBox.Show("Не удалось удалить поставщика", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка удаления: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        // Переход к следующему поставщику
        private void GoToNext()
        {
            var currentIndex = _suppliers.FindIndex(s => s.Id == _supplierId);
            if (currentIndex >= 0 && currentIndex < _suppliers.Count - 1)
            {
                _supplierId = _suppliers[currentIndex + 1].Id;
                _currentSupplier = _suppliers[currentIndex + 1];
                DisplayCurrentSupplier();
            }
        }

        // Переход к предыдущему поставщику
        private void GoToPrevious()
        {
            var currentIndex = _suppliers.FindIndex(s => s.Id == _supplierId);
            if (currentIndex > 0)
            {
                _supplierId = _suppliers[currentIndex - 1].Id;
                _currentSupplier = _suppliers[currentIndex - 1];
                DisplayCurrentSupplier();
            }
        }

        // Переключение формы добавления
        private void ToggleAddForm()
        {
            _showAddForm = !_showAddForm;
            grpAddForm.Visibility = _showAddForm ? Visibility.Visible : Visibility.Collapsed;

            if (_showAddForm)
            {
                PrepareNewSupplier();
            }
        }

        // Подготовка нового поставщика
        private async void PrepareNewSupplier()
        {
            try
            {
                var response = await _httpClient.GetAsync($"{BaseUrl}/count/suppliers");
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    var result = JsonConvert.DeserializeObject<CountResponse>(json);
                    var maxId = result?.MaxId ?? 0;

                    _newSupplier = new Supplier
                    {
                        Id = maxId,
                        SupplierName = "",
                        SupplierAddress = "",
                        SupplierPhoneNumber = ""
                    };

                    DisplayNewSupplier();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при получении количества записей: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Отображение формы нового поставщика
        private void DisplayNewSupplier()
        {
            txtNewSupplierId.Text = _newSupplier.Id.ToString();
            txtNewSupplierName.Text = _newSupplier.SupplierName;
            txtNewSupplierAddress.Text = _newSupplier.SupplierAddress;
            txtNewSupplierPhoneNumber.Text = _newSupplier.SupplierPhoneNumber;
        }

        // Добавление нового поставщика
        private async void AddNewSupplier()
        {
            try
            {
                var json = JsonConvert.SerializeObject(_newSupplier);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync($"{BaseUrl}/suppliers", content);
                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Поставщик добавлен!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

                    // Добавляем нового поставщика в локальный список
                    _suppliers.Add(_newSupplier);

                    // Переходим к новому поставщику
                    _supplierId = _newSupplier.Id;
                    _currentSupplier = _newSupplier;
                    DisplayCurrentSupplier();

                    _showAddForm = false;
                    grpAddForm.Visibility = Visibility.Collapsed;
                }
                else
                {
                    MessageBox.Show("Не удалось добавить поставщика", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при добавлении поставщика: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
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
            // Обновляем данные текущего поставщика из полей ввода
            if (_currentSupplier != null)
            {
                _currentSupplier.SupplierName = txtSupplierName.Text;
                _currentSupplier.SupplierAddress = txtSupplierAddress.Text;
                _currentSupplier.SupplierPhoneNumber = txtSupplierPhoneNumber.Text;
            }
            UpdateSupplier();
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            DeleteSupplier();
        }

        private void BtnAddSave_Click(object sender, RoutedEventArgs e)
        {
            // Обновляем данные нового поставщика из полей ввода
            _newSupplier.SupplierName = txtNewSupplierName.Text;
            _newSupplier.SupplierAddress = txtNewSupplierAddress.Text;
            _newSupplier.SupplierPhoneNumber = txtNewSupplierPhoneNumber.Text;

            AddNewSupplier();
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
                string fileName = $"suppliers_report_{startDate:yyyy-MM-dd}_{endDate:yyyy-MM-dd}.{fileExtension}";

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

                    // Формируем отчет по поставщикам
                    if (format == "pdf")
                    {
                        resultPath = await reportService.GenerateSuppliersPdfReportAsync(startDate, endDate, saveFileDialog.FileName);
                    }
                    else
                    {
                        resultPath = await reportService.GenerateSuppliersExcelReportAsync(startDate, endDate, saveFileDialog.FileName);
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