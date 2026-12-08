using FortuneAPI.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace FortuneAPI.DbContexts
{
    public class OperationContext : DbContext
    {
        public DbSet<Earning> Earnings { get; set; }
        public DbSet<Expense> Expenses { get; set; }

        public OperationContext(DbContextOptions<OperationContext> options): base(options)
        {
        }
    }
}
