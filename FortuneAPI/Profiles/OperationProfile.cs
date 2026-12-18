using AutoMapper;

namespace FortuneAPI.Profiles
{
    public class OperationProfile : Profile
    {
        public OperationProfile()
        {
            CreateMap<Models.Entities.Expense, Models.Dtos.Get.ExpenseDto>();
            CreateMap<Models.Dtos.Post.ExpenseDtoForCreate, Models.Entities.Expense>()
                .ForMember(dest => dest.InclusionDate, opt => opt.MapFrom(src => src.InclusionDate ?? DateTime.Now));
        }
    }
}
