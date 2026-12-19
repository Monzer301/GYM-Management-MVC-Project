using System.ComponentModel.DataAnnotations;

namespace Gym_Management_project.ViewModels.PlanViewModels
{
    public class UpdatePlanViewModel
    {
        public int iD {  get; set; }
        [Display(Name ="Plan Name")]
        public string Name { get; set; } = default!;
        [Required(ErrorMessage = "Description is required")]
        [StringLength(200, MinimumLength = 5, ErrorMessage = "Description must be between 5 and 200")]
        public string Description { get; set; } = default!;
        [Required(ErrorMessage = "Duration Days is required")]
        [Range(0, 365, ErrorMessage = "Duration Days must be between 1 and 365")]
        [Display(Name = "Duration (Days)")]
        public string DurationDays { get; set; } = default!;
        [Required(ErrorMessage = "Price is required")]
        [Range(0.1, 10000, ErrorMessage = "Price must be greater than zero ")]
        [Display(Name = "Price (EGP)")]
        public decimal Price { get; set; }
    }
}
