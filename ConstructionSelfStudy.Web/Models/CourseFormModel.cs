using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ConstructionSelfStudy.Web.Models
{
    public class CourseFormModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Заглавието е задължително.")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "Заглавието трябва да е между 3 и 100 символа.")]
        [Display(Name = "Заглавие")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Описанието е задължително.")]
        [StringLength(2000, MinimumLength = 10, ErrorMessage = "Описанието трябва да е между 10 и 2000 символа.")]
        [Display(Name = "Описание")]
        public string Description { get; set; } = string.Empty;

        [Range(1, 3, ErrorMessage = "Избери ниво на трудност.")]
        [Display(Name = "Трудност")]
        public int Difficulty { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Избери категория.")]
        [Display(Name = "Категория")]
        public int CategoryId { get; set; }

        [ValidateNever]
        public IEnumerable<SelectListItem> Categories { get; set; } = new List<SelectListItem>();
    }
}