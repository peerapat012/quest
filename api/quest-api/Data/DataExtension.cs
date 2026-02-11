using Microsoft.EntityFrameworkCore;
using quest_api.Models;

namespace quest_api.Data;

public static class DataExtension
{
    public static void MigrateDatabase(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        dbContext.Database.Migrate();
    }

    public static void AddQuestDb(this WebApplicationBuilder builder)
    {
        var connectionString = builder.Configuration.GetConnectionString("Quest");
        builder.Services.AddSqlite<AppDbContext>(
            connectionString,
            optionsAction: options => options.UseSeeding((context, _) =>
            {
                if (!context.Set<QuestModel>().Any())
                {
                    context.Set<QuestModel>().AddRange(
                        new QuestModel
                        {
                            Id = 1,
                            Title = "First Blood",
                            Description = "Defeat 5 enemies",
                            CurrentProgress = 0,
                            TargetProgress = 5,
                            Status = QuestStatus.Ongoing,
                            RewardGold = 50
                        },
                        new QuestModel
                        {
                            Id = 2,
                            Title = "Monster Hunter",
                            Description = "Defeat 20 enemies",
                            CurrentProgress = 10,
                            TargetProgress = 20,
                            Status = QuestStatus.Ongoing,
                            RewardGold = 150
                        },
                        new QuestModel
                        {
                            Id = 3,
                            Title = "Dungeon Explorer",
                            Description = "Clear 3 dungeons",
                            CurrentProgress = 3,
                            TargetProgress = 3,
                            Status = QuestStatus.Completed,
                            RewardGold = 200
                        },
                        new QuestModel
                        {
                            Id = 4,
                            Title = "Daily Login",
                            Description = "Login to the game once",
                            CurrentProgress = 1,
                            TargetProgress = 1,
                            Status = QuestStatus.Claimed,
                            RewardGold = 20
                        },
                        new QuestModel
                        {
                            Id = 5,
                            Title = "Treasure Seeker",
                            Description = "Open 5 treasure chests",
                            CurrentProgress = 2,
                            TargetProgress = 5,
                            Status = QuestStatus.Ongoing,
                            RewardGold = 100
                        },
                        new QuestModel
                        {
                            Id = 6,
                            Title = "Elite Slayer",
                            Description = "Defeat 3 elite monsters",
                            CurrentProgress = 3,
                            TargetProgress = 3,
                            Status = QuestStatus.Completed,
                            RewardGold = 300
                        },
                        new QuestModel
                        {
                            Id = 7,
                            Title = "Gold Collector",
                            Description = "Collect 1,000 gold",
                            CurrentProgress = 650,
                            TargetProgress = 1000,
                            Status = QuestStatus.Ongoing,
                            RewardGold = 120
                        },
                        new QuestModel
                        {
                            Id = 8,
                            Title = "Arena Challenger",
                            Description = "Win 5 arena matches",
                            CurrentProgress = 5,
                            TargetProgress = 5,
                            Status = QuestStatus.Completed,
                            RewardGold = 180
                        },
                        new QuestModel
                        {
                            Id = 9,
                            Title = "Skill Master",
                            Description = "Use skills 30 times",
                            CurrentProgress = 30,
                            TargetProgress = 30,
                            Status = QuestStatus.Claimed,
                            RewardGold = 90
                        },
                        new QuestModel
                        {
                            Id = 10,
                            Title = "Weekly Hero",
                            Description = "Complete 10 quests",
                            CurrentProgress = 7,
                            TargetProgress = 10,
                            Status = QuestStatus.Ongoing,
                            RewardGold = 250
                        });
                    context.SaveChanges();
                }
            })
        );
    }

    public static void AddPlayerDb(this WebApplicationBuilder builder)
    {
        var connectionString = builder.Configuration.GetConnectionString("Quest");
        builder.Services.AddSqlite<AppDbContext>(
            connectionString,
            optionsAction: options => options.UseSeeding((context, _) =>
            {
                if (!context.Set<Player>().Any())
                {
                    context.Set<Player>().AddRange(
                        new Player
                        {
                            Id = 1,
                            Name = "Jack",
                            Level = 1,
                            QuestCompleted = 0,
                            Gold = 0
                        });
                    context.SaveChanges();
                }
            })
        );
    }
}