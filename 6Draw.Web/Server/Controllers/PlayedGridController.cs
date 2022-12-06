using _6Draw.Data;
using _6Draw.Data.Model;
using _6Draw.Web.Shared;
using Microsoft.AspNetCore.Mvc;

namespace _6Draw.Web.Server.Controllers
{
    [ApiController]
    [Route("api/playedgrid")]
    public class PlayedGridController : ControllerBase
    {
        private readonly ILogger<PlayedGridController> _logger;
        private readonly IUnitOfWork _unitOfWork;

        public PlayedGridController(ILogger<PlayedGridController> logger, IUnitOfWork unitOfWork)
        {
            _logger = logger;
            _unitOfWork = unitOfWork;
        }


        [HttpGet]
        public async Task<PlayedGrid> GetByAccessCode(string accessCode)
        {
            var playedGrid = _unitOfWork.PlayedGrids.FindBy(p => p.AccessCode == accessCode);

            return playedGrid;
        }

        [HttpPost]
        public async Task<ActionResult> CreatePlayedGrid(PlayedGridDTO playedGridDTO)
        {
            try
            {
                if (playedGridDTO == null)
                {
                    return BadRequest("Owner object is null");
                }
                else if (!ModelState.IsValid)
                {
                    return BadRequest("Invalid model object");
                }
                else
                {
                    PlayedGrid playedGrid = new(playedGridDTO.Numbers)
                    {
                        DrawId = playedGridDTO.DrawId,
                        Draw = _unitOfWork.Draws.Get(playedGridDTO.DrawId),
                    };
                    _unitOfWork.PlayedGrids.Add(playedGrid);
                    await _unitOfWork.Complete();

                    return Ok();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Something went wrong when creating a PlayedGrid object {ex}");
                return StatusCode(500, "Internal server error");
            }
            
        }


    }
}