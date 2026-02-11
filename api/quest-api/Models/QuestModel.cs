namespace quest_api.Models;

public class QuestModel
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int CurrentProgress { get; set; }
    public int TargetProgress { get; set; }
    public QuestStatus Status { get; set; } = QuestStatus.Ongoing;
    public int RewardGold { get; set; }
}

public enum QuestStatus
{
    Ongoing,
    Completed,
    Claimed,
}