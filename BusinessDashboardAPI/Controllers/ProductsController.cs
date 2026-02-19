using Microsoft.AspNetCore.Mvc;
using BusinessDashboardAPI.Services;

namespace BusinessDashboardAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly DataService _dataService;

    public ProductsController(DataService dataService)
    {
        _dataService = dataService;
    }

    [HttpGet]
    public ActionResult<object> GetProducts([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
    {
        try
        {
            var response = _dataService.GetProducts(page, pageSize);
            return Ok(response);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = ex.Message });
        }
    }
}
