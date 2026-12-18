using FortuneAPI.Models.Enums;

namespace FortuneAPI.Models.Dtos.Post
{
    public record ExpenseDtoForCreate(string Name, decimal Value, ExpenseType Type, string? description, DateTime? InclusionDate);
    
    
}
