using Microsoft.AspNetCore.Mvc;
using System;

[ApiController]
[Route("api/[controller]")]
public class VoiceReminderController : ControllerBase
{
    private readonly MedicalRepository _repo;
    public VoiceReminderController(MedicalRepository repo) => _repo = repo;

    // POST: api/VoiceReminder
    [HttpPost]
    public IActionResult Add([FromBody] VoiceAssistantReminder r)
    {
        if (r == null) return BadRequest("请求体不能为空。");
        if (r.ElderlyId <= 0) return BadRequest("ElderlyId 必填且需为正数。");

        // 非可空 DateTime 的处理方式：未传时 JSON 反序列化会给 default 值
        var reminderTime = (r.ReminderTime == default(DateTime)) ? DateTime.Now : r.ReminderTime;

        var rows = _repo.AddReminder(r.ElderlyId, reminderTime, r.OrderId);
        return Ok(new { inserted = rows });
    }

    // PUT: api/VoiceReminder/{id}/confirm
    [HttpPut("{id:long}/confirm")]
    public IActionResult Confirm(long id)
    {
        var rows = _repo.ConfirmReminder(id);
        if (rows == 0) return NotFound($"Reminder {id} 不存在。");
        return NoContent();
    }

    // GET: api/VoiceReminder/by-elder/{elderlyId}
    [HttpGet("by-elder/{elderlyId:int}")]
    public IActionResult GetByElder(int elderlyId)
        => Ok(_repo.GetReminders(elderlyId));
}
