using FortuneAPI.Models.Enums;

namespace FortuneAPI.Models.Dtos.Get
{
    public record ExpenseDto(long Id, string Name, decimal Value, ExpenseType Type, string? Description, DateTime InclusionDate);
    
}
