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
        public HttpGridPlayedService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }


        public async Task<PlayedGrid[]> GetPlayedGrid(string accessCode)
        {
            var response = await _httpClient.GetAsync("PlayedGrid");

            if (response.IsSuccessStatusCode)
            {
                var jsonData = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<PlayedGrid[]>(jsonData);
            }
            return new PlayedGrid[0];
        }

        public async Task CreatePlayedGrid(string numbersPlayed)
        {
            
            DrawDTO[]? drawDTO = await _httpClient.GetFromJsonAsync<DrawDTO[]>("api/draw/GetLastDraw");

            //if (drawDTO != null)
            //{
            //    PlayedGridDTO playedGridDTO = new()
            //    {
            //        Numbers = numbersPlayed,
            //        DrawId = drawDTO.
            //    };

            //    var response = await _httpClient.PostAsJsonAsync("api/playedgrid", playedGridDTO);
            //    if (response.IsSuccessStatusCode)
            //    {
            //        var jsonData = await response.Content.ReadAsStringAsync();
                   
            //    }

            //    //var jsonDataPost = JsonSerializer.Serialize(playedGrid);
            //    //await _httpClient.PostAsJsonAsync("CreatePlayedGrid", jsonDataPost);
            //}
        }

    }
}
