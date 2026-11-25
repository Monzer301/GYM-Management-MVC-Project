using Gym_Management_project.Entities.Enums;

namespace Gym_Management_project.Entities
{
    public class Trainer:GymUser
    {
        public DateTime HireDate { get; set; }
        public Specialties Specialties { get; set; }

        //navigation prop
        public ICollection<Session> Sessions { get; set; }=new HashSet<Session>();
    }
}
