using System.ComponentModel.DataAnnotations;

namespace Gym_Management_project.Entities
{
    public class Plan:BaseEntity
    {
        public string Name { get; set; } = default!;
        public string Description { get; set; } = default!;
        public string DurationDays { get; set; } = default!;
        public decimal Price { get; set; } 
        public bool IsActive { get; set; }
        //navigation prop
        public ICollection<MemberShip> MemberShips { get; set; } = new HashSet<MemberShip>();

    }
}
