using _6Draw.Data.Model;

namespace _6Draw.Services
{
    public interface IGridPlayedService
    {
        public Task<PlayedGrid[]> GetPlayedGrid(string accessCode);
    }
}