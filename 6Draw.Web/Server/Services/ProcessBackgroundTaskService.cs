using _6Draw.Data;
using _6Draw.Data.Model;
using _6Draw.Services;

namespace _6Draw.Web.Server.Services
{
    public class ProcessBackgroundTaskService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IDrawService _drawService;


        public ProcessBackgroundTaskService(IUnitOfWork unitOfWork, IDrawService drawService, _6DrawDbContext drawDbContext)
        {
            _unitOfWork = unitOfWork;
            _drawService = drawService;
        }


        // Update the Draw by adding the result of the draw
        public async Task DrawAndAddNumbers()
        {
            var draw = await _unitOfWork.Draws.GetLastDraw();

            //int[] drawNumbers = new int[6];
            //Random random = new();

            //// Assign the numbers to the draw excluding the duplicated numbers
            //for (int i = 0; i < 6; i++)
            //{
            //    int RandomNumber;
            //    do
            //    {
            //        RandomNumber = random.Next(1, 49);
            //    } while (drawNumbers.Contains(RandomNumber));
            //    drawNumbers[i] = RandomNumber;

            //}

            draw.Numbers = "1,2,3,4,5,6";
            //string numbers = string.Join<int>(',', drawNumbers);
            //draw.Numbers = numbers;
            await _unitOfWork.Complete();

            await CheckForRightNumbers(draw);
        }


        // Define the numbers of valid numbers between all played grid for one draw
        public async Task CheckForRightNumbers(Draw draw)
        {
            //var playedGrids = _unitOfWork.PlayedGrids.Find(p => p.DrawId == draw.Id);

            int[] drawedNumbersTab = Array.ConvertAll(draw.Numbers.Split(','), int.Parse);
            IEnumerable<int> rightNumbers;

            // Loop between the played grids and compare the played numbers with those from the draw
            foreach (var playedGrid in draw.PlayerGrids)
            {
                int[] playedNumberTab = Array.ConvertAll(playedGrid.Numbers.Split(','), int.Parse);
                rightNumbers = playedNumberTab.Intersect(drawedNumbersTab);

                playedGrid.RightNumbers = rightNumbers.Count();
            }
            await _unitOfWork.Complete();
            await ShareTheGainBetweenPlayedGrid(draw);
        }


        // Share the gain between all grid played
        public async Task ShareTheGainBetweenPlayedGrid(Draw draw)
        {
            // Total gain for 6, 5 and 4 numbers
            float sixNumbersGainJackpot = draw.Gain / 100f * 60f;
            float fiveNumbersGainJackpot = draw.Gain / 100f * 20f;
            float fourNumbersGainJackpot = draw.Gain / 100f * 20f;

            // Get played grids by there right numbers count
            IEnumerable<PlayedGrid> sixRightNumbersPgrid = draw.PlayerGrids.Where(p => p.RightNumbers == 6);
            IEnumerable<PlayedGrid> fiveRightNumbersPgrid = draw.PlayerGrids.Where(p => p.RightNumbers == 5);
            IEnumerable<PlayedGrid> fourRightNumbersPgrid = draw.PlayerGrids.Where(p => p.RightNumbers == 4);
            IEnumerable<PlayedGrid> zeroTothreeRightNumbersPgrid = draw.PlayerGrids.Where(p => p.RightNumbers < 4);

            // Calcul the gain for each gain range for each played grids
            float singleGridGainSixNumbers = sixNumbersGainJackpot / (float)sixRightNumbersPgrid.Count();
            float singleGridGainSixNumberRounded = (float)Math.Round(singleGridGainSixNumbers,2);

            float singleGridGainFiveNumbers = fiveNumbersGainJackpot / (float)fiveRightNumbersPgrid.Count();
            float singleGridGainFiveNumberRounded = (float)Math.Round(singleGridGainFiveNumbers, 2);

            float singleGridGainFourNumbers = fourNumbersGainJackpot / (float)fourRightNumbersPgrid.Count();
            float singleGridGainFourNumberRounded = (float)Math.Round(singleGridGainFourNumbers, 2);

            IEnumerable<PlayedGrid> allPlayedGrids = sixRightNumbersPgrid.Union(fiveRightNumbersPgrid).Union(fourRightNumbersPgrid).Union(zeroTothreeRightNumbersPgrid);

            // Assign the gain for each played grid
            foreach (var gridPlayed in allPlayedGrids)
            {
                switch (gridPlayed.RightNumbers)
                {
                    case 6:
                        gridPlayed.GainEarned = singleGridGainSixNumberRounded;
                        break;
                    case 5:
                        gridPlayed.GainEarned = singleGridGainFiveNumberRounded;
                        break;
                    case 4:
                        gridPlayed.GainEarned = singleGridGainFourNumberRounded;
                        break;
                    default:
                        gridPlayed.GainEarned = 0f;
                        break;
                }
            }
            await _unitOfWork.Complete();
        }
    }
}
