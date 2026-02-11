using quest_api.Models;

namespace quest_api.Services;

public interface IPlayerServices
{
    Task<Player?> GetPlayerByIdAsync(int id);
}