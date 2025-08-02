using SleepingBarberProblem.Enums;
using SleepingBarberProblem.Models;
using System.Collections.Concurrent;
using System.Threading.Channels;
using static SleepingBarberProblem.Contract.BarberContract;

namespace SleepingBarberProblem.Presenters
{
    internal class BarberPresenter : IBarberPresenter
    {
        private IBarberView _barberView;
        private int _currentId;
        private int _waitingSeatCount;
        private ConcurrentQueue<Customer> _waitingCustomerQueue;
        private readonly Channel<Customer> _channel;

        private int _customerId;
        private readonly object _lock = new object();
        private readonly SemaphoreSlim _startSignal = new SemaphoreSlim(0, 1);
        private readonly SemaphoreSlim _stopSignal = new SemaphoreSlim(0, 1);


        private CancellationTokenSource? _cts;

        public BarberPresenter(IBarberView barberView, int waitingSeatCount)
        {
            _barberView = barberView;
            _currentId = 0;
            _waitingSeatCount = waitingSeatCount;
            _waitingCustomerQueue = new();
            _channel = Channel.CreateUnbounded<Customer>();
            _customerId = 0;
        }

        public async Task<int> AddCustomer()
        {
            //if (_waitingCustomerQueue.Count >= _waitingSeatCount)
            if (_channel.Reader.Count >= _waitingSeatCount)
                throw new InvalidOperationException("人數已達上限，目前無法候位!");

            var id = ++_currentId;
            var customer = new Customer(id);
            _waitingCustomerQueue.Enqueue(customer);
            _channel.Writer.TryWrite(customer);
            await RefreshWaitingCustomers();

            if (_currentId >= 9)
                _currentId = 0;

            return id;
        }

        public async Task StartHairCut()
        {
            //RefreshState();
            RefresStateLock();

            await foreach (var customer in _channel.Reader.ReadAllAsync())
            {
                _waitingCustomerQueue.TryDequeue(out _);
                await Task.Delay(2000);
                _customerId = customer.Id;
                lock (_lock)
                {
                    Monitor.Pulse(_lock);
                }
                //_startSignal.Release();
                await RefreshWaitingCustomers();

                await Task.Delay(10000);
                lock (_lock)
                {
                    Monitor.Pulse(_lock);
                }
                //_stopSignal.Release();
            }


            //Task.Run(async () =>
            //{
            //    while (true)
            //    {
            //        if (_waitingCustomerQueue.TryDequeue(out var customer))
            //        {
            //            await Task.Delay(2000);
            //            await _barberView.UpdateBarberStateAsync(BarberStateTag.Cutting.GetDescription());
            //            await _barberView.UpdateBarberChairStateAsync($"{customer.Id}號客人");
            //            await RefreshWaitingCustomers();

            //            await Task.Delay(10000);
            //            await _barberView.UpdateBarberStateAsync(BarberStateTag.Sleeping.GetDescription());
            //            await _barberView.UpdateBarberChairStateAsync("空位");
            //        }
            //    }
            //});
        }

        public void RefresStateLock()
        {
            Task.Run(async () =>
            {
                while (true)
                {
                    await _barberView.UpdateBarberStateAsync(BarberStateTag.Sleeping.GetDescription());
                    await _barberView.UpdateBarberChairStateAsync("空位");

                    lock (_lock)
                    {
                        Monitor.Wait(_lock);
                    }

                    await _barberView.UpdateBarberStateAsync(BarberStateTag.Cutting.GetDescription());
                    await _barberView.UpdateBarberChairStateAsync($"{_customerId}號客人");

                    lock (_lock)
                    {
                        Monitor.Wait(_lock);
                    }
                }
            });
        }

        public void RefreshState()
        {
            Task.Run(async () =>
            {
                while (true)
                {
                    try
                    {
                        await _barberView.UpdateBarberStateAsync(BarberStateTag.Sleeping.GetDescription());
                        await _barberView.UpdateBarberChairStateAsync("空位");
                        await _startSignal.WaitAsync();
                        await _barberView.UpdateBarberStateAsync(BarberStateTag.Cutting.GetDescription());
                        await _barberView.UpdateBarberChairStateAsync($"{_customerId}號客人");
                        await _stopSignal.WaitAsync();

                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(ex);
                    }
                }
            });
        }

        public void StopHairCut()
        {
            //if (_cts == null)
            //    return;
            //_cts.Cancel();
            //_cts.Dispose();
            //_cts = null;
        }

        private async Task RefreshWaitingCustomers()
        {
            await _barberView.UpdateWaitingCustomersAsync(_waitingCustomerQueue.ToList());
        }
    }
}
