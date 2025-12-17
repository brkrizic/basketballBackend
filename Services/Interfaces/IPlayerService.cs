namespace BasketballLeagueBackend.Services.Interfaces;

using BasketballLeagueBackend.Models;
public interface IPlayerService
{
    Task<IEnumerable<Player>> GetAllAsync();
    Task<Player?> GetByIdAsync(int id);
    Task CreateAsync(Player player);
    Task UpdateAsync(int id, Player player);
    Task DeleteAsync(int id);
}
