namespace Gym_Management_project.Entities
{
    public class Member:GymUser
    {
        public string? Photo {  get; set; }
        //navigation prop
        public ICollection<MemberShip> MemberShips { get; set; } = new HashSet<MemberShip>(); 
    }
}
