using Gym_Management_project.Repositories.Interfaces;
using Gym_Management_project.Services.Interfaces;
using Gym_Management_project.ViewModels.MemberViewModels;

namespace Gym_Management_project.Services.Classes
{
    public class MemberServics:IMemberService
    {
        private readonly IMemberRepo _memberRepo;

        public MemberServics(IMemberRepo memberRepo)
                {
            _memberRepo = memberRepo;
                }

        public async Task<IEnumerable<MemberViewModel>> GetAllMemberAysnc(CancellationToken ct = default)
        {
            var members = await _memberRepo.GetAllMembersAsync(ct);
            return members.Select(m => new MemberViewModel()
            {
                id=m.iD,
                Name=m.Name,
                Email=m.Email,
                Phone=m.Phone,
                Gender=m.Gender.ToString()
            });
        }

        public async Task<MemberDetailsVieewModel?> GetMemberDetailsAysnc(int id, CancellationToken ct = default)
        {
            var now = DateTime.UtcNow;
            var member = await _memberRepo.GetMemberByIdWithCurrentOrUpcomingMembershipAsync(id,now ,ct);
            if (member is null) return null;
            var memberViewModel = new MemberDetailsVieewModel()
            {
                id = member.iD,
                Name = member.Name,
                Email = member.Email,
                Phone = member.Phone,
                Gender = member.Gender.ToString(),
                DateOfBirth = member.DateOfBirth.ToShortDateString(),
                Address = $"{member.Address.BuildingNumber} - {member.Address.Street} - {member.Address.City}",
                PlanName = member.MemberShips.FirstOrDefault()?.Plan.Name,
                MembershipStartDate = member.MemberShips.FirstOrDefault()?.StartDate.ToShortDateString(),
                MembershipEndDate = member.MemberShips.FirstOrDefault()?.EndDate.ToShortDateString(),
                MembershipStatus = member.MemberShips.FirstOrDefault()?.status

            };
            return memberViewModel;
        }
    }
}
