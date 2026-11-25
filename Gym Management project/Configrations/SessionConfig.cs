using Microsoft.EntityFrameworkCore;
using Gym_Management_project.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace Gym_Management_project.Configrations
{
    public class SessionConfig : IEntityTypeConfiguration<Session>
    {
        public void Configure(EntityTypeBuilder<Session> builder)
        {
            builder.Property(x => x.CreatedAt).HasDefaultValueSql("GetDate()");
            builder.HasOne(s=>s.trainer).WithMany(t => t.Sessions).OnDelete(DeleteBehavior.Restrict);
            builder.ToTable(t =>
            {
                t.HasCheckConstraint("SessionCapacityConstraint", "Capacity Between 1 And 25");
                t.HasCheckConstraint("SessionEndDateAfterStartDate", "EndDate > StartDate");
            });
        }
    }
}
