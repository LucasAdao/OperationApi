using FortuneAPI.DbContexts;
using FortuneAPI.Models.Entities;
using FortuneAPI.Models.Enums;
using FortuneAPI.Models.Pagination;
using Microsoft.EntityFrameworkCore;

namespace FortuneAPI.Services.Expenses
{
    public class ExpenseRepository : IExpenseRepository
    {
        public readonly OperationContext _context;
        public ExpenseRepository(OperationContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public async Task<Expense> AddExpenseAsync(Expense expense)
        {
            await _context.Expenses.AddAsync(expense);
            await _context.SaveChangesAsync();
            return expense;
        }

        public async Task<decimal> GetAllExpensesValueAsync()
        {
            return await _context.Expenses.SumAsync(e => e.Value);
        }

        public async Task<PagedList<Expense>> GetExpensesAsync(ExpenseType? type, DateTime startDate, DateTime endDate, int pageNumber, int pageSize)
        {
            var query = _context.Expenses
                .Where(e => (type == null || e.Type == type.Value)
                    && e.InclusionDate >= startDate
                    && e.InclusionDate <= endDate)
                .OrderByDescending(e => e.InclusionDate)
                .ThenByDescending(e => e.Id);

            return await PagedList<Expense>.CreateAsync(query, pageNumber, pageSize);
        }

        public async Task<decimal> GetExpensesValueAsync(ExpenseType? type, DateTime startDate, DateTime endDate)
        {
            decimal value;

            if (type is null)
            {
                value = await _context.Expenses
                    .Where(e => e.InclusionDate >= startDate && e.InclusionDate <= endDate)
                    .SumAsync(e => e.Value);
            }
            else 
            {
                value = await _context.Expenses
                    .Where(e => e.Type == type && e.InclusionDate >= startDate && e.InclusionDate <= endDate)
                    .SumAsync(e => e.Value);
            }
            
            return value;
        }

        public async Task<decimal> GetExpensesValueByYearAsync(string year)
        {
            return await _context.Expenses
                .Where(e => e.InclusionDate.Year.ToString() == year)
                .SumAsync(e => e.Value);
        }

        public async Task<Expense?> GetExpenseByIdAsync(long id)
        {
            return await _context.Expenses.FindAsync(id);
        }

        public async Task<IEnumerable<Expense>> GetTopValueExpensesAsync()
        {
            return await _context.Expenses
                .OrderByDescending(e => e.Value)
                .Take(10)
                .ToListAsync();
        }
    }
}
