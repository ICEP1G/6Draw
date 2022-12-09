using _6Draw.Data;
using _6Draw.Data.Model;
using _6Draw.Services;
using _6Draw.Web.Shared;
using Microsoft.AspNetCore.Mvc;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;

namespace _6Draw.Web.Server.Services
{
    public class CounterClockService : BackgroundService
    {
        private readonly PeriodicTimer _timer = new(TimeSpan.FromSeconds(1));
        private readonly IUnitOfWork _unitOfWork;
        private readonly ClockTimerService _timerService;

        public int minTime { get; private set; }
        public int secTime { get; private set; }

        // Creating a ServiceScopeFactory to use our scope services into our singleton
        public CounterClockService(IServiceScopeFactory serviceScopeFactory)
        {
            IServiceScope scope = serviceScopeFactory.CreateScope();
            _unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
            _timerService = scope.ServiceProvider.GetRequiredService<ClockTimerService>();

            minTime = 5;
            secTime = 0;
        }


        
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (await _timer.WaitForNextTickAsync(stoppingToken) && !stoppingToken.IsCancellationRequested)
            {
                await ClockCountDownAsync();
            }
        }

        // A 5min timer who create a Draw every 5min and update it when count is at 0
        public async Task ClockCountDownAsync()
        {
            if (secTime == 0 && minTime != 0)
            {
                if (minTime == 5)
                {
                    Draw newDraw = new Draw();
                    _unitOfWork.Draws.Add(newDraw);
                    await _unitOfWork.Complete();
                }
                minTime = minTime - 1;
                secTime = 59;
            }
            else if (secTime != 0)
            {
                secTime = secTime - 1;
            }
            else if(minTime == 0 && secTime == 0)
            {
                await DrawAndAddNumbers();
                minTime = 5;
                secTime = 0;
            }
            int[] timeTab = new int[] { minTime, secTime };

            _timerService.GetTimeFromCounter(timeTab);

        }


        public async Task StopTimerAsync()
        {

        }

        // Update the Draw by adding the result of the draw
        public async Task DrawAndAddNumbers()
        {
            Draw draw = _unitOfWork.Draws.GetLastDraw();

            int[] drawNumbers = new int[6];
            Random random = new();

            for (int i = 0; i < 6; i++)
            {
                int RandomNumber;
                do
                {
                    RandomNumber = random.Next(1, 49);
                } while (drawNumbers.Contains(RandomNumber));
                drawNumbers[i] = RandomNumber;
                
            }
            string numbers = string.Join<int>(',', drawNumbers);
            draw.Numbers = numbers;

            await _unitOfWork.Complete();
        }
        
    }
}
