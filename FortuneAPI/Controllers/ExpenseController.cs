using FortuneAPI.Models.Entities;
using FortuneAPI.Models.Enums;
using FortuneAPI.Services.Expenses;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FortuneAPI.Controllers
{
    [Route("api/expenses")]
    [ApiController]
    public class ExpenseController : ControllerBase
    {
        private readonly IExpenseRepository _expenseRepository;

        public ExpenseController(IExpenseRepository expenseRepository)
        {
            _expenseRepository = expenseRepository ?? throw new ArgumentNullException(nameof(expenseRepository));
        }

        [HttpGet]
        public  IActionResult GetExpenses()
        {
            return Ok();
        }
    }
}
