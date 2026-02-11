using quest_api.Models;

namespace quest_api.Dtos;

public class CreateQuestRequestDto
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int CurrentProgress { get; set; }
    public int TargetProgress { get; set; }
    public QuestStatus Status { get; set; } = QuestStatus.Ongoing;
    public int RewardGold { get; set; }
}