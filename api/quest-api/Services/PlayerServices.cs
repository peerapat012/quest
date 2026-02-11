using Microsoft.EntityFrameworkCore;
using quest_api.Data;
using quest_api.Models;

namespace quest_api.Services;

public class PlayerServices(AppDbContext context) : IPlayerServices
{
    public async Task<Player?> GetPlayerByIdAsync(int id)
    {
        var player = await context.Players.Where(p => p.Id == id).Select(p => new Player
        {
            Id = p.Id,
            Name = p.Name,
            Level = p.Level,
            QuestCompleted = p.QuestCompleted,
            Gold = p.Gold,
        }).FirstOrDefaultAsync();

        return player;
    }
}