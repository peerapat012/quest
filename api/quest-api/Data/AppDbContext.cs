using Microsoft.EntityFrameworkCore;
using quest_api.Models;

namespace quest_api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<QuestModel> Quests => Set<QuestModel>();
    public DbSet<Player> Players => Set<Player>();
}