using Microsoft.EntityFrameworkCore;
using quest_api.Data;
using quest_api.Dtos;
using quest_api.Models;
using System.Linq;

namespace quest_api.Services;

public class QuestServices(AppDbContext context) : IQuestServices
{
    public async Task<List<QuestDto>> GetAllQuestsAsync()
    {
        var getQuests = await context.Quests.Select(x => new QuestDto
        {
            Id = x.Id,
            Title = x.Title,
            Description = x.Description,
            CurrentProgress = x.CurrentProgress,
            TargetProgress = x.TargetProgress,
            Status = x.Status,
            RewardGold = x.RewardGold,
        }).ToListAsync();
        return getQuests;
    }

    public async Task<QuestDto?> GetQuestByIdAsync(int questId)
    {
        var quest = await context.Quests.Where(q => q.Id == questId).Select(q => new QuestDto
        {
            Id = q.Id,
            Title = q.Title,
            Description = q.Description,
            CurrentProgress = q.CurrentProgress,
            TargetProgress = q.TargetProgress,
            Status = q.Status,
            RewardGold = q.RewardGold,
        }).FirstOrDefaultAsync();
        return quest;
    }

    public async Task<QuestDto> CreateQuestAsync(CreateQuestRequestDto quest)
    {
        var newQuest = new QuestModel
        {
            Title = quest.Title,
            Description = quest.Description,
            CurrentProgress = quest.CurrentProgress,
            TargetProgress = quest.TargetProgress,
            Status = quest.Status,
            RewardGold = quest.RewardGold,
        };
        context.Quests.Add(newQuest);
        await context.SaveChangesAsync();
        return new QuestDto
        {
            Id = newQuest.Id,
            Title = newQuest.Title,
            Description = newQuest.Description,
            CurrentProgress = newQuest.CurrentProgress,
            TargetProgress = newQuest.TargetProgress,
            Status = newQuest.Status,
            RewardGold = newQuest.RewardGold,
        };
    }

    public async Task<bool> UpdateQuestAsync(int id, UpdateQuestRequestDto quest)
    {
        var exitQuest = context.Quests.FirstOrDefault(q => q.Id == id);
        if (exitQuest == null) return false;

        exitQuest.Title = quest.Title;
        exitQuest.Description = quest.Description;
        exitQuest.CurrentProgress = quest.CurrentProgress;
        exitQuest.TargetProgress = quest.TargetProgress;
        exitQuest.Status = quest.Status;
        exitQuest.RewardGold = quest.RewardGold;

        await context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> UpdateQuesProgresstAsync(int id, UpdateQuestProgressRequestDto progress)
    {
        var exitQuest = context.Quests.FirstOrDefault(q => q.Id == id);
        if (exitQuest == null) return false;

        exitQuest.CurrentProgress = progress.Progress;

        await context.SaveChangesAsync();

        return true;
    }

    public async Task<bool> DeleteQuestAsync(int questId)
    {
        var exitQuest = context.Quests.FirstOrDefault(q => q.Id == questId);
        if (exitQuest == null) return false;
        
        context.RemoveRange(exitQuest);
        
        await context.SaveChangesAsync();
        
        return true;
    }
}