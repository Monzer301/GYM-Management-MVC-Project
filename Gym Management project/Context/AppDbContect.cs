using Gym_Management_project.Entities;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace Gym_Management_project.Context
{
    public class AppDbContect:DbContext
    {
        //protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        //{
        //    optionsBuilder.UseSqlServer("Server=.;Database=GymManagement;Trusted_Connection=True;TrustServerCertificate=True");
        //}
        public AppDbContect(DbContextOptions options) : base(options) { }
     
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }
        #region DBset
        public DbSet<Member> Members { get; set; }
        public DbSet<Trainer> Trainers { get; set; }
        public DbSet<Session> Sessions { get; set; }
        public DbSet<MemberShip> MemberShip { get; set; }
        public DbSet<Plan> Plans { get; set; }
        #endregion
    }
}
