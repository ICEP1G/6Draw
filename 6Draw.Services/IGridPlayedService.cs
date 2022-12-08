using _6Draw.Data.Model;
using _6Draw.Web.Shared;

namespace _6Draw.Services
{
    public interface IGridPlayedService
    {
        /// <summary>
        /// Return an instance of a Data Transfert Object PlayedGrid by his AccessCode
        /// </summary>
        /// <param name="accessCode"></param>
        /// <returns></returns>
        public Task<PlayedGridDTO> GetPlayedGridByAccessCode(string accessCode);

        /// <summary>
        /// Retrieve the numbers played from a played grid to create a real object PlayedGrid and return his AccessCode
        /// </summary>
        /// <param name="numbersPlayed"></param>
        /// <returns></returns>
        public Task<PlayedGridDTO> CreatePlayedGrid(PlayedGridDTO playedGridDTO);
    }
}