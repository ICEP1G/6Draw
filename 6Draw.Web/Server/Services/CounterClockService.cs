using _6Draw.Data;
using _6Draw.Data.Model;
using _6Draw.Services;
using _6Draw.Web.Client.Pages;
using _6Draw.Web.Shared;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.DependencyInjection;
using Newtonsoft.Json.Linq;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;

namespace _6Draw.Web.Server.Services
{
    public class CounterClockService : BackgroundService
    {
        // We need too create a IHubContext in order to inject our TimerHub into our constructor from a HostedService
        private readonly IHubContext<TimerHub> _timerHub;
        private readonly IServiceScopeFactory _serviceScopeFactory;

        private readonly PeriodicTimer _timer = new(TimeSpan.FromSeconds(1));

        public int minTime { get; private set; }
        public int secTime { get; private set; }

        public CounterClockService(IHubContext<TimerHub> timerHub, IServiceScopeFactory serviceScopeFactory)
        {
            _serviceScopeFactory = serviceScopeFactory;
            _timerHub = timerHub;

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
                    // We need to use a serviceScopeFactory for using our Scoped Services into a HostedService (BackgroundService) ***
                    using (var scope = _serviceScopeFactory.CreateScope())
                    {
                        var unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();

                        Draw newDraw = new Draw();
                        unitOfWork.Draws.Add(newDraw);
                        await unitOfWork.Complete();
                    }
                }
                minTime = minTime - 1;
                secTime = 59;
            }
            else if (secTime != 0)
            {
                if (minTime == 4 && secTime == 30)
                {
                    // ***
                    using (var scope = _serviceScopeFactory.CreateScope())
                    {
                        var unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
                        var processTask = scope.ServiceProvider.GetRequiredService<ProcessBackgroundTaskService>();

                        await processTask.DrawAndAddNumbers();
                    }
                }
                secTime = secTime - 1;
            }
            else if(minTime == 0 && secTime == 0)
            {
                //await DrawAndAddNumbers();
                minTime = 5;
                secTime = 0;
            }
            
            int min = minTime;
            int sec = secTime;

            // Send the result to the client via SignalR
            await _timerHub.Clients.All.SendAsync("UpdateTimer", min, sec); 
        }
    }
}
