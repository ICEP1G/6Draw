using _6Draw.Data;
using _6Draw.Data.Model;
using _6Draw.Web.Shared;
using Microsoft.AspNetCore.Mvc;

namespace _6Draw.Web.Server.Services
{
    public class CounterClockService
    {
        public CounterClockService()
        {
            minTime = 5;
            secTime = 0;
        }

        private readonly PeriodicTimer _timer = new(TimeSpan.FromSeconds(1));
        public int minTime { get; private set; }
        public int secTime { get; private set; }

        public async Task GetCounterClockTimeAsync(CancellationToken stoppingToken)
        {

            while (await _timer.WaitForNextTickAsync(stoppingToken) && !stoppingToken.IsCancellationRequested)
            {
                await ClockCountDownAsync();
            }
        }

        public async Task<int[]> ClockCountDownAsync()
        {
            if (secTime == 0)
            {
                minTime = minTime - 1;
                secTime = 59;
            }
            else
            {
                secTime = secTime - 1;
            }
            int[] timeTab = new int[] { minTime, secTime };

            return timeTab;
        }


        public async Task StopTimerAsync()
        {

        }

        
    }
}
