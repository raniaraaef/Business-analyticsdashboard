using Microsoft.AspNetCore.Mvc;
using BusinessDashboardAPI.Services;

namespace BusinessDashboardAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SalesController : ControllerBase
{
    private readonly DataService _dataService;

    public SalesController(DataService dataService)
    {
        _dataService = dataService;
    }

    [HttpGet]
    public ActionResult<object> GetSales([FromQuery] string? period = null, [FromQuery] int page = 1, [FromQuery] int pageSize = 10)
    {
        try
        {
            var response = _dataService.GetSales(period, page, pageSize);
            return Ok(response);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = ex.Message });
        }
    }

    [HttpGet("revenue")]
    public ActionResult<object> GetRevenueData([FromQuery] string period = "month")
    {
        try
        {
            var data = _dataService.GetRevenueData(period);
            return Ok(data);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = ex.Message });
        }
    }

    [HttpGet("categories")]
    public ActionResult<object> GetCategoryData()
    {
        try
        {
            var data = _dataService.GetCategoryData();
            return Ok(data);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = ex.Message });
        }
    }
}
