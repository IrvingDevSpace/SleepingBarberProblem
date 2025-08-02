using SleepingBarberProblem.Models;
using SleepingBarberProblem.Presenters;
using SleepingBarberProblem.ViewModels;
using System.Windows;
using static SleepingBarberProblem.Contract.BarberContract;

namespace SleepingBarberProblem
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window, IBarberView
    {
        private IBarberPresenter _barberPresenter;
        public BarberViewModel BarberViewModel { get; set; } = new BarberViewModel();

        public MainWindow()
        {
            InitializeComponent();
            DataContext = this;
            _barberPresenter = new BarberPresenter(this, BarberViewModel.WaitingSeatCount);
            _barberPresenter.StartHairCut();
        }

        private async void AddCustomer_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var id = await _barberPresenter.AddCustomer();
                MessageBox.Show($"您的號碼為:{id}", "Notify");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"{ex.Message}", "Notify");
            }
        }

        public async Task UpdateBarberStateAsync(string state)
        {
            await Application.Current.Dispatcher.InvokeAsync(() =>
            {
                BarberViewModel.BarberState = state;
            });
        }

        public async Task UpdateBarberChairStateAsync(string state)
        {
            await Application.Current.Dispatcher.InvokeAsync(() =>
            {
                BarberViewModel.BarberChairState = state;
            });
        }

        public async Task UpdateWaitingCustomersAsync(List<Customer> customers)
        {
            await Application.Current.Dispatcher.InvokeAsync(() =>
            {
                BarberViewModel.UpdateWaitingSeats(customers);
            });
        }
    }
}