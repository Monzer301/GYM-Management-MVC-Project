using Gym_Management_project.Context;
using Gym_Management_project.Entities;
using Gym_Management_project.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using System.Security.AccessControl;

namespace Gym_Management_project.Repositories.Classes
{
    public class MemberRepo : IMemberRepo
    {
        private readonly AppDbContect _dbContext;

        public MemberRepo(AppDbContect dbContext )
        {
            _dbContext = dbContext;
        }

        public async Task<int> AddAysnc(Member model, CancellationToken ct = default)
        {
            _dbContext.Members.Add(model);
            return await SaveAsync(ct);
        }

        public async Task<bool> AnyAsync(Expression<Func<Member, bool>> expression, CancellationToken ct = default)
        => await _dbContext.Members.AnyAsync(expression, ct);

        public async Task<Member?> FirstOrDefaultAsync(Expression<Func<Member, bool>> expression, bool tracking = false, CancellationToken ct = default)
        {
            IQueryable<Member> query = _dbContext.Members;
            if (!tracking)
                query = query.AsNoTracking();
            return await query.FirstOrDefaultAsync(expression, ct);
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

        public async Task<int> RemoveAysnc(Member member, CancellationToken ct = default)
        {
            _dbContext.Remove(member);
            return await SaveAsync(ct);
        }

        public async Task<int> UpdateAysnc(CancellationToken ct = default)
        {
            return await SaveAsync(ct);
        }

        private async Task<int> SaveAsync(CancellationToken ct)
        {
            try
            {
                return await _dbContext.SaveChangesAsync(ct);
            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine(ex);
                return 0;
            }
        }
    }
}
