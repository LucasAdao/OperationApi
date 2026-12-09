using FortuneAPI.Models.Entities;

namespace FortuneAPI.Services.Earnings
{
    public interface IEarningRepository
    {
        #region POST
        Task<Earning> AddEarningAsync(Earning earning);
        #endregion
    }
}
