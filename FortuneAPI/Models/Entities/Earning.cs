using FortuneAPI.Models.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace FortuneAPI.Models.Entities
{
    public class Earning
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long? Id { get; set; }
        [Required]
        [MaxLength(200)]
        public string Name { get; set; }
        [Required]
        public EarningClassification Classification { get; set; }
        [Required]
        public decimal Value { get; set; }
        [MaxLength(1000)]
        public string? Description { get; set; }
        public DateTime InclusionDate { get; set; }

    }
}