namespace Gym_Management_project.Entities
{
    public abstract class BaseEntity
    {
        public int iD {get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string? CreatedBy { get; set; }
    }
}
