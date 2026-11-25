using Microsoft.EntityFrameworkCore;
using Gym_Management_project.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace Gym_Management_project.Configrations
{
    public class MemberShipConfig:IEntityTypeConfiguration<MemberShip>
    {
        public void Configure(EntityTypeBuilder<MemberShip> builder)
            {
            builder.HasKey(x => x.iD);
            builder.Property(x => x.CreatedAt).HasDefaultValueSql("GetDate()");
            builder.HasOne(m=>m.Plan).WithMany(n => n.MemberShips).HasForeignKey(m => m.PlanId).OnDelete(DeleteBehavior.Restrict);

        }
    }
}
