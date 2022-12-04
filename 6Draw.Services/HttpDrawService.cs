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
        public HttpDrawService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }


        public async Task<Draw[]> GetDraw(int id)
        {
            var response = await _httpClient.GetAsync("GetById");

            if (response.IsSuccessStatusCode)
            {
                var jsonData = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<Draw[]>(jsonData);
            }
            return new Draw[0];
        }


        public async Task<Draw[]> GetDrawByAccessCode(string accessCode)
        {
            var response = await _httpClient.GetAsync("GetByAccessCode");

            if (response.IsSuccessStatusCode)
            {
                var jsonData = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<Draw[]>(jsonData);
            }
            return new Draw[0];
        }


        public async Task CreateDraw()
        {
            Draw draw = new();
            var jsonData = JsonSerializer.Serialize(draw);
            await _httpClient.PostAsJsonAsync("CreateDraw", draw);

        }
    }
}
