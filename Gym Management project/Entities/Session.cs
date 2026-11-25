namespace Gym_Management_project.Entities
{
    public class Session:BaseEntity
    {
        public string Description { get; set; } = default!;
        public int Capacity { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        int TrainerId { get; set; }
        //navigation prop
        public Trainer trainer { get; set; }= default!;
    }
}
