using Microsoft.EntityFrameworkCore;
using Gym_Management_project.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace Gym_Management_project.Configrations
{
    public class PlanConfig : IEntityTypeConfiguration<Plan>
    {
        public void Configure(EntityTypeBuilder<Plan> builder)
        {
            builder.Property(x=>x.CreatedAt ).HasDefaultValueSql("GetDate()");
            builder.ToTable(t =>
            {
                t.HasCheckConstraint("plamDurationCheck", "DurationDays Between 1 And 365");
                
            });
        }
    }
}
