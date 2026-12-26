using System.ComponentModel.DataAnnotations;

namespace Gym_Management_project.ViewModels.TrainerViewModel
{
    public class TrainerViewModel
    {
        [Required(ErrorMessage = "Name is required")]
        [Length(3, 80, ErrorMessage = "Name must be between 3 and 50 characters")]
        public string Name { get; set; } = default!;
        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email address")]
        [DataType(DataType.EmailAddress)]
        public string Email { get; set; } = default!;
        [Required(ErrorMessage = "Phone is required")]
        [RegularExpression(@"^(010|011|012|015)\d{8}$", ErrorMessage = "Phone number must be valid Egypt")]
        public string Phone { get; set; } = default!;
        [Required(ErrorMessage = "Specialization is required")]
        public string Specialization { get; set; } = default!;
        public string address { get; set; } = default!;
    }
}
