using System;
using System.Net.Http;
using System.Windows;
using System.Windows.Controls;
using Newtonsoft.Json;
using simla.Models;

namespace simla
{
    public partial class LoginPage : Page
    {
        private readonly HttpClient _httpClient;
        private const string BaseUrl = "http://localhost:5000/api";

        public LoginPage()
        {
            InitializeComponent();
            _httpClient = new HttpClient();
        }

        private async void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string username = txtUsername.Text.Trim();
                string password = txtPassword.Password.Trim();

                if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
                {
                    txtStatus.Text = "Введите логин и пароль";
                    return;
                }

                // Отправляем запрос на сервер для проверки авторизации
                var loginData = new { username = username, password = password };
                var json = JsonConvert.SerializeObject(loginData);
                var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync($"{BaseUrl}/auth/login", content);

                if (response.IsSuccessStatusCode)
                {
                    var responseContent = await response.Content.ReadAsStringAsync();
                    var authResult = JsonConvert.DeserializeObject<AuthResult>(responseContent);

                    if (authResult != null && authResult.Success)
                    {
                        // Сохраняем информацию о пользователе
                        App.CurrentUser = new UserInfo
                        {
                            Username = username,
                            Role = authResult.Role
                        };

                        // Переходим к главному окну
                        var mainWindow = new MainWindow();
                        mainWindow.Show();
                        
                        // Закрываем текущее окно
                        var currentWindow = Window.GetWindow(this);
                        currentWindow?.Close();
                    }
                    else
                    {
                        txtStatus.Text = "Неверный логин или пароль";
                    }
                }
                else
                {
                    txtStatus.Text = "Ошибка подключения к серверу";
                }
            }
            catch (Exception ex)
            {
                txtStatus.Text = $"Ошибка: {ex.Message}";
            }
        }
    }

    public class AuthResult
    {
        public bool Success { get; set; }
        public string Role { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
    }

    public class UserInfo
    {
        public string Username { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
    }
}
