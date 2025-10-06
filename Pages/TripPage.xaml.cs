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
using System.IO;

namespace simla
{
    /// <summary>
    /// Логика взаимодействия для TripPage.xaml
    /// </summary>
    public partial class TripPage : Page
    {
        // Состояние данных
        private int _tripId = 0; // Текущий ID поездки
        private Trip? _currentTrip; // Текущая поездка
        private List<Trip> _trips = new List<Trip>(); // Список всех поездок
        private List<TripPassenger> _tripPassengers = new List<TripPassenger>(); // Пассажиры текущей поездки
        private List<Passenger> _allPassengers = new List<Passenger>(); // Все доступные пассажиры
        private List<Car> _allCars = new List<Car>(); // Все доступные автомобили
        private List<Driver> _allDrivers = new List<Driver>(); // Все доступные водители
        private List<Employee> _allEmployees = new List<Employee>(); // Все доступные сотрудники
        
        // Для формы добавления новой поездки
        private List<TripPassenger> _newTripPassengers = new List<TripPassenger>();
        private int? _selectedCarSeatsCount = null;

        private readonly HttpClient _httpClient;
        private const string BaseUrl = "http://localhost:5000/api";

        public TripPage()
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
            await FetchAllTripsAsync();
            await FetchAllPassengersAsync();
            await FetchAllCarsAsync();
            await FetchAllDriversAsync();
            await FetchAllEmployeesAsync();
            
            // Загружаем автомобили в ComboBox
            LoadCarsIntoComboBox();
            
            // Загружаем водителей в ComboBox
            LoadDriversIntoComboBox();
            
            // Загружаем сотрудников в ComboBox
            LoadEmployeesIntoComboBox();
            
            // Загружаем ComboBox для формы добавления
            LoadEmployeesIntoAddComboBox();
            LoadDriversIntoAddComboBox();
            LoadCarsIntoAddComboBox();
            LoadPassengersIntoAddComboBox();
            
            // Устанавливаем первую поездку как текущую, если есть данные
            if (_trips.Count > 0)
            {
                _tripId = _trips[0].Id;
                DisplayCurrentTrip();
                await LoadTripPassengers();
            }
        }

