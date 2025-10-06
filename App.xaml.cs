using System.Windows;

namespace simla
{
    public partial class App : Application
    {
        public static UserInfo? CurrentUser { get; set; }

        private void Application_Startup(object sender, StartupEventArgs e)
        {
            // Показываем страницу авторизации при запуске
            var loginPage = new LoginPage();
            var loginWindow = new Window
            {
                Content = loginPage,
                Title = "Авторизация",
                Width = 500,
                Height = 400,
                WindowStartupLocation = WindowStartupLocation.CenterScreen,
                ResizeMode = ResizeMode.NoResize
            };
            loginWindow.Show();
        }
    }
}