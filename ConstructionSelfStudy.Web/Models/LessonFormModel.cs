using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace ConstructionSelfStudy.Web.Models
{
    public class LessonFormModel
    {
        public int Id { get; set; }

        public int CourseId { get; set; }

        [ValidateNever]
        public string CourseTitle { get; set; } = string.Empty;

        [Required(ErrorMessage = "Заглавието е задължително.")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "Заглавието трябва да е между 3 и 100 символа.")]
        [Display(Name = "Заглавие")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Съдържанието е задължително.")]
        [StringLength(10000, MinimumLength = 20, ErrorMessage = "Съдържанието трябва да е между 20 и 10000 символа.")]
        [Display(Name = "Съдържание")]
        public string Content { get; set; } = string.Empty;

        [StringLength(1000, ErrorMessage = "До 1000 символа.")]
        [Display(Name = "Необходими материали")]
        public string? MaterialsNeeded { get; set; }

        [StringLength(1000, ErrorMessage = "До 1000 символа.")]
        [Display(Name = "Необходими инструменти")]
        public string? ToolsNeeded { get; set; }

        [Range(1, 1000, ErrorMessage = "Поредният номер трябва да е между 1 и 1000.")]
        [Display(Name = "Пореден номер")]
        public int Order { get; set; } = 1;
    }
}