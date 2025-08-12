using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class ActivityParticipationController : ControllerBase
{
    private readonly ActivityParticipationRepository _repo;
    public ActivityParticipationController(ActivityParticipationRepository repo) => _repo = repo;

    [HttpPost] public IActionResult Register(ActivityParticipation ap) { _repo.Register(ap); return Ok(); }
    [HttpPut("SignIn")] public IActionResult SignIn(int elderlyId, int activityId) { _repo.SignIn(elderlyId, activityId); return Ok(); }
    [HttpGet("ByActivity/{activityId}")] public IActionResult GetByActivity(int activityId) => Ok(_repo.GetByActivity(activityId));
    [HttpGet("ByElder/{elderlyId}")] public IActionResult GetByElder(int elderlyId) => Ok(_repo.GetByElder(elderlyId));
}