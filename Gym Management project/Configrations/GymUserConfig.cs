using Microsoft.EntityFrameworkCore;
using Gym_Management_project.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace Gym_Management_project.Configrations
{
    public class GymUserConfig<T> : IEntityTypeConfiguration<T> where T : GymUser
    {
        public void Configure(EntityTypeBuilder<T> builder)
        {
            builder.Property(x => x.Name).HasColumnType("VarChar").HasMaxLength(50);
            builder.Property(x => x.Phone).HasColumnType("VarChar").HasMaxLength(11);

            builder.ComplexProperty(x => x.Address);

            builder.HasIndex(x => x.Phone).IsUnique();
            builder.HasIndex(x => x.Email).IsUnique();

            builder.ToTable(t => { 
            t.HasCheckConstraint("GymUser_EmailCheck", "Email like '_%@_%._%'");
            t.HasCheckConstraint("GymUser_PhoneCheck", "Len(Phone) = 11 And (Phone like '010%' Or Phone like '011%' Or Phone like '012%' OR Phone like '015%')");

            }); 
        }
    }
}
