using FortuneAPI.Models.Entities;
using FortuneAPI.Models.Enums;
using FortuneAPI.Models.Pagination;

namespace FortuneAPI.Services.Expenses
{
    public interface IExpenseRepository
    {
        #region GET
        Task<decimal> GetAllExpensesValueAsync();
        Task<decimal> GetExpensesValueAsync(ExpenseType? type, DateTime startDate, DateTime endDate);
        Task<decimal> GetExpensesValueByYearAsync(string year);
        Task<IEnumerable<Expense>> GetTopValueExpensesAsync();
        Task<PagedList<Expense>> GetExpensesAsync(ExpenseType? type, DateTime startDate, DateTime endDate, int pageNumber, int pageSize);
        Task<Expense?> GetExpenseByIdAsync(long id);
        #endregion

        #region POST
        Task<Expense> AddExpenseAsync(Expense expense);
        #endregion

    }
}
