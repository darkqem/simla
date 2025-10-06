using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using simla.Models;

namespace simla
{
    /// <summary>
    /// Логика взаимодействия для PassengerSelectionWindow.xaml
    /// </summary>
    public partial class PassengerSelectionWindow : Window
    {
        public Passenger? SelectedPassenger { get; private set; }
        private List<Passenger> _availablePassengers;

        public PassengerSelectionWindow(List<Passenger> availablePassengers)
        {
            InitializeComponent();
            _availablePassengers = availablePassengers;
            passengerDataGrid.ItemsSource = _availablePassengers;
        }

        private void PassengerDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            btnOK.IsEnabled = passengerDataGrid.SelectedItem != null;
        }

        private void BtnOK_Click(object sender, RoutedEventArgs e)
        {
            if (passengerDataGrid.SelectedItem is Passenger selectedPassenger)
            {
                SelectedPassenger = selectedPassenger;
                DialogResult = true;
                Close();
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
