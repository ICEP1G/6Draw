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
            var playedGrid = _unitOfWork.PlayedGrids.FindBy(p => p.AccessCode == accessCode);

            PlayedGridDTO playedGridDTO = new()
            {
                Id= playedGrid.Id,
                AccessCode= accessCode,
                Numbers = playedGrid.Numbers,
            };

            return playedGridDTO;
        }

        public async Task<PlayedGridDTO> CreatePlayedGrid(PlayedGridDTO playedGridDTO)
        {
            Draw draw = _unitOfWork.Draws.GetLastDraw();

            PlayedGrid playedGrid = new(playedGridDTO.Numbers)
            {
                DrawId = draw.Id,
            };
            _unitOfWork.PlayedGrids.Add(playedGrid);
            await _unitOfWork.Complete();

            PlayedGridDTO wholePlayerGridDTO = new()
            {
                Id= playedGrid.Id,
                AccessCode = playedGrid.AccessCode,
                Numbers = playedGrid.Numbers,
                DrawId = draw.Id,
            };

            return wholePlayerGridDTO;
        }

    }
}
