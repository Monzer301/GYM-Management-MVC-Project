using Gym_Management_project.ViewModels.MemberViewModels;

namespace Gym_Management_project.Services.Interfaces
{
    public interface IMemberService
    {

        //Get all members[Id , name , Email , Phone , Gender]
        Task<IEnumerable<MemberViewModel>> GetAllMemberAysnc(CancellationToken ct = default);

        //Get Member details with plan
        Task<MemberDetailsVieewModel?> GetMemberDetailsAysnc(int id,CancellationToken ct = default);
        //create member
        Task<bool> CreateMemberAysnc(CreateMemberViewModel model, CancellationToken ct);
        //get Member by id 
        Task<UpdateMemberViewModel?>GetMemberToUpdateAsync(int id,CancellationToken ct = default);

        Task<bool>UpdateMemberAysnc(int id,UpdateMemberViewModel model, CancellationToken ct = default);
        Task<bool> RemoveMemberAysnc(int id, CancellationToken ct = default);
    }
}
