using Gym_Management_project.Context;
using Gym_Management_project.Entities;
using Gym_Management_project.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Gym_Management_project.Repositories.Classes
{
    public class MemberRepo : IMemberRepo
    {
        private readonly AppDbContect _dbContext;

        public MemberRepo(AppDbContect dbContext )
        {
            _dbContext = dbContext;
        }
                  
                
        public async Task<IEnumerable<Member>> GetAllMembersAsync(CancellationToken ct = default)
            => await _dbContext.Members.AsNoTracking().ToListAsync(ct);
        

        public async Task<Member?> GetMemberByIdWithCurrentOrUpcomingMembershipAsync(int id,DateTime now ,CancellationToken ct = default)
        {
            return await _dbContext.Members.AsNoTracking()
                  .Include(m => m.MemberShips
                      .Where(ms => ms.EndDate > now)
                      .OrderBy(ms => ms.StartDate)
                      .Take(1))
                  .ThenInclude(ms => ms.Plan)
                  .FirstOrDefaultAsync(m => m.iD == id, ct);
        }
    }
}
