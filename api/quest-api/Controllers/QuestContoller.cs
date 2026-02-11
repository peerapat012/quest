using Microsoft.AspNetCore.Mvc;
using quest_api.Dtos;
using quest_api.Models;
using quest_api.Services;

namespace quest_api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class QuestContoller(IQuestServices services) : ControllerBase
{
    
    [HttpGet]
    public async Task<ActionResult<List<QuestModel>>> GetAll()
    {
        return Ok(await services.GetAllQuestsAsync());
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<QuestModel>> GetById(int id)
    {
        return Ok(await services.GetQuestByIdAsync(id));
    }

    [HttpPost]
    public async Task<ActionResult<QuestDto>> CreateQuest(CreateQuestRequestDto quest)
    {
        var createdQuest = await services.CreateQuestAsync(quest);
        return CreatedAtAction(nameof(GetById), new {id = createdQuest.Id},createdQuest);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult> UpdateQuest(int id, UpdateQuestRequestDto quest)
    {
        var updatedQuest = await services.UpdateQuestAsync(id, quest);
        return updatedQuest ? NoContent() : NotFound("Quest with the given id does not exist");
    }

    [HttpPut("{id}/progress")]
    public async Task<ActionResult> UpdateQuestProgress(int id, UpdateQuestProgressRequestDto progress)
    {
        var updatedQuest = await services.UpdateQuesProgresstAsync(id, progress);
        return updatedQuest ? NoContent() : NotFound("Quest with the given id does not exist");
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteById(int id)
    {
        return await services.DeleteQuestAsync(id) ? NoContent() : NotFound("Quest with the given id does not exist");
    }
}