using quest_api.Dtos;
using quest_api.Models;

namespace quest_api.Services;

public interface IQuestServices
{
    Task<List<QuestDto>> GetAllQuestsAsync();
    Task<QuestDto?> GetQuestByIdAsync(int questId);
    Task<QuestDto> CreateQuestAsync(CreateQuestRequestDto quest);
    Task<bool> UpdateQuestAsync(int id, UpdateQuestRequestDto quest);
    Task<bool> UpdateQuesProgresstAsync(int id, UpdateQuestProgressRequestDto progress);
    Task<bool> DeleteQuestAsync(int questId);
}