using BasketballLeagueBackend.Models;
using BasketballLeagueBackend.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BasketballLeagueBackend.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class PlayerController : ControllerBase
    {
        private readonly IPlayerService _playerService;

        public PlayerController(IPlayerService playerService)
        {
            _playerService = playerService;
        }

        // GET: api/player
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Player>>> GetAll()
        {
            var players = await _playerService.GetAllAsync();
            return Ok(players);
        }

        // GET: api/player/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<Player>> GetById(int id)
        {
            var player = await _playerService.GetByIdAsync(id);
            if (player == null) return NotFound();
            return Ok(player);
        }

        // POST: api/player
        [HttpPost]
        public async Task<ActionResult> Create([FromBody] Player player)
        {
            await _playerService.CreateAsync(player);
            return CreatedAtAction(nameof(GetById), new { id = player.Id }, player);
        }

        // PUT: api/player/{id}
        [HttpPut("{id}")]
        public async Task<ActionResult> Update(int id, [FromBody] Player player)
        {
            var existingPlayer = await _playerService.GetByIdAsync(id);
            if (existingPlayer == null) return NotFound();

            await _playerService.UpdateAsync(id, player);
            return NoContent();
        }

        // DELETE: api/player/{id}
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            var existingPlayer = await _playerService.GetByIdAsync(id);
            if (existingPlayer == null) return NotFound();

            await _playerService.DeleteAsync(id);
            return NoContent();
        }
    }
}