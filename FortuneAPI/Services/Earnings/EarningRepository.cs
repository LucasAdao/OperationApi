using FortuneAPI.DbContexts;
using FortuneAPI.Models.Entities;

namespace FortuneAPI.Services.Earnings
{
    public class EarningRepository : IEarningRepository
    {
        private readonly OperationContext _context;

        public EarningRepository(OperationContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }
        public async Task<Earning> AddEarningAsync(Earning earning)
        {
            await _context.Earnings.AddAsync(earning);
            await _context.SaveChangesAsync();
            return earning;
        }
    }
}
