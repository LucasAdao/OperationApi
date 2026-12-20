using FortuneAPI.Models.Entities;

namespace FortuneAPI.Services.Earnings
{
    public interface IEarningRepository
    {
        #region GET

        #endregion

        #region POST
        Task<Earning> AddEarningAsync(Earning earning);
        #endregion
    }
}
