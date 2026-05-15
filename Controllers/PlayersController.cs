using EFCore_CodeFirst.Dto;
using EFCore_CodeFirst.Dto.Players;
using EFCore_CodeFirst.Services;
using Microsoft.AspNetCore.Mvc;

namespace EFCore_CodeFirst.Controllers
{
    // Slide 25 - Creating the API controller
    [Route("api/[controller]")]
    [ApiController]
    public class PlayersController : ControllerBase
    {
        private readonly IPlayerService _playerService;

        public PlayersController(IPlayerService playerService)
        {
            _playerService = playerService;
        }

        // GET: api/players?pageSize=10&pageNumber=1
        [HttpGet]
        public async Task<IActionResult> GetPlayersAsync([FromQuery] UrlQueryParameters urlQueryParameters)
        {
            var result = await _playerService.GetPlayersAsync(urlQueryParameters);
            return Ok(result);
        }

        // GET: api/players/5/detail
        [HttpGet("{id:long}/detail")]
        public async Task<IActionResult> GetPlayerDetailAsync(int id)
        {
            var result = await _playerService.GetPlayerDetailAsync(id);
            if (result == null)
                return NotFound(new { message = $"Player with id {id} not found." });

            return Ok(result);
        }

        // POST: api/players
        // Slide 24 - Implementing an HTTP POST endpoint
        [HttpPost]
        public async Task<IActionResult> PostPlayerAsync([FromBody] CreatePlayerRequest playerRequest)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            await _playerService.CreatePlayerAsync(playerRequest);
            return StatusCode(201);
        }

        // PUT: api/players/5
        [HttpPut("{id:long}")]
        public async Task<IActionResult> PutPlayerAsync(int id, [FromBody] UpdatePlayerRequest playerRequest)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var updated = await _playerService.UpdatePlayerAsync(id, playerRequest);
            if (!updated)
                return NotFound(new { message = $"Player with id {id} not found." });

            return NoContent();
        }

        // DELETE: api/players/5
        [HttpDelete("{id:long}")]
        public async Task<IActionResult> DeletePlayerAsync(int id)
        {
            var deleted = await _playerService.DeletePlayerAsync(id);
            if (!deleted)
                return NotFound(new { message = $"Player with id {id} not found." });

            return NoContent();
        }
    }
}
