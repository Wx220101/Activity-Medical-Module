using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class HealthMonitoringController : ControllerBase
{
    private readonly MedicalRepository _repo;
    public HealthMonitoringController(MedicalRepository repo) => _repo = repo;

    [HttpPost("Report")] public IActionResult Report(HealthMonitoringRecord r) { _repo.ReportHealth(r); return Ok(); }
    [HttpGet("Alerts/{elderlyId}")] public IActionResult Alerts(int elderlyId) => Ok(_repo.GetAlerts(elderlyId));
}