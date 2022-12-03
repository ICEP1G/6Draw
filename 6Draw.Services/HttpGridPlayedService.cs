using _6Draw.Data.Model;
using System;
using System.Collections.Generic;
using System.Linq;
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
            return new PlayedGrid[0] ;
        }
    }
}
