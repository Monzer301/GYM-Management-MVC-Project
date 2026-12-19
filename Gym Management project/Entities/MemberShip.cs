namespace Gym_Management_project.Entities
{
    public class MemberShip:BaseEntity
    {
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int MemberId { get; set; }
        public int PlanId { get; set; }

        //navigation prop
        public Member Member { get; set; } = default!;
        public Plan Plan { get; set; } = default!;
        public string status => StartDate > DateTime.UtcNow ? "UpComing" : EndDate > DateTime.UtcNow ? "Active" : "Expired";
    }
}