        // Загрузка всех поездок
        private async Task FetchAllTripsAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync($"{BaseUrl}/trips");
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    _trips = JsonConvert.DeserializeObject<List<Trip>>(json) ?? new List<Trip>();
                }
                else
                {
                    _trips = new List<Trip>();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки поездок: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                _trips = new List<Trip>();
            }
        }

        // Отображение текущей поездки
        private void DisplayCurrentTrip()
        {
            _currentTrip = _trips.FirstOrDefault(t => t.Id == _tripId);
            
            if (_currentTrip != null)
            {
                txtTripId.Text = _currentTrip.Id.ToString();
                cmbTripStatus.Text = _currentTrip.TripStatus;
                txtDeparturePoint.Text = _currentTrip.DeparturePoint;
                txtArrivalPoint.Text = _currentTrip.ArrivalPoint;
                dpStartDate.SelectedDate = _currentTrip.StartDateTime;
                dpEndDate.SelectedDate = _currentTrip.EndDateTime;
                txtTripCost.Text = _currentTrip.TripCost;
                
                // Отображаем ID и ФИО сотрудника в отдельных полях
                txtEmployeeId.Text = _currentTrip.EmployeeId.ToString();
                var employee = _allEmployees.FirstOrDefault(e => e.Id == _currentTrip.EmployeeId);
                if (employee != null)
                {
                    txtEmployeeName.Text = employee.FullName;
                    cmbEmployee.SelectedValue = _currentTrip.EmployeeId;
                }
                else
                {
                    txtEmployeeName.Text = "Сотрудник не найден";
                    cmbEmployee.SelectedValue = null;
                }
                
                // Отображаем ID и ФИО водителя в отдельных полях
                txtDriverId.Text = _currentTrip.DriverId.ToString();
                var driver = _allDrivers.FirstOrDefault(d => d.Id == _currentTrip.DriverId);
                if (driver != null)
                {
                    txtDriverName.Text = driver.FullName;
                    cmbDriver.SelectedValue = _currentTrip.DriverId;
                }
                else
                {
                    txtDriverName.Text = "Водитель не найден";
                    cmbDriver.SelectedValue = null;
                }
                
                txtCommission.Text = _currentTrip.Commission;
                dpCommissionDate.SelectedDate = _currentTrip.CommissionCollectionDate;
                
                // Загружаем автомобили для текущего водителя и устанавливаем выбранный автомобиль
                LoadCarsIntoComboBox(_currentTrip.DriverId);
                if (_currentTrip.CarId.HasValue)
                {
                    txtCarId.Text = _currentTrip.CarId.Value.ToString();
                    var car = _allCars.FirstOrDefault(c => c.Id == _currentTrip.CarId.Value);
                    if (car != null)
                    {
                        txtCarNumber.Text = car.CarNumber;
                        txtSeatsCount.Text = car.SeatsCount.ToString();
                        cmbCar.SelectedValue = _currentTrip.CarId.Value;
                    }
                    else
                    {
                        txtCarNumber.Text = "Автомобиль не найден";
                        txtSeatsCount.Text = "Автомобиль не найден";
                        cmbCar.SelectedValue = null;
                    }
                }
                else
                {
                    txtCarId.Text = "";
                    txtCarNumber.Text = "";
                    txtSeatsCount.Text = "";
                    cmbCar.SelectedValue = null;
                }
                
                // Обновляем информацию о пассажирах после загрузки поездки
                UpdatePassengerInfo();
            }
            else
            {
                txtTripId.Text = "";
                cmbTripStatus.Text = "";
                txtDeparturePoint.Text = "";
                txtArrivalPoint.Text = "";
                dpStartDate.SelectedDate = null;
                dpEndDate.SelectedDate = null;
                txtTripCost.Text = "";
                txtEmployeeId.Text = "";
                txtEmployeeName.Text = "";
                cmbEmployee.SelectedValue = null;
                txtDriverId.Text = "";
                txtDriverName.Text = "";
                cmbDriver.SelectedValue = null;
                txtCommission.Text = "";
                dpCommissionDate.SelectedDate = null;
                txtCarId.Text = "";
                txtCarNumber.Text = "";
                cmbCar.SelectedValue = null;
                txtSeatsCount.Text = "";
            }
        }

        // Создание новой поездки
        private async void CreateNewTrip()
        {
            try
            {
                var newTrip = new Trip
                {
                    TripStatus = cmbNewTripStatus.Text,
                    DeparturePoint = txtNewDeparturePoint.Text,
                    ArrivalPoint = txtNewArrivalPoint.Text,
                    StartDateTime = dpNewStartDate.SelectedDate ?? DateTime.Now,
                    EndDateTime = dpNewEndDate.SelectedDate ?? DateTime.Now,
                    TripCost = txtNewTripCost.Text,
                    Commission = txtNewCommission.Text,
                    CommissionCollectionDate = dpNewCommissionDate.SelectedDate ?? DateTime.Now
                };

                // Парсим ID сотрудника из ComboBox
                if (cmbNewEmployee.SelectedValue != null && int.TryParse(cmbNewEmployee.SelectedValue.ToString(), out int employeeId))
                    newTrip.EmployeeId = employeeId;

                // Парсим ID водителя из ComboBox
                if (cmbNewDriver.SelectedValue != null && int.TryParse(cmbNewDriver.SelectedValue.ToString(), out int driverId))
                    newTrip.DriverId = driverId;

                // Парсим ID автомобиля из ComboBox (может быть пустым)
                if (cmbNewCar.SelectedValue != null && int.TryParse(cmbNewCar.SelectedValue.ToString(), out int carId))
                    newTrip.CarId = carId;

                var json = JsonConvert.SerializeObject(newTrip);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync($"{BaseUrl}/trips", content);

                if (response.IsSuccessStatusCode)
                {
                    // Получаем ID созданной поездки
                    var responseContent = await response.Content.ReadAsStringAsync();
                    var createdTrip = JsonConvert.DeserializeObject<Trip>(responseContent);
                    
                    if (createdTrip != null)
                    {
                        // Создаем записи пассажиров для новой поездки
                        await CreateTripPassengers(createdTrip.Id);

                        // Генерируем акт о поездке
                        await GenerateTripAct(createdTrip.Id);

                        MessageBox.Show("Поездка успешно создана! Акт о поездке сгенерирован.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

                        // Обновляем список поездок
                        await FetchAllTripsAsync();

                        // Скрываем форму добавления
                        grpAddForm.Visibility = Visibility.Collapsed;

                        // Очищаем поля формы
                        ClearAddForm();

                        // Переходим к новой поездке
                        _tripId = createdTrip.Id;
                        DisplayCurrentTrip();
                        await LoadTripPassengers();
                    }
                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    MessageBox.Show($"Ошибка создания поездки: {response.StatusCode}\n{errorContent}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка создания поездки: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Удаление поездки
        private async void DeleteCurrentTrip()
        {
            if (_currentTrip == null)
            {
                MessageBox.Show("Нет выбранной поездки для удаления", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var result = MessageBox.Show($"Вы уверены, что хотите удалить поездку ID {_currentTrip.Id}?\n\nЭто действие нельзя отменить!", 
                "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    var response = await _httpClient.DeleteAsync($"{BaseUrl}/trips/{_currentTrip.Id}");

                    if (response.IsSuccessStatusCode)
                    {
                        MessageBox.Show("Поездка успешно удалена!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                        
                        // Обновляем список поездок
                        await FetchAllTripsAsync();
                        
                        // Переходим к следующей поездке или предыдущей
                        if (_trips.Count > 0)
                        {
                            var currentIndex = _trips.FindIndex(t => t.Id == _tripId);
                            if (currentIndex >= 0)
                            {
                                if (currentIndex < _trips.Count - 1)
                                {
                                    _tripId = _trips[currentIndex + 1].Id;
                                }
                                else if (currentIndex > 0)
                                {
                                    _tripId = _trips[currentIndex - 1].Id;
                                }
                                else
                                {
                                    _tripId = _trips[0].Id;
                                }
                            }
                            else
                            {
                                _tripId = _trips[0].Id;
                            }
                            
                            DisplayCurrentTrip();
                            await LoadTripPassengers();
                        }
                        else
                        {
                            // Нет поездок
                            _tripId = 0;
                            DisplayCurrentTrip();
                        }
                    }
                    else
                    {
                        var errorContent = await response.Content.ReadAsStringAsync();
                        MessageBox.Show($"Ошибка удаления поездки: {response.StatusCode}\n{errorContent}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка удаления поездки: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        // Создание записей пассажиров для новой поездки
        private async Task CreateTripPassengers(int tripId)
        {
            foreach (var tripPassenger in _newTripPassengers)
            {
                try
                {
                    var tripPassengerData = new
                    {
                        trip_id = tripId,
                        id = tripPassenger.PassengerId
                    };

                    var json = JsonConvert.SerializeObject(tripPassengerData);
                    var content = new StringContent(json, Encoding.UTF8, "application/json");

                    var response = await _httpClient.PostAsync($"{BaseUrl}/trip_passengers", content);

                    if (!response.IsSuccessStatusCode)
                    {
                        var errorContent = await response.Content.ReadAsStringAsync();
                        MessageBox.Show($"Ошибка добавления пассажира {tripPassenger.PassengerName}: {response.StatusCode}\n{errorContent}", 
                            "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка добавления пассажира {tripPassenger.PassengerName}: {ex.Message}", 
                        "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
        }

        // Очистка формы добавления
        private void ClearAddForm()
        {
            cmbNewTripStatus.Text = "";
            txtNewDeparturePoint.Text = "";
            txtNewArrivalPoint.Text = "";
            dpNewStartDate.SelectedDate = null;
            dpNewEndDate.SelectedDate = null;
            txtNewTripCost.Text = "";
            cmbNewEmployee.SelectedValue = null;
            cmbNewDriver.SelectedValue = null;
            txtNewCommission.Text = "";
            dpNewCommissionDate.SelectedDate = null;
            cmbNewCar.SelectedValue = null;
            txtNewSeatsCount.Text = "Мест: -";
            
            // Очищаем пассажиров
            _newTripPassengers.Clear();
            _selectedCarSeatsCount = null;
            UpdateNewPassengerDataGrid();
            UpdateNewPassengerCount();
        }

        // Обновление поездки
        private async void UpdateTrip()
        {
            if (_currentTrip == null) return;

            try
            {
                _currentTrip.TripStatus = cmbTripStatus.Text;
                _currentTrip.DeparturePoint = txtDeparturePoint.Text;
                _currentTrip.ArrivalPoint = txtArrivalPoint.Text;
                if (dpStartDate.SelectedDate.HasValue)
                    _currentTrip.StartDateTime = dpStartDate.SelectedDate.Value;
                if (dpEndDate.SelectedDate.HasValue)
                    _currentTrip.EndDateTime = dpEndDate.SelectedDate.Value;
                _currentTrip.TripCost = txtTripCost.Text;
                
                // Обновляем EmployeeId из поля ввода
                if (int.TryParse(txtEmployeeId.Text, out int employeeId))
                    _currentTrip.EmployeeId = employeeId;
                
                // Обновляем DriverId из поля ввода
                if (int.TryParse(txtDriverId.Text, out int driverId))
                    _currentTrip.DriverId = driverId;
                
                _currentTrip.Commission = txtCommission.Text;
                if (dpCommissionDate.SelectedDate.HasValue)
                    _currentTrip.CommissionCollectionDate = dpCommissionDate.SelectedDate.Value;
                
                // Обновляем CarId из поля ввода
                if (int.TryParse(txtCarId.Text, out int carId))
                {
                    _currentTrip.CarId = carId;
                }
                else
                {
                    _currentTrip.CarId = null;
                }

                // Создаем объект только с полями для обновления (без Id)
                var updateData = new
                {
                    trip_status = _currentTrip.TripStatus,
                    departure_point = _currentTrip.DeparturePoint,
                    arrival_point = _currentTrip.ArrivalPoint,
                    start_datetime = _currentTrip.StartDateTime,
                    end_datetime = _currentTrip.EndDateTime,
                    trip_cost = _currentTrip.TripCost,
                    employee_id = _currentTrip.EmployeeId,
                    driver_id = _currentTrip.DriverId,
                    commission = _currentTrip.Commission,
                    commission_collection_date = _currentTrip.CommissionCollectionDate,
                    car_id = _currentTrip.CarId
                };

                var json = JsonConvert.SerializeObject(updateData);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PutAsync($"{BaseUrl}/trips/{_currentTrip.Id}", content);

                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Поездка успешно обновлена!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                    
                    // Обновляем список поездок
                    await FetchAllTripsAsync();
                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    MessageBox.Show($"Ошибка обновления поездки: {response.StatusCode}\n{errorContent}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка обновления поездки: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Переключение формы добавления
        private void ToggleAddForm()
        {
            if (grpAddForm.Visibility == Visibility.Visible)
            {
                grpAddForm.Visibility = Visibility.Collapsed;
                ClearAddForm();
            }
            else
            {
                grpAddForm.Visibility = Visibility.Visible;
                // Устанавливаем значения по умолчанию
                cmbNewTripStatus.Text = "Запланирована";
                dpNewStartDate.SelectedDate = DateTime.Now;
                dpNewEndDate.SelectedDate = DateTime.Now.AddDays(1);
                dpNewCommissionDate.SelectedDate = DateTime.Now.AddDays(1);
            }
        }

        // Навигация по поездкам
        private async void GoToPrevious()
        {
            var currentIndex = _trips.FindIndex(t => t.Id == _tripId);
            if (currentIndex > 0)
            {
                _tripId = _trips[currentIndex - 1].Id;
                DisplayCurrentTrip();
                await LoadTripPassengers();
            }
        }

        private async void GoToNext()
        {
            var currentIndex = _trips.FindIndex(t => t.Id == _tripId);
            if (currentIndex < _trips.Count - 1)
            {
                _tripId = _trips[currentIndex + 1].Id;
                DisplayCurrentTrip();
                await LoadTripPassengers();
            }
        }

        // Обработчики событий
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
            UpdateTrip();
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            DeleteCurrentTrip();
        }

        private void BtnAddSave_Click(object sender, RoutedEventArgs e)
        {
            CreateNewTrip();
        }

        private void BtnAddCancel_Click(object sender, RoutedEventArgs e)
        {
            grpAddForm.Visibility = Visibility.Collapsed;
            ClearAddForm();
        }

        // Методы для работы с пассажирами поездок

        // Загрузка всех пассажиров
        private async Task FetchAllPassengersAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync($"{BaseUrl}/passengers");
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    _allPassengers = JsonConvert.DeserializeObject<List<Passenger>>(json) ?? new List<Passenger>();
                }
                else
                {
                    _allPassengers = new List<Passenger>();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки пассажиров: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                _allPassengers = new List<Passenger>();
            }
        }

        // Загрузка всех автомобилей
        private async Task FetchAllCarsAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync($"{BaseUrl}/cars");
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    _allCars = JsonConvert.DeserializeObject<List<Car>>(json) ?? new List<Car>();
                }
                else
                {
                    _allCars = new List<Car>();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки автомобилей: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                _allCars = new List<Car>();
            }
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
                    _allEmployees = JsonConvert.DeserializeObject<List<Employee>>(json) ?? new List<Employee>();
                }
                else
                {
                    _allEmployees = new List<Employee>();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки сотрудников: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                _allEmployees = new List<Employee>();
            }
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
                    _allDrivers = JsonConvert.DeserializeObject<List<Driver>>(json) ?? new List<Driver>();
                }
                else
                {
                    _allDrivers = new List<Driver>();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки водителей: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                _allDrivers = new List<Driver>();
            }
        }

        // Загрузка автомобилей в ComboBox (фильтрованных по водителю)
        private void LoadCarsIntoComboBox(int? driverId = null)
        {
            if (cmbCar != null)
            {
                // Фильтруем автомобили по водителю, если указан
                var carsToShow = driverId.HasValue 
                    ? _allCars.Where(c => c.DriverId == driverId.Value).ToList()
                    : _allCars.ToList();
                
                // Создаем список объектов с ID и номером для отображения
                var carsForDisplay = carsToShow.Select(c => new { 
                    Id = c.Id, 
                    DisplayText = $"{c.Id} - {c.CarNumber}",
                    CarNumber = c.CarNumber 
                }).ToList();
                
                cmbCar.ItemsSource = carsForDisplay;
                cmbCar.DisplayMemberPath = "DisplayText";
                cmbCar.SelectedValuePath = "Id";
            }
        }

        // Загрузка сотрудников в ComboBox формы добавления
        private void LoadEmployeesIntoAddComboBox()
        {
            if (cmbNewEmployee != null)
            {
                // Создаем список объектов с ID и ФИО для отображения
                var employeesForDisplay = _allEmployees.Select(e => new { 
                    Id = e.Id, 
                    DisplayText = $"{e.Id} - {e.FullName}",
                    FullName = e.FullName 
                }).ToList();
                
                cmbNewEmployee.ItemsSource = employeesForDisplay;
                cmbNewEmployee.DisplayMemberPath = "DisplayText";
                cmbNewEmployee.SelectedValuePath = "Id";
            }
        }

        // Загрузка водителей в ComboBox формы добавления
        private void LoadDriversIntoAddComboBox()
        {
            if (cmbNewDriver != null)
            {
                // Создаем список объектов с ID и ФИО для отображения
                var driversForDisplay = _allDrivers.Select(d => new { 
                    Id = d.Id, 
                    DisplayText = $"{d.Id} - {d.FullName}",
                    FullName = d.FullName 
                }).ToList();
                
                cmbNewDriver.ItemsSource = driversForDisplay;
                cmbNewDriver.DisplayMemberPath = "DisplayText";
                cmbNewDriver.SelectedValuePath = "Id";
            }
        }

        // Загрузка автомобилей в ComboBox формы добавления (фильтрованных по водителю)
        private void LoadCarsIntoAddComboBox(int? driverId = null)
        {
            if (cmbNewCar != null)
            {
                // Фильтруем автомобили по водителю, если указан
                var carsToShow = driverId.HasValue 
                    ? _allCars.Where(c => c.DriverId == driverId.Value).ToList()
                    : _allCars.ToList();
                
                // Создаем список объектов с ID и номером для отображения
                var carsForDisplay = carsToShow.Select(c => new { 
                    Id = c.Id, 
                    DisplayText = $"{c.Id} - {c.CarNumber}",
                    CarNumber = c.CarNumber,
                    SeatsCount = c.SeatsCount
                }).ToList();
                
                cmbNewCar.ItemsSource = carsForDisplay;
                cmbNewCar.DisplayMemberPath = "DisplayText";
                cmbNewCar.SelectedValuePath = "Id";
            }
        }

        // Загрузка пассажиров в ComboBox формы добавления
        private void LoadPassengersIntoAddComboBox()
        {
            if (cmbNewPassenger != null)
            {
                // Создаем список объектов с ID и ФИО для отображения
                var passengersForDisplay = _allPassengers.Select(p => new { 
                    Id = p.Id, 
                    DisplayText = $"{p.Id} - {p.FullName}",
                    FullName = p.FullName,
                    PhoneNumber = p.PhoneNumber
                }).ToList();
                
                cmbNewPassenger.ItemsSource = passengersForDisplay;
                cmbNewPassenger.DisplayMemberPath = "DisplayText";
                cmbNewPassenger.SelectedValuePath = "Id";
            }
        }

        // Загрузка сотрудников в ComboBox
        private void LoadEmployeesIntoComboBox()
        {
            if (cmbEmployee != null)
            {
                // Создаем список объектов с ID и ФИО для отображения
                var employeesForDisplay = _allEmployees.Select(e => new { 
                    Id = e.Id, 
                    DisplayText = $"{e.Id} - {e.FullName}",
                    FullName = e.FullName 
                }).ToList();
                
                cmbEmployee.ItemsSource = employeesForDisplay;
                cmbEmployee.DisplayMemberPath = "DisplayText";
                cmbEmployee.SelectedValuePath = "Id";
            }
        }

        // Загрузка водителей в ComboBox
        private void LoadDriversIntoComboBox()
        {
            if (cmbDriver != null)
            {
                // Создаем список объектов с ID и ФИО для отображения
                var driversForDisplay = _allDrivers.Select(d => new { 
                    Id = d.Id, 
                    DisplayText = $"{d.Id} - {d.FullName}",
                    FullName = d.FullName 
                }).ToList();
                
                cmbDriver.ItemsSource = driversForDisplay;
                cmbDriver.DisplayMemberPath = "DisplayText";
                cmbDriver.SelectedValuePath = "Id";
            }
        }

        // Загрузка пассажиров текущей поездки
        private async Task LoadTripPassengers()
        {
            if (_currentTrip == null) return;

            try
            {
                var response = await _httpClient.GetAsync($"{BaseUrl}/trip_passengers");
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    var allTripPassengers = JsonConvert.DeserializeObject<List<TripPassenger>>(json) ?? new List<TripPassenger>();
                    
                    // Фильтруем пассажиров для текущей поездки
                    _tripPassengers = allTripPassengers.Where(tp => tp.TripId == _currentTrip.Id).ToList();
                    
                    // Обогащаем данные пассажиров
                    foreach (var tripPassenger in _tripPassengers)
                    {
                        // tripPassenger.PassengerId уже содержит правильное значение через свойство
                        var passenger = _allPassengers.FirstOrDefault(p => p.Id == tripPassenger.PassengerId);
                        if (passenger != null)
                        {
                            tripPassenger.PassengerName = passenger.FullName;
                            tripPassenger.PassengerPhone = passenger.PhoneNumber;
                        }
                    }
                    
                    UpdatePassengerDataGrid();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки пассажиров поездки: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Обновление DataGrid с пассажирами
        private void UpdatePassengerDataGrid()
        {
            if (passengerDataGrid != null)
            {
                passengerDataGrid.ItemsSource = _tripPassengers;
            }
            UpdatePassengerInfo();
        }

        // Обновление информации о пассажирах
        private void UpdatePassengerInfo()
        {
            if (txtPassengerInfo != null && _currentTrip != null)
            {
                int currentPassengerCount = _tripPassengers.Count;
                int maxSeats = 0;
                
                // Получаем количество мест в автомобиле
                if (_currentTrip.CarId.HasValue)
                {
                    var car = _allCars.FirstOrDefault(c => c.Id == _currentTrip.CarId.Value);
                    if (car != null)
                    {
                        maxSeats = car.SeatsCount;
                    }
                }

                if (maxSeats > 0)
                {
                    if (currentPassengerCount >= maxSeats)
                    {
                        txtPassengerInfo.Text = $"Пассажиров: {currentPassengerCount} (МАКСИМУМ: {maxSeats})";
                        txtPassengerInfo.Foreground = Brushes.Red;
                    }
                    else
                    {
                        txtPassengerInfo.Text = $"Пассажиров: {currentPassengerCount} (максимум: {maxSeats})";
                        txtPassengerInfo.Foreground = Brushes.Blue;
                    }
                }
                else
                {
                    txtPassengerInfo.Text = $"Пассажиров: {currentPassengerCount} (автомобиль не выбран)";
                    txtPassengerInfo.Foreground = Brushes.Orange;
                }
            }
        }

        // Добавление пассажира к поездке
        private async void AddPassengerToTrip()
        {
            if (_currentTrip == null)
            {
                MessageBox.Show("Нет выбранной поездки", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Проверяем, есть ли автомобиль у поездки
            if (!_currentTrip.CarId.HasValue)
            {
                MessageBox.Show("У поездки не выбран автомобиль. Сначала выберите автомобиль для поездки.", 
                    "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Получаем информацию об автомобиле
            var car = _allCars.FirstOrDefault(c => c.Id == _currentTrip.CarId.Value);
            if (car == null)
            {
                MessageBox.Show("Автомобиль поездки не найден в списке доступных автомобилей.", 
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            // Проверяем ограничение по количеству мест
            if (_tripPassengers.Count >= car.SeatsCount)
            {
                MessageBox.Show($"Нельзя добавить больше пассажиров! Максимум мест в автомобиле: {car.SeatsCount}. " +
                    $"Текущее количество пассажиров: {_tripPassengers.Count}", 
                    "Ограничение", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Получаем доступных пассажиров (которые еще не добавлены к поездке)
            var availablePassengers = _allPassengers.Where(p => !_tripPassengers.Any(tp => tp.PassengerId == p.Id)).ToList();
            
            if (availablePassengers.Count == 0)
            {
                MessageBox.Show("Нет доступных пассажиров для добавления", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            // Создаем диалог выбора пассажира
            var passengerWindow = new PassengerSelectionWindow(availablePassengers);
            var result = passengerWindow.ShowDialog();
            
            if (result == true && passengerWindow.SelectedPassenger != null)
            {
                var passengerToAdd = passengerWindow.SelectedPassenger;
            
            try
            {
                var tripPassengerData = new
                {
                    trip_id = _currentTrip.Id,
                    id = passengerToAdd.Id
                };

                var json = JsonConvert.SerializeObject(tripPassengerData);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync($"{BaseUrl}/trip_passengers", content);

                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show($"Пассажир {passengerToAdd.FullName} добавлен к поездке!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                    await LoadTripPassengers();
                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    MessageBox.Show($"Ошибка добавления пассажира: {response.StatusCode}\n{errorContent}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка добавления пассажира: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            }
        }

        // Удаление пассажира из поездки
        private async void RemovePassengerFromTrip()
        {
            if (passengerDataGrid.SelectedItem is TripPassenger selectedPassenger)
            {
                try
                {
                    // Нужно найти ID записи в trip_passengers по trip_id и passenger_id
                    var response = await _httpClient.GetAsync($"{BaseUrl}/trip_passengers");
                    if (response.IsSuccessStatusCode)
                    {
                        var json = await response.Content.ReadAsStringAsync();
                        var allTripPassengers = JsonConvert.DeserializeObject<List<TripPassenger>>(json) ?? new List<TripPassenger>();
                        
                        // Находим запись с нужными trip_id и passenger_id
                        var recordToDelete = allTripPassengers.FirstOrDefault(tp => 
                            tp.TripId == selectedPassenger.TripId && tp.PassengerId == selectedPassenger.PassengerId);
                        
                        if (recordToDelete != null)
                        {
                            var deleteResponse = await _httpClient.DeleteAsync($"{BaseUrl}/trip_passengers/{recordToDelete.Id}");
                            
                            if (deleteResponse.IsSuccessStatusCode)
                            {
                                MessageBox.Show($"Пассажир {selectedPassenger.PassengerName} удален из поездки!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                                await LoadTripPassengers();
                            }
                            else
                            {
                                var errorContent = await deleteResponse.Content.ReadAsStringAsync();
                                MessageBox.Show($"Ошибка удаления пассажира: {deleteResponse.StatusCode}\n{errorContent}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                            }
                        }
                        else
                        {
                            MessageBox.Show("Запись пассажира не найдена", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка удаления пассажира: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            else
            {
                MessageBox.Show("Выберите пассажира для удаления", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        // Обработчики событий для пассажиров
        private void BtnAddPassenger_Click(object sender, RoutedEventArgs e)
        {
            AddPassengerToTrip();
        }

        private void BtnRemovePassenger_Click(object sender, RoutedEventArgs e)
        {
            RemovePassengerFromTrip();
        }

        // Обработчик изменения ID сотрудника
        private void TxtEmployeeId_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (int.TryParse(txtEmployeeId.Text, out int employeeId))
            {
                var employee = _allEmployees.FirstOrDefault(e => e.Id == employeeId);
                if (employee != null)
                {
                    txtEmployeeName.Text = employee.FullName;
                    // Обновляем ComboBox
                    cmbEmployee.SelectedValue = employeeId;
                }
                else
                {
                    txtEmployeeName.Text = "Сотрудник не найден";
                    cmbEmployee.SelectedValue = null;
                }
            }
            else
            {
                txtEmployeeName.Text = "Неверный ID";
                cmbEmployee.SelectedValue = null;
            }
        }

        // Обработчик изменения выбора сотрудника в ComboBox
        private void CmbEmployee_SelectionChanged(object sender, RoutedEventArgs e)
        {
            if (cmbEmployee.SelectedValue != null && int.TryParse(cmbEmployee.SelectedValue.ToString(), out int employeeId))
            {
                txtEmployeeId.Text = employeeId.ToString();
                var employee = _allEmployees.FirstOrDefault(e => e.Id == employeeId);
                if (employee != null)
                {
                    txtEmployeeName.Text = employee.FullName;
                }
            }
        }

        // Обработчик изменения ID автомобиля
        private void TxtCarId_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (int.TryParse(txtCarId.Text, out int carId))
            {
                var car = _allCars.FirstOrDefault(c => c.Id == carId);
                if (car != null)
                {
                    txtCarNumber.Text = car.CarNumber;
                    txtSeatsCount.Text = car.SeatsCount.ToString();
                    // Обновляем ComboBox
                    cmbCar.SelectedValue = carId;
                }
                else
                {
                    txtCarNumber.Text = "Автомобиль не найден";
                    txtSeatsCount.Text = "Автомобиль не найден";
                    cmbCar.SelectedValue = null;
                }
            }
            else
            {
                txtCarNumber.Text = "Неверный ID";
                txtSeatsCount.Text = "Неверный ID";
                cmbCar.SelectedValue = null;
            }
        }

        // Обработчик изменения выбора автомобиля
        private void CmbCar_SelectionChanged(object sender, RoutedEventArgs e)
        {
            if (cmbCar.SelectedValue != null && int.TryParse(cmbCar.SelectedValue.ToString(), out int carId))
            {
                txtCarId.Text = carId.ToString();
                var car = _allCars.FirstOrDefault(c => c.Id == carId);
                if (car != null)
                {
                    txtCarNumber.Text = car.CarNumber;
                    txtSeatsCount.Text = car.SeatsCount.ToString();
                    
                    // Обновляем информацию о пассажирах при изменении автомобиля
                    UpdatePassengerInfo();
                }
                else
                {
                    txtCarNumber.Text = "Автомобиль не найден";
                    txtSeatsCount.Text = "Автомобиль не найден";
                    UpdatePassengerInfo();
                }
            }
            else
            {
                UpdatePassengerInfo();
            }
        }

        // Обработчик изменения ID водителя
        private void TxtDriverId_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (int.TryParse(txtDriverId.Text, out int driverId))
            {
                var driver = _allDrivers.FirstOrDefault(d => d.Id == driverId);
                if (driver != null)
                {
                    txtDriverName.Text = driver.FullName;
                    // Обновляем ComboBox
                    cmbDriver.SelectedValue = driverId;
                    
                    // Перезагружаем автомобили для выбранного водителя
                    LoadCarsIntoComboBox(driverId);
                    
                    // Сбрасываем выбор автомобиля, так как список изменился
                    txtCarId.Text = "";
                    txtCarNumber.Text = "";
                    cmbCar.SelectedValue = null;
                    txtSeatsCount.Text = "Выберите автомобиль";
                }
                else
                {
                    txtDriverName.Text = "Водитель не найден";
                    cmbDriver.SelectedValue = null;
                    
                    // Показываем все автомобили, если водитель не найден
                    LoadCarsIntoComboBox();
                    txtCarId.Text = "";
                    txtCarNumber.Text = "";
                    cmbCar.SelectedValue = null;
                    txtSeatsCount.Text = "Водитель не найден";
                }
            }
            else
            {
                txtDriverName.Text = "Неверный ID";
                cmbDriver.SelectedValue = null;
                
                // Показываем все автомобили при неверном ID
                LoadCarsIntoComboBox();
                txtCarId.Text = "";
                txtCarNumber.Text = "";
                cmbCar.SelectedValue = null;
                txtSeatsCount.Text = "Неверный ID водителя";
            }
        }

        // Обновление счетчика пассажиров в форме добавления
        private void UpdateNewPassengerCount()
        {
            if (txtNewPassengerCount != null)
            {
                int currentCount = _newTripPassengers.Count;
                int maxSeats = _selectedCarSeatsCount ?? 0;
                
                txtNewPassengerCount.Text = $"Пассажиров: {currentCount}";
                
                if (maxSeats > 0)
                {
                    if (currentCount >= maxSeats)
                    {
                        txtNewPassengerCount.Text += $" (МАКСИМУМ: {maxSeats})";
                        txtNewPassengerCount.Foreground = Brushes.Red;
                        btnAddNewPassenger.IsEnabled = false;
                    }
                    else
                    {
                        txtNewPassengerCount.Text += $" (максимум: {maxSeats})";
                        txtNewPassengerCount.Foreground = Brushes.Blue;
                        btnAddNewPassenger.IsEnabled = true;
                    }
                }
                else
                {
                    txtNewPassengerCount.Foreground = Brushes.Blue;
                    btnAddNewPassenger.IsEnabled = true;
                }
            }
        }

        // Обновление DataGrid пассажиров в форме добавления
        private void UpdateNewPassengerDataGrid()
        {
            if (newPassengerDataGrid != null)
            {
                newPassengerDataGrid.ItemsSource = null;
                newPassengerDataGrid.ItemsSource = _newTripPassengers;
            }
        }

        // Добавление пассажира в форму добавления
        private void AddPassengerToNewTrip()
        {
            if (cmbNewPassenger.SelectedValue == null)
            {
                MessageBox.Show("Выберите пассажира для добавления", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!int.TryParse(cmbNewPassenger.SelectedValue.ToString(), out int passengerId))
            {
                MessageBox.Show("Ошибка получения ID пассажира", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            // Проверяем ограничение по количеству мест
            if (_selectedCarSeatsCount.HasValue && _newTripPassengers.Count >= _selectedCarSeatsCount.Value)
            {
                MessageBox.Show($"Нельзя добавить больше пассажиров! Максимум мест в автомобиле: {_selectedCarSeatsCount.Value}", 
                    "Ограничение", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Проверяем, не добавлен ли уже этот пассажир
            if (_newTripPassengers.Any(tp => tp.PassengerId == passengerId))
            {
                MessageBox.Show("Этот пассажир уже добавлен в поездку", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Находим пассажира в списке всех пассажиров
            var passenger = _allPassengers.FirstOrDefault(p => p.Id == passengerId);
            if (passenger == null)
            {
                MessageBox.Show("Пассажир не найден", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            // Создаем новый TripPassenger
            var newTripPassenger = new TripPassenger
            {
                Id = passengerId, // Временно используем ID пассажира
                TripId = 0, // Будет установлен при создании поездки
                PassengerName = passenger.FullName,
                PassengerPhone = passenger.PhoneNumber
            };

            _newTripPassengers.Add(newTripPassenger);
            UpdateNewPassengerDataGrid();
            UpdateNewPassengerCount();

            // Сбрасываем выбор в ComboBox
            cmbNewPassenger.SelectedValue = null;
        }

        // Удаление пассажира из формы добавления
        private void RemovePassengerFromNewTrip(TripPassenger tripPassenger)
        {
            _newTripPassengers.Remove(tripPassenger);
            UpdateNewPassengerDataGrid();
            UpdateNewPassengerCount();
        }

        // Обработчик изменения выбора автомобиля в ComboBox формы добавления
        private void CmbNewCar_SelectionChanged(object sender, RoutedEventArgs e)
        {
            if (cmbNewCar.SelectedValue != null && int.TryParse(cmbNewCar.SelectedValue.ToString(), out int carId))
            {
                var selectedCar = _allCars.FirstOrDefault(c => c.Id == carId);
                if (selectedCar != null)
                {
                    _selectedCarSeatsCount = selectedCar.SeatsCount;
                    txtNewSeatsCount.Text = $"Мест: {selectedCar.SeatsCount}";
                    UpdateNewPassengerCount();
                }
            }
            else
            {
                _selectedCarSeatsCount = null;
                txtNewSeatsCount.Text = "Мест: -";
                UpdateNewPassengerCount();
            }
        }

        // Обработчик изменения выбора водителя в ComboBox формы добавления
        private void CmbNewDriver_SelectionChanged(object sender, RoutedEventArgs e)
        {
            if (cmbNewDriver.SelectedValue != null && int.TryParse(cmbNewDriver.SelectedValue.ToString(), out int driverId))
            {
                // Перезагружаем автомобили для выбранного водителя
                LoadCarsIntoAddComboBox(driverId);
                
                // Сбрасываем выбор автомобиля, так как список изменился
                cmbNewCar.SelectedValue = null;
            }
        }

        // Обработчик изменения выбора сотрудника в ComboBox формы добавления
        private void CmbNewEmployee_SelectionChanged(object sender, RoutedEventArgs e)
        {
            // Пока ничего не делаем, но можно добавить логику при необходимости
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
                string fileName = $"trips_report_{startDate:yyyy-MM-dd}_{endDate:yyyy-MM-dd}.{fileExtension}";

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

                    // Формируем отчет по поездкам
                    if (format == "pdf")
                    {
                        resultPath = await reportService.GenerateTripsPdfReportAsync(startDate, endDate, saveFileDialog.FileName);
                    }
                    else
                    {
                        resultPath = await reportService.GenerateTripsExcelReportAsync(startDate, endDate, saveFileDialog.FileName);
                    }

                    MessageBox.Show($"Отчет успешно сохранен: {resultPath}", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при формировании отчета: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Обработчик кнопки добавления пассажира в форму добавления
        private void BtnAddNewPassenger_Click(object sender, RoutedEventArgs e)
        {
            AddPassengerToNewTrip();
        }

        // Обработчик кнопки удаления пассажира из формы добавления
        private void BtnRemoveNewPassenger_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is TripPassenger tripPassenger)
            {
                RemovePassengerFromNewTrip(tripPassenger);
            }
        }

        // Обработчик изменения выбора водителя в ComboBox
        private void CmbDriver_SelectionChanged(object sender, RoutedEventArgs e)
        {
            if (cmbDriver.SelectedValue != null && int.TryParse(cmbDriver.SelectedValue.ToString(), out int driverId))
            {
                txtDriverId.Text = driverId.ToString();
                var driver = _allDrivers.FirstOrDefault(d => d.Id == driverId);
                if (driver != null)
                {
                    txtDriverName.Text = driver.FullName;
                    
                    // Перезагружаем автомобили для выбранного водителя
                    LoadCarsIntoComboBox(driverId);
                    
                    // Сбрасываем выбор автомобиля, так как список изменился
                    txtCarId.Text = "";
                    txtCarNumber.Text = "";
                    cmbCar.SelectedValue = null;
                    txtSeatsCount.Text = "Выберите автомобиль";
                }
            }
        }

        // Генерация акта о поездке
        private async Task GenerateTripAct(int tripId)
        {
            try
            {
                // Создаем имя файла для акта
                string fileName = $"Акт_о_поездке_{tripId}_{DateTime.Now:yyyy-MM-dd_HH-mm-ss}.pdf";
                string filePath = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), fileName);

                // Создаем сервис отчетов
                var reportService = new Service.ReportService();
                
                // Генерируем акт о поездке
                await reportService.GenerateTripActAsync(tripId, filePath);
                
                // Показываем сообщение о сохранении
                MessageBox.Show($"Акт о поездке сохранен: {filePath}", "Акт сгенерирован", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при генерации акта о поездке: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Обработчик кнопки "Сгенерировать акт"
        private async void BtnGenerateAct_Click(object sender, RoutedEventArgs e)
        {
            if (_tripId > 0)
            {
                await GenerateTripAct(_tripId);
            }
            else
            {
                MessageBox.Show("Выберите поездку для генерации акта", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
    }
}
