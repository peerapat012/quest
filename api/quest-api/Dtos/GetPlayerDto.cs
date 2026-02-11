namespace quest_api.Dtos;

public class GetPlayerDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Level { get; set; }
    public int QuestCompleted { get; set; }
    public int Gold { get; set; }
}