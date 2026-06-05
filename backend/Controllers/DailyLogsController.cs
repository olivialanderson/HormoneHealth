using Microsoft.AspNetCore.Mvc;
using backend.Models;

namespace backend.Controllers;

[ApiController] // hanldes HTTP requests and returns JSON for APIs
[Route("api/[controller]")]
public class DailyLogsController : ControllerBase
{
    private static List<DailyLog> logs = new();

    [HttpGet]
    public ActionResult<List<DailyLog>> GetLogs()
    {
        return Ok(logs);
    }

    [HttpPost]
    public ActionResult<DailyLog> CreateLog(DailyLog log)
    {
        log.Id = logs.Count + 1; // Simple ID generation
        log.Date = DateTime.Now; // Set the date to now if not provided
        logs.Add(log);
        return Ok(log);
    }
}