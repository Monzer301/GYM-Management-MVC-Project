using AutoMapper;
using Gym_Management_project.Entities;
using Gym_Management_project.Repositories.Interfaces;
using Gym_Management_project.Services.Interfaces;
using Gym_Management_project.ViewModels.MemberViewModels;

namespace Gym_Management_project.Services.Classes
{
    public class MemberServics:IMemberService
    {
        private readonly IMemberRepo _memberRepo;
        private readonly IMapper _mapper;
        private readonly IMembershipRepo _membershipRepo;

        public MemberServics(IMemberRepo memberRepo,IMapper mapper,IMembershipRepo membershipRepo)
                {
            _memberRepo = memberRepo;
            _mapper = mapper;
            _membershipRepo = membershipRepo;
        }

        public async Task<bool> CreateMemberAysnc(CreateMemberViewModel model, CancellationToken ct)
        {
            //check phone , Email,old in service
            var IsOld = model.DateOfBirth <= DateOnly.FromDateTime(DateTime.Now).AddYears(-16);
            if (!IsOld) return false;
            var EmailExist = await _memberRepo.AnyAsync(m => m.Email == model.Email, ct);
            var PhoneExist = await _memberRepo.AnyAsync(m => m.Phone == model.Phone, ct);
            if(EmailExist||PhoneExist)return false;
            var member = _mapper.Map<CreateMemberViewModel, Member>(model);
            return await _memberRepo.AddAysnc(member) > 0;


        }

        public async Task<IEnumerable<MemberViewModel>> GetAllMemberAysnc(CancellationToken ct = default)
        {
            var members = await _memberRepo.GetAllMembersAsync(ct);
            var membersViewModel = _mapper.Map<IEnumerable<Member>,IEnumerable<MemberViewModel>>(members);
            return membersViewModel;
            //return members.Select(m => new MemberViewModel()
            //{
            //    id=m.iD,
            //    Name=m.Name,
            //    Email=m.Email,
            //    Phone=m.Phone,
            //    Gender=m.Gender.ToString()
            //});
        }

        public async Task<MemberDetailsVieewModel?> GetMemberDetailsAysnc(int id, CancellationToken ct = default)
        {
            var now = DateTime.UtcNow;
            var member = await _memberRepo.GetMemberByIdWithCurrentOrUpcomingMembershipAsync(id,now ,ct);
            if (member is null) return null;
            var memberViewModel = _mapper.Map<MemberDetailsVieewModel>(member);
            #region before mapper
            //var memberViewModel = new MemberDetailsVieewModel()
            //{
            //    id = member.iD,
            //    Name = member.Name,
            //    Email = member.Email,
            //    Phone = member.Phone,
            //    Gender = member.Gender.ToString(),
            //    DateOfBirth = member.DateOfBirth.ToShortDateString(),
            //    Address = $"{member.Address.BuildingNumber} - {member.Address.Street} - {member.Address.City}",
            //    PlanName = member.MemberShips.FirstOrDefault()?.Plan.Name,
            //    MembershipStartDate = member.MemberShips.FirstOrDefault()?.StartDate.ToShortDateString(),
            //    MembershipEndDate = member.MemberShips.FirstOrDefault()?.EndDate.ToShortDateString(),
            //    MembershipStatus = member.MemberShips.FirstOrDefault()?.status
            //};
            #endregion
            return memberViewModel;
        }

        public async Task<UpdateMemberViewModel?> GetMemberToUpdateAsync(int id, CancellationToken ct = default)
        {
            //get data
            var member = await _memberRepo.FirstOrDefaultAsync(m => m.iD == id, false, ct);
            if(member is not null)
            {
                return _mapper.Map<Member, UpdateMemberViewModel>(member);
            }
            else
            {
                return null;
            }
           //mapping
           
        }

        public async Task<bool> RemoveMemberAysnc(int id, CancellationToken ct = default)
        {
            //Check active membership
            var hasActiveMembership = await _membershipRepo.AnyAsync(ms => ms.MemberId == id && ms.EndDate > DateTime.UtcNow, ct);
            if (hasActiveMembership) return false;

            var member = await _memberRepo.FirstOrDefaultAsync(x => x.iD == id, true, ct);
            return await _memberRepo.RemoveAysnc(member, ct) > 0;
        }

        public async Task<bool> UpdateMemberAysnc(int id, UpdateMemberViewModel model, CancellationToken ct = default)
        {
            //validation Email - Phone
            var EmailExists =await _memberRepo.AnyAsync(m => m.Email == model.Email && m.iD!=id,ct);
            if (EmailExists) return false;
            var PhoneExists = await _memberRepo.AnyAsync(m => m.Phone == model.Phone && m.iD != id, ct);
            if (PhoneExists) return false;
            //get member
            var member = await _memberRepo.FirstOrDefaultAsync(x => x.iD == id, true, ct);
            if (member is null) return false;
            _mapper.Map(model, member);
            member.UpdatedAt = DateTime.UtcNow;
            //update
            return await _memberRepo.UpdateAysnc(ct) > 0;


        }
    }
}
