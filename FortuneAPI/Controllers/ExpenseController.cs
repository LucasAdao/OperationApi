using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FortuneAPI.Controllers
{
    [Route("api/expenses")]
    [ApiController]
    public class ExpenseController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetExpenses()
        {
            return Ok();
        }
    }
}
