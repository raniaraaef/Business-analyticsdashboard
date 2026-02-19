using Microsoft.AspNetCore.Mvc;
using BusinessDashboardAPI.Services;

namespace BusinessDashboardAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class KPIController : ControllerBase
{
    private readonly DataService _dataService;

    public KPIController(DataService dataService)
    {
        _dataService = dataService;
    }

    [HttpGet]
    public ActionResult<object> GetKPIs([FromQuery] string period = "month")
    {
        try
        {
            var kpi = _dataService.GetKPIs(period);
            return Ok(kpi);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = ex.Message });
        }
    }
}
