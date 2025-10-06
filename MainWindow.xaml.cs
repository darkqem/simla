using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Collections.Generic;
using System.Linq;

namespace simla
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            CheckUserAccess();
        }

        private void CheckUserAccess()
        {
            if (App.CurrentUser == null)
            {
                // Если пользователь не авторизован, показываем страницу входа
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
                this.Close();
                return;
            }

            // Скрываем кнопки в зависимости от роли
            HideButtonsByRole();
        }

        private void HideButtonsByRole()
        {
            // Находим кнопки по их содержимому
            var buttons = FindVisualChildren<Button>(this);
            
            if (App.CurrentUser?.Role == "manager")
            {
                // У менеджера нет доступа к: поставщики, сотрудники, ремонт
                foreach (var button in buttons)
                {
                    if (button.Content.ToString() == "Поставщики" || 
                        button.Content.ToString() == "Сотрудники" || 
                        button.Content.ToString() == "Ремонт")
                    {
                        button.Visibility = Visibility.Collapsed;
                    }
                }
            }
            else if (App.CurrentUser?.Role == "mech")
            {
                // У механика доступ только к: ремонт, поставщики, клиенты
                foreach (var button in buttons)
                {
                    if (button.Content.ToString() == "Машины" || 
                        button.Content.ToString() == "Водители" || 
                        button.Content.ToString() == "Сотрудники" || 
                        button.Content.ToString() == "Поездки" || 
                        button.Content.ToString() == "Пассажиры")
                    {
                        button.Visibility = Visibility.Collapsed;
                    }
                }
            }
            // У админа доступ ко всем кнопкам (по умолчанию все видимы)
        }

        private static IEnumerable<T> FindVisualChildren<T>(DependencyObject parent) where T : DependencyObject
        {
            if (parent != null)
            {
                for (int i = 0; i < VisualTreeHelper.GetChildrenCount(parent); i++)
                {
                    DependencyObject child = VisualTreeHelper.GetChild(parent, i);
                    if (child != null && child is T)
                    {
                        yield return (T)child;
                    }

                    foreach (T childOfChild in FindVisualChildren<T>(child))
                    {
                        yield return childOfChild;
                    }
                }
            }
        }

        private void CarsButton_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new CarsPage());
        }

        private void ClientButton_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new ClientPage());
        }

        private void DriverButton_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new DriverPage());
        }

        private void EmployeeButton_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new EmployeePage());
        }

        // Добавленный обработчик для пассажиров
        private void PassengerButton_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new PassengerPage());
        }

        private void RepairButton_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new RepairPage());
        }

        private void SupplierButton_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new SupplierPage());
        }

        private void TripButton_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new TripPage());
        }
    }
}