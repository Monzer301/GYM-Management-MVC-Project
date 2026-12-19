using Gym_Management_project.Context;
using Gym_Management_project.Entities;
using Gym_Management_project.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Gym_Management_project.Repositories.Classes
{
    public class MembershipRepo : IMembershipRepo
    {
        private readonly AppDbContect _dbContext;
        public MembershipRepo(AppDbContect dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<bool> AnyAsync(Expression<Func<MemberShip, bool>> predicate, CancellationToken ct = default)
        {
            return await _dbContext.MemberShip.AnyAsync(predicate, ct);
        }
    }
}
