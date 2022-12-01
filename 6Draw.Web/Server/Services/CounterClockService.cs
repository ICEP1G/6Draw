using _6Draw.Data;
using _6Draw.Data.Model;
using _6Draw.Web.Shared;
using Microsoft.AspNetCore.Mvc;

namespace _6Draw.Web.Server.Services
{
    public class CounterClockService : BackgroundService
    {
        public CounterClockService()
        {
            minTime = 5;
            secTime = 0;
        }

        private readonly PeriodicTimer _timer = new(TimeSpan.FromSeconds(1));
        public int minTime { get; private set; }
        public int secTime { get; private set; }


        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (await _timer.WaitForNextTickAsync(stoppingToken) && !stoppingToken.IsCancellationRequested)
            {
                await ClockCountDownAsync();
            }
        }

        // logic for creating a 5min timer
        public async Task<int[]> ClockCountDownAsync()
        {
            if (secTime == 0 && minTime != 0)
            {
                minTime = minTime - 1;
                secTime = 59;
            }
            else if (secTime !=0)
            {
                secTime = secTime - 1;
            }
            else if(minTime == 0 && secTime == 0)
            {
                minTime = 5;
                secTime = 0;
            }
            int[] timeTab = new int[] { minTime, secTime };

            return timeTab;
        }


        public async Task StopTimerAsync()
        {

        }

        
    }
}
