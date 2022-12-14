using _6Draw.Data;
using _6Draw.Data.Model;
using _6Draw.Web.Shared;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace _6Draw.Services
{
    public class HttpGridPlayedService : IGridPlayedService
    {
        private readonly HttpClient _httpClient;
        private readonly IUnitOfWork _unitOfWork;

        public HttpGridPlayedService(HttpClient httpClient, IUnitOfWork unitOfWork)
        {
            _httpClient = httpClient;
            _unitOfWork = unitOfWork;
        }


        public async Task<PlayedGridDTO> GetPlayedGridByAccessCode(string accessCode)
        {
            PlayedGrid? playedGrid = _unitOfWork.PlayedGrids.FindBy(p => p.AccessCode == accessCode);
            
            PlayedGridDTO playedGridDTO = new()
            {
                Id= playedGrid.Id,
                AccessCode = accessCode,
                Numbers = playedGrid.Numbers,
                RightNumbers = playedGrid.RightNumbers,
                GainEarned = playedGrid.GainEarned
            };

            return playedGridDTO;
        }

        public async Task<string> CreatePlayedGrid(string numbersPlayed)
        {
            var draw = await _unitOfWork.Draws.GetLastDraw();

            PlayedGrid playedGrid = new(numbersPlayed)
            {
                DrawId = draw.Id,
            };
            _unitOfWork.PlayedGrids.Add(playedGrid);
            //draw.PlayerGrids.Add(playedGrid);
            draw.Gain = draw.Gain + 1f;
            await _unitOfWork.Complete();

            return playedGrid.AccessCode;
        }

    }
}
