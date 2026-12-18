using FortuneAPI.Models.Entities;
using FortuneAPI.Models.Enums;

namespace FortuneAPI.Services.Expenses
{
    public interface IExpenseRepository
    {
        #region GET
        Task<decimal> GetAllExpensesValueAsync();
        Task<decimal> GetExpensesValueAsync(ExpenseType? type, DateTime startDate, DateTime endDate);
        Task<decimal> GetExpensesValueByYearAsync(string year);
        Task<IEnumerable<Expense>> GetTopValueExpensesAsync();
        Task<(IEnumerable<Expense>,decimal totalValue)> GetExpensesAsync(ExpenseType? type, DateTime startDate, DateTime endDate);
        Task<Expense?> GetExpenseByIdAsync(long id);
        #endregion

        #region POST
        Task<Expense> AddExpenseAsync(Expense expense);
        #endregion

    }
}
