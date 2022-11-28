using _6Draw.Data;
using _6Draw.Data.Model;
using _6Draw.Web.Shared;
using Microsoft.AspNetCore.Mvc;

namespace _6Draw.Web.Server.Services
{
    public class CounterClockService
    {

        private readonly PeriodicTimer _timer = new(TimeSpan.FromSeconds(300));

        //public async Task GetCounterClockTimeAsync(CancellationToken stoppingToken)
        //{

        //    while (await _timer.WaitForNextTickAsync(stoppingToken) && !stoppingToken.IsCancellationRequested)
        //    {
        //        await ClockCountDownAsync();
        //    }
        //}

        //public async Task<string> ClockCountDownAsync()
        //{
        //    return _timer.
        //}

        public async Task StopTimerAsync()
        {

        }

        
    }
}
