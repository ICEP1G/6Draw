using _6Draw.Data;
using _6Draw.Data.Model;
using _6Draw.Web.Shared;
using Microsoft.AspNetCore.Mvc;

namespace _6Draw.Web.Server.Controllers
{
    [ApiController]
    [Route("api/draw")]
    public class DrawController : ControllerBase
    {
        private readonly ILogger<PlayedGridController> _logger;
        private readonly IUnitOfWork _unitOfWork;

        public DrawController(ILogger<PlayedGridController> logger, IUnitOfWork unitOfWork)
        {
            _logger = logger;
            _unitOfWork = unitOfWork;
        }


        [HttpGet]
        public async Task<ActionResult<Draw>> GetById(int id)
        {
            var draw = _unitOfWork.Draws.Get(id);

            if (draw == null)
            {
                return BadRequest("AccessCode doesn't exist");
            }
            else
            {
                return draw;
            }
        }

        [HttpGet("GetByAccessCode/{accessCode}")]
        public async Task<ActionResult<Draw>> GetByAccessCode(string accessCode)
        {
            var draw = _unitOfWork.Draws.FindBy(d => d.PlayerGrids.Any(p => p.AccessCode == accessCode));

            if (draw == null)
            {
                return BadRequest("AccessCode doesn't exist");
            }
            else
            {
                return draw;
            }
        }


        [HttpGet("GetLastDraw")]
        public async Task<ActionResult<DrawDTO>> GetLastDraw()
        {
            var draw = _unitOfWork.Draws.GetLastDraw();
            if (draw == null)
            {
                return BadRequest("AccessCode doesn't exist");
            }
            else
            {
                DrawDTO drawDTO = new DrawDTO()
                {
                    Id = draw.Id,
                    Date = draw.Date,
                    Gain = draw.Gain,
                    Numbers = draw.Numbers,
                };
                return drawDTO;
            }
        }

        [HttpPost]
        public async Task<ActionResult<Draw>> CreateDraw(Draw draw)
        {
            try
            {
                _unitOfWork.Draws.Add(draw);
                await _unitOfWork.Complete();

                return Ok(draw);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Something went wrong when creating a Draw object : {ex}");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpPatch]
        public async Task<ActionResult<Draw>> UpdateDraw(Draw draw)
        {
            try
            {
                await _unitOfWork.Complete();

                return Ok(draw);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Something went wrong when updating a Draw object : {ex}");
                return StatusCode(500, "Internal server error");
            }
        }

    }
}
