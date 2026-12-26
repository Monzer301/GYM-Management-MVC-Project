using AutoMapper;
using Gym_Management_project.Entities;
using Gym_Management_project.Repositories.Interfaces;
using Gym_Management_project.Services.Interfaces;
using Gym_Management_project.ViewModels.TrainerViewModel;
using Gym_Management_project.ViewModels.TrainerViewModels;

namespace Gym_Management_project.Services.Classes
{
    public class TrainerService : ITrainerService
    {
        private readonly ITrainerRepo _trainerRepo;
        private readonly IMapper _mapper;

        public TrainerService(ITrainerRepo trainerRepo, IMapper mapper)
        {
            _trainerRepo = trainerRepo;
            _mapper = mapper;
        }

        public async Task<IEnumerable<TrainerViewModel>> GetAllTrainersAsync(CancellationToken ct = default)
        {
            var trainers = await _trainerRepo.GetAllAsync(ct);
            return _mapper.Map<IEnumerable<TrainerViewModel>>(trainers);
        }

        public async Task<TrainerDetailsViewModel?> GetTrainerDetailsAsync(int id, CancellationToken ct = default)
        {
            var trainer = await _trainerRepo.FirstOrDefaultAsync(t => t.iD == id, false, ct);
            return trainer is null ? null : _mapper.Map<TrainerDetailsViewModel>(trainer);
        }

        public async Task<bool> CreateTrainerAsync(CreateTrainerViewModel model, CancellationToken ct = default)
        {
            if (model.DateOfBirth > DateOnly.FromDateTime(DateTime.Now).AddYears(-18)) return false;
            if (await _trainerRepo.AnyAsync(t => t.Email == model.Email || t.Phone == model.Phone, ct)) return false;

            var trainer = _mapper.Map<Trainer>(model);
            trainer.HireDate = DateTime.Now;
            return await _trainerRepo.AddAsync(trainer, ct) > 0;
        }

        public async Task<UpdateTrainerViewModel?> GetTrainerToUpdateAsync(int id, CancellationToken ct = default)
        {
            var trainer = await _trainerRepo.FirstOrDefaultAsync(t => t.iD == id, false, ct);
            return trainer is null ? null : _mapper.Map<UpdateTrainerViewModel>(trainer);
        }

        public async Task<bool> UpdateTrainerAsync(int id, UpdateTrainerViewModel model, CancellationToken ct = default)
        {
            if (await _trainerRepo.AnyAsync(t => t.iD != id && (t.Email == model.Email || t.Phone == model.Phone), ct))
                return false;

            var trainer = await _trainerRepo.FirstOrDefaultAsync(t => t.iD == id, true, ct);
            if (trainer is null) return false;

            _mapper.Map(model, trainer);
            trainer.UpdatedAt = DateTime.UtcNow;
            return await _trainerRepo.UpdateAsync(ct) > 0;
        }

        public async Task<bool> RemoveTrainerAsync(int id, CancellationToken ct = default)
        {
            if (await _trainerRepo.HasSessionsAsync(id, ct)) return false;

            var trainer = await _trainerRepo.FirstOrDefaultAsync(t => t.iD == id, true, ct);
            if (trainer is null) return false;

            return await _trainerRepo.RemoveAsync(trainer, ct) > 0;
        }
    }
}
