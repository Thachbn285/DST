namespace DoLibrary.Application.Services;

public interface IMemberService
{
    Task<MemberDto?> GetByIdAsync(Guid id);
    Task<MemberDto?> GetByEmailAsync(string email);
    Task<IEnumerable<MemberDto>> GetAllAsync();
    Task<IEnumerable<MemberDto>> GetActiveMembersAsync();
    Task<MemberDto> CreateAsync(CreateMemberDto createMemberDto);
    Task<MemberDto> UpdateAsync(Guid id, UpdateMemberDto updateMemberDto);
    Task<bool> DeleteAsync(Guid id);
    Task<bool> DeactivateAsync(Guid id);
    Task<bool> ActivateAsync(Guid id);
}
