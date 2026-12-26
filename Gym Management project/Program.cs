using Gym_Management_project.Context;
using Gym_Management_project.Profiles;
using Gym_Management_project.Repositories.Classes;
using Gym_Management_project.Repositories.Interfaces;
using Gym_Management_project.Services.Classes;
using Gym_Management_project.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Gym_Management_project
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddDbContext<AppDbContect>(options =>
            {
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
                //options.UseSqlServer(builder.Configuration.GetSection("ConnectionString")["DefaultConnection"]);
            });
            builder.Services.AddControllersWithViews(O =>
            {
                O.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());
            });

            #region Repositories
            builder.Services.AddScoped<IPlanRepo, PlanRepo>();
            builder.Services.AddScoped<IMembershipRepo, MembershipRepo>();
            builder.Services.AddScoped<IMemberRepo, MemberRepo>();
            builder.Services.AddScoped<ITrainerRepo, TrainerRepo>();
            #endregion
            #region Servicies
            builder.Services.AddScoped<IMemberService, MemberServics>();
            builder.Services.AddScoped<IPlanService, PlanService>();
            builder.Services.AddScoped<ITrainerService, TrainerService>();
            #endregion
            builder.Services.AddAutoMapper(config =>
            {
                config.AddProfile(new MappingProfile());   //

            });
            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseRouting();

            app.UseAuthorization();

            app.MapStaticAssets(); //default route From wwwroot ~
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}
