using _6Draw.Data;
using _6Draw.Data.Model;
using _6Draw.Web.Shared;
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
        public HttpDrawService(HttpClient httpClient, IUnitOfWork unitOfWork)
        {
            _httpClient = httpClient;
            _unitOfWork = unitOfWork;
        }


        public async Task<DrawDTO> GetDraw(int id)
        {
            var draw = _unitOfWork.Draws.Get(id);

            if (draw != null)
            {
                DrawDTO drawDTO = new()
                {
                    Id= draw.Id,
                    Date= draw.Date,
                    Gain= draw.Gain,
                    Numbers= draw.Numbers,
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
            var draw = _unitOfWork.Draws.GetLastDraw();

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



        //public async Task<bool> CreateDraw(DrawDTO drawDTO)
        //{
        //    Draw draw = new();
        //    var jsonData = JsonSerializer.Serialize(draw);
        //    await _httpClient.PostAsJsonAsync("CreateDraw", draw);

        //}
    }
}
