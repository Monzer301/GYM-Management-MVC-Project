using Gym_Management_project.Context;
using Gym_Management_project.Entities;
using Gym_Management_project.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Gym_Management_project.Repositories.Classes
{
    public class TrainerRepo : ITrainerRepo
    {
        private readonly AppDbContect _dbContext;

        public TrainerRepo(AppDbContect dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IEnumerable<Trainer>> GetAllAsync(CancellationToken ct = default)
            => await _dbContext.Trainers.AsNoTracking().ToListAsync(ct);

        public async Task<Trainer?> FirstOrDefaultAsync(Expression<Func<Trainer, bool>> expression, bool tracking = false, CancellationToken ct = default)
        {
            IQueryable<Trainer> query = _dbContext.Trainers;
            if (!tracking) query = query.AsNoTracking();
            return await query.FirstOrDefaultAsync(expression, ct);
        }

        public Task<bool> AnyAsync(Expression<Func<Trainer, bool>> expression, CancellationToken ct = default)
            => _dbContext.Trainers.AnyAsync(expression, ct);

        public Task<bool> HasSessionsAsync(int trainerId, CancellationToken ct = default)
            => _dbContext.Sessions.AnyAsync(s => s.trainer.iD == trainerId, ct);

        public async Task<int> AddAsync(Trainer trainer, CancellationToken ct = default)
        {
            _dbContext.Trainers.Add(trainer);
            return await SaveAsync(ct);
        }

        public Task<int> UpdateAsync(CancellationToken ct = default) => SaveAsync(ct);

        public async Task<int> RemoveAsync(Trainer trainer, CancellationToken ct = default)
        {
            _dbContext.Trainers.Remove(trainer);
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
