using BasketballLeagueBackend.Models;
using BasketballLeagueBackend.Data;
using BasketballLeagueBackend.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Data;

public class PlayerService : IPlayerService
{
    private readonly AppDbContext _context;

    public PlayerService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Player>> GetAllAsync()
    {
        return await _context.Players.ToListAsync();
    }

    public async Task<Player?> GetByIdAsync(int id)
    {
        return await _context.Players.FindAsync(id);
    }

    public async Task CreateAsync(Player player)
    {
        _context.Players.Add(player);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(int id, Player player)
    {
        var existingPlayer = await _context.Players.FindAsync(id);
        if(existingPlayer == null) return;

        existingPlayer.FirstName = player.FirstName;
        existingPlayer.LastName = player.LastName;
        existingPlayer.TeamId = player.TeamId;
        existingPlayer.Position = player.Position;
        existingPlayer.JerseyNumber = player.JerseyNumber;

        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var player = await _context.Players.FindAsync(id);
        if(player == null) return;

        _context.Players.Remove(player);
        await _context.SaveChangesAsync();
    }
}
