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
        //private readonly IUnitOfWork _unitOfWork;
        //private readonly ProcessBackgroundTaskService _processTask;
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


        public async Task StopTimerAsync()
        {

        }

        //// Update the Draw by adding the result of the draw
        //public async Task DrawAndAddNumbers()
        //{
        //    Draw draw = _unitOfWork.Draws.GetLastDraw();

        //    int[] drawNumbers = new int[6];
        //    Random random = new();

        //    for (int i = 0; i < 6; i++)
        //    {
        //        int RandomNumber;
        //        do
        //        {
        //            RandomNumber = random.Next(1, 49);
        //        } while (drawNumbers.Contains(RandomNumber));
        //        drawNumbers[i] = RandomNumber;
                
        //    }
        //    string numbers = string.Join<int>(',', drawNumbers);
        //    draw.Numbers = numbers;
        //    //draw.Gain = draw.PlayerGrids.Count();

        //    await _unitOfWork.Complete();

        //    await CheckForRightNumbers(draw);
        //}


        //// Define the numbers of valid numbers between all played grid for one draw
        //public async Task CheckForRightNumbers(Draw draw)
        //{
        //    var playedGrids = _unitOfWork.PlayedGrids.Find(p => p.DrawId == draw.Id);

        //    int[] drawedNumbersTab = Array.ConvertAll(draw.Numbers.Split(','), int.Parse);
        //    IEnumerable<int> rightNumbers;

        //    // Loop between the played grids and compare the played numbers with those from the draw
        //    foreach (var playedGrid in playedGrids)
        //    {
        //        int[] playedNumberTab = Array.ConvertAll(playedGrid.Numbers.Split(','), int.Parse);
        //        rightNumbers = playedNumberTab.Intersect(drawedNumbersTab);

        //        playedGrid.RightNumbers = rightNumbers.Count();
        //    }
        //    await _unitOfWork.Complete();
        //    await ShareTheGainBetweenPlayedGrid(draw, playedGrids);
        //}


        //// Share the gain between all grid played
        //public async Task ShareTheGainBetweenPlayedGrid(Draw draw, IEnumerable<PlayedGrid> playedGrid)
        //{
        //    // Total gain for 6, 5 and 4 numbers
        //    float sixNumbersGainJackpot = draw.Gain / 100f * 60f;
        //    float fiveNumbersGainJackpot = draw.Gain / 100f * 20f;
        //    float fourNumbersGainJackpot = draw.Gain / 100f * 20f;

        //    // Get played grids by there right numbers count
        //    IEnumerable<PlayedGrid> sixRightNumbersPgrid = playedGrid.Where(p => p.RightNumbers == 6);
        //    IEnumerable<PlayedGrid> fiveRightNumbersPgrid = playedGrid.Where(p => p.RightNumbers == 5);
        //    IEnumerable<PlayedGrid> fourRightNumbersPgrid = playedGrid.Where(p => p.RightNumbers == 4);
        //    IEnumerable<PlayedGrid> zeroTothreeRightNumbersPgrid = playedGrid.Where(p => p.RightNumbers < 4);

        //    // Calcul the gain for each gain range for each played grids
        //    float singleGridGainSixNumbers = sixNumbersGainJackpot / (float)sixRightNumbersPgrid.Count();
        //    float singleGridGainFiveNumbers = fiveNumbersGainJackpot / (float)fiveRightNumbersPgrid.Count();
        //    float singleGridGainFourNumbers = fourNumbersGainJackpot / (float)fourRightNumbersPgrid.Count();

        //    IEnumerable<PlayedGrid> allPlayedGrids = sixRightNumbersPgrid.Union(fiveRightNumbersPgrid).Union(fourRightNumbersPgrid).Union(zeroTothreeRightNumbersPgrid);

        //    foreach (var gridPlayed in allPlayedGrids)
        //    {
        //        switch (gridPlayed.RightNumbers)
        //        {
        //            case 6: gridPlayed.GainEarned = singleGridGainSixNumbers;
        //                break;
        //            case 5: gridPlayed.GainEarned = singleGridGainFiveNumbers;
        //                break;
        //            case 4: gridPlayed.GainEarned = singleGridGainFourNumbers;
        //                break;
        //            default: gridPlayed.GainEarned = 0;
        //                break;
        //        }
        //    }
        //    await _unitOfWork.Complete();
        //}
        
    }
}
