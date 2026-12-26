using System.ComponentModel.DataAnnotations;

namespace Gym_Management_project.Entities.Enums
{
    public enum Specialties
    {
        [Display(Name = "General Fitness")]
        GeneralFitness = 1,
        Yoga,
        Boxing,
        CrossFit
    }
}
