using _6Draw.Data;
using _6Draw.Data.Model;
using _6Draw.Web.Shared;
using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace _6Draw.Services
{
    public class HttpDrawService : IDrawService
    {
        private readonly HttpClient _httpClient;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        
        public HttpDrawService(HttpClient httpClient, IUnitOfWork unitOfWork, IMapper mapper)
        {
            _httpClient = httpClient;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }



        public async Task<DrawDTO> GetDraw(int id)
        {
            var draw = await _unitOfWork.Draws.Get(id);

            if (draw != null)
            {
                DrawDTO drawDTO = new()
                {
                    Id = draw.Id,
                    Date = draw.Date,
                    Gain = draw.Gain,
                    Numbers = draw.Numbers,
                };
                return drawDTO;
            }
            return default;
        }


        public async Task<DrawDTO> GetDrawByAccessCode(string accessCode)
        {
            var playedGird = _unitOfWork.PlayedGrids.FindBy(p => p.AccessCode == accessCode);
            var draw = _unitOfWork.Draws.FindBy(d => d.Id == playedGird.DrawId);

            if (draw != null)
            {
                DrawDTO drawDTO = new()
                {
                    Id = draw.Id,
                    Date = draw.Date,
                    Gain = draw.Gain,
                    Numbers = draw.Numbers,
                };
                return drawDTO;
            }
            return default;
        }


        public async Task<DrawDTO> GetTheLastDraw()
        {
            var draw = await _unitOfWork.Draws.GetLastDraw();

            if (draw != null)
            {
                DrawDTO drawDTO = new()
                {
                    Id = draw.Id,
                    Date = draw.Date,
                    Gain = draw.Gain,
                    Numbers = draw.Numbers,
                };
                return drawDTO;
            }
            return default;
        }



        public async Task CreateDraw()
        {
            Draw draw = new();
            _unitOfWork.Draws.Add(draw);
            await _unitOfWork.Complete();
        }

        public async Task<Draw> GetLastDrawWithoutAPI()
        {
            var draw = await _unitOfWork.Draws.GetLastDraw();
            return draw;
        }

    }
}
