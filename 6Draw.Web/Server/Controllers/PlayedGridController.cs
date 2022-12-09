using _6Draw.Data;
using _6Draw.Data.Model;
using _6Draw.Services;
using _6Draw.Web.Shared;
using Microsoft.AspNetCore.Mvc;

namespace _6Draw.Web.Server.Controllers
{
    [ApiController]
    [Route("api/playedgrid")]
    public class PlayedGridController : ControllerBase
    {
        private readonly ILogger<PlayedGridController> _logger;
        private readonly IGridPlayedService _gridPlayedService;

        public PlayedGridController(ILogger<PlayedGridController> logger, IGridPlayedService gridPlayedService)
        {
            _logger = logger;
            _gridPlayedService = gridPlayedService;
        }


        [HttpGet("GetByAccessCode/{accessCode}")]
        public async Task<ActionResult<PlayedGridDTO>> GetByAccessCode(string accessCode, CancellationToken token)
        {
            var playedGridDTO = _gridPlayedService.GetPlayedGridByAccessCode(accessCode);

            if (playedGridDTO is null)
            {
                return BadRequest("Impossible to retrieve a Grid Played");
            }
            else
            {
                return await playedGridDTO;
            }
        }

        [HttpPost("Create")]
        public async Task<ActionResult<string>> Create([FromBody] string numbersPlayed, CancellationToken token)
        {
            var accessCode = await _gridPlayedService.CreatePlayedGrid(numbersPlayed);

            if (accessCode is null)
            {
                return BadRequest("Impossible to participate");
            }
            else
            {
                return accessCode;
            }
            
        }


    }
}