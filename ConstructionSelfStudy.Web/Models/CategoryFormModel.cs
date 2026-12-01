using System.ComponentModel.DataAnnotations;

namespace ConstructionSelfStudy.Web.Models
{
    public class CategoryFormModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Името е задължително.")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Името трябва да е между 2 и 50 символа.")]
        [Display(Name = "Име")]
        public string Name { get; set; } = null!;

        [StringLength(500, ErrorMessage = "Описанието може да е до 500 символа.")]
        [Display(Name = "Описание")]
        public string? Description { get; set; }
    }
}