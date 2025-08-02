using SleepingBarberProblem.Enums;
using SleepingBarberProblem.Models;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace SleepingBarberProblem.ViewModels
{
    public class BarberViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string? propName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
        }

        private string _barberState = BarberStateTag.Sleeping.GetDescription();

        public string BarberState
        {
            get => _barberState;
            set { _barberState = value; OnPropertyChanged(); }
        }

        private string _barberChairState = "空位";

        public string BarberChairState
        {
            get => _barberChairState;
            set { _barberChairState = value; OnPropertyChanged(); }
        }

        public ObservableCollection<string> WaitingCustomerSeats { get; set; } = new();

        public int WaitingSeatCount { get; set; } = 3;

        public void UpdateWaitingSeats(IEnumerable<Customer> customers)
        {
            WaitingCustomerSeats.Clear();

            for (int i = 0; i < WaitingSeatCount; i++)
            {
                var customer = customers.ElementAtOrDefault(i);
                if (customer != null)
                    WaitingCustomerSeats.Add(customer.Id.ToString());
                else
                    WaitingCustomerSeats.Add("空");
            }
        }
    }
}
