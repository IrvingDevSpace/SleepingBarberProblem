using SleepingBarberProblem.Models;

namespace SleepingBarberProblem.Contract
{
    internal class BarberContract
    {
        internal interface IBarberView
        {
            Task UpdateBarberStateAsync(string state);

            Task UpdateBarberChairStateAsync(string state);

            Task UpdateWaitingCustomersAsync(List<Customer> customers);
        }

        internal interface IBarberPresenter
        {
            Task<int> AddCustomer();

            //void StartHairCut();
            Task StartHairCut();

            void StopHairCut();
        }
    }
}
