using AutoMapper;
using FortuneAPI.Models.Dtos.Get;
using FortuneAPI.Models.Dtos.Post;
using FortuneAPI.Models.Entities;
using FortuneAPI.Models.Enums;
using FortuneAPI.Models.Pagination;
using FortuneAPI.Services.Expenses;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace FortuneAPI.Controllers
{
    [Route("api/expenses")]
    [ApiController]
    public class ExpenseController : ControllerBase
    {
        private readonly IExpenseRepository _expenseRepository;
        private readonly IMapper _mapper;

        public ExpenseController(IExpenseRepository expenseRepository, IMapper mapper)
        {
            _expenseRepository = expenseRepository ?? throw new ArgumentNullException(nameof(expenseRepository));
            _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        }

        [HttpGet("topexpenses")]
        public async Task<ActionResult<IEnumerable<ExpenseDto>>> GetTopValueExpenses()
        {
            var expenses = await _expenseRepository.GetTopValueExpensesAsync();
            return Ok(_mapper.Map<IEnumerable<ExpenseDto>>(expenses));
        }

        [HttpGet("totalvalue")]
        public async Task<ActionResult<decimal>> GetAllExpensesValue()
        {
            try
            {
                var totalValue = await _expenseRepository.GetAllExpensesValueAsync();
                return Ok(totalValue);
            }
            catch (Exception ex)
            {
                return NotFound("Não existem despesas cadastradas");
            }
        }

        [HttpGet("valuebyperiod")]
        public async Task<ActionResult<decimal>> GetExpensesValue([FromQuery] ExpenseType? type,[FromQuery] DateTime startDate,[FromQuery] DateTime endDate)
        {
            try
            {
                var totalValue = await _expenseRepository.GetExpensesValueAsync(type, startDate, endDate);
                return Ok(totalValue);
            }
            catch (Exception ex)
            {
                return NotFound("Não existem despesas cadastradas nesse período");
            }
        }

        [HttpGet("expensesbyperiod")]
        public async Task<ActionResult<IEnumerable<ExpenseDto>>> GetExpenses(
            [FromQuery] ExpenseType? type,
            [FromQuery] DateTime startDate,
            [FromQuery] DateTime endDate,
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10)
        {
            if (startDate > endDate)
            {
                return BadRequest("A data de início não pode ser maior que a data de fim.");
            }

            if (pageNumber < 1 || pageSize < 1 || pageSize > 100)
            {
                return BadRequest("A página deve ser maior que zero e o tamanho deve estar entre 1 e 100.");
            }

            if ((long)(pageNumber - 1) * pageSize > int.MaxValue)
            {
                return BadRequest("O número da página é muito alto.");
            }

            var expenses = await _expenseRepository.GetExpensesAsync(type, startDate, endDate, pageNumber, pageSize);
            Response.Headers["X-Pagination"] = JsonSerializer.Serialize(expenses.Metadata);

            return Ok(_mapper.Map<IEnumerable<ExpenseDto>>(expenses.Items));
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<ExpenseDto>> GetExpenseById(long id)
        {
            var expense = await _expenseRepository.GetExpenseByIdAsync(id);
            if (expense is null)
            {
                return NotFound("Despesa não encontrada.");
            }
            return Ok(_mapper.Map<ExpenseDto>(expense));
        }

        [HttpPost]
        public async Task<ActionResult> AddExpense([FromBody] ExpenseDtoForCreate expenseDto)
        {
            var expense = _mapper.Map<Expense>(expenseDto);
            await _expenseRepository.AddExpenseAsync(expense);
            return Created();
        }
    }
}
