using Gym_Management_project.Context;
using Gym_Management_project.Entities;
using Gym_Management_project.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Gym_Management_project.Repositories.Classes
{
    public class PlanRepo : IPlanRepo
    {
        private readonly AppDbContect _dbContext;
        public PlanRepo(AppDbContect dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<IEnumerable<Plan>> GetAllAsync(CancellationToken Ct = default)
        => await _dbContext.Plans.AsNoTracking().ToListAsync(Ct);

        public async Task<Plan?> GetPlanByIdAsync(int id, CancellationToken ct = default)
        {
           return await _dbContext.Plans.FindAsync([id],cancellationToken : ct);
        }

        public async Task<int> updateAsync(CancellationToken ct = default)
        {
            //_dbContext.Plans.Update(plan);   // we are update in connecting senario
            try
            {
              return await _dbContext.SaveChangesAsync();

            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine(ex);
                return 0;
            }
        }
    }
}
