using Gym_Management_project.Entities.Enums;

namespace Gym_Management_project.Entities
{
    public class GymUser:BaseEntity
    {
        public string Name { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string Phone { get; set; } = default!;
        public DateOnly DateOfBirth { get; set; }

        //navigation prop
        public Gender Gender { get; set; } = default!;
        public Address Address { get; set; } = default!;
    }
}
