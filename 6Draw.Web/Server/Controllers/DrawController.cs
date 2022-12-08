using _6Draw.Data;
using _6Draw.Data.Model;
using _6Draw.Services;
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
        private readonly IDrawService _drawService;

        public DrawController(ILogger<PlayedGridController> logger, IUnitOfWork unitOfWork, IDrawService drawService)
        {
            _logger = logger;
            _unitOfWork = unitOfWork;
            _drawService = drawService;
        }


        [HttpGet("GetById/{id}")]
        public async Task<ActionResult<DrawDTO>> GetById(int id)
        {
            var drawDTO = _drawService.GetDraw(id);

            if (drawDTO == null)
            {
                return BadRequest("This Draw doesn't exist");
            }
            else
            {
                return await drawDTO;
            }
        }

        [HttpGet("GetByAccessCode/{accessCode}")]
        public async Task<ActionResult<DrawDTO>> GetByAccessCode(string accessCode)
        {
            var drawDTO = _drawService.GetDrawByAccessCode(accessCode);

            if (drawDTO == null)
            {
                return BadRequest("AccessCode doesn't exist");
            }
            else
            {
                return await drawDTO;
            }
        }


        [HttpGet("GetLastDraw")]
        public async Task<ActionResult<DrawDTO>> GetLastDraw(CancellationToken token)
        {
            var drawDTO = _drawService.GetTheLastDraw();

            if (drawDTO == null)
            {
                return BadRequest("The last Draw doesn't exist");
            }
            else
            {
                return await drawDTO;
            }
        }

        //[HttpPost]
        //public async Task<ActionResult<bool>> CreateDraw(DrawDTO drawDTO)
        //{
        //    try
        //    {
        //        _drawService
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError($"Something went wrong when creating a Draw object : {ex}");
        //        return StatusCode(500, "Internal server error");
        //    }
        //}


    }
}
