using Microsoft.AspNetCore.Mvc;
using BusinessDashboardAPI.Services;

namespace BusinessDashboardAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CustomersController : ControllerBase
{
    private readonly DataService _dataService;

    public CustomersController(DataService dataService)
    {
        _dataService = dataService;
    }

    [HttpGet]
    public ActionResult<object> GetCustomers([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
    {
        try
        {
            var response = _dataService.GetCustomers(page, pageSize);
            return Ok(response);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = ex.Message });
        }
    }
}
