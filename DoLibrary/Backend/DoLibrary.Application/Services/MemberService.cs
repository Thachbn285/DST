namespace DoLibrary.Application.Services;

public class MemberService : IMemberService
{
    private readonly IUnitOfWork _unitOfWork;

    public MemberService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<MemberDto?> GetByIdAsync(Guid id)
    {
        var member = await _unitOfWork.Members.GetByIdAsync(id);
        return member != null ? MapToDto(member) : null;
    }

    public async Task<MemberDto?> GetByEmailAsync(string email)
    {
        var member = await _unitOfWork.Members.GetByEmailAsync(email);
        return member != null ? MapToDto(member) : null;
    }

    public async Task<IEnumerable<MemberDto>> GetAllAsync()
    {
        var members = await _unitOfWork.Members.GetAllAsync();
        return members.Select(MapToDto);
    }

    public async Task<IEnumerable<MemberDto>> GetActiveMembersAsync()
    {
        var members = await _unitOfWork.Members.GetActiveMembersAsync();
        return members.Select(MapToDto);
    }

    public async Task<MemberDto> CreateAsync(CreateMemberDto createMemberDto)
    {
        if (await _unitOfWork.Members.ExistsByEmailAsync(createMemberDto.Email))
            throw new InvalidOperationException($"Member with email {createMemberDto.Email} already exists");

        var member = new Member(
            createMemberDto.FirstName,
            createMemberDto.LastName,
            createMemberDto.Email,
            createMemberDto.PhoneNumber);

        await _unitOfWork.Members.AddAsync(member);
        await _unitOfWork.SaveChangesAsync();

        return MapToDto(member);
    }

    public async Task<MemberDto> UpdateAsync(Guid id, UpdateMemberDto updateMemberDto)
    {
        var member = await _unitOfWork.Members.GetByIdAsync(id);
        if (member == null)
            throw new NotFoundException($"Member with ID {id} not found");

        member.UpdateDetails(
            updateMemberDto.FirstName,
            updateMemberDto.LastName,
            updateMemberDto.Email,
            updateMemberDto.PhoneNumber);

        await _unitOfWork.Members.UpdateAsync(member);
        await _unitOfWork.SaveChangesAsync();

        return MapToDto(member);
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var member = await _unitOfWork.Members.GetByIdAsync(id);
        if (member == null)
            return false;

        await _unitOfWork.Members.DeleteAsync(member);
        await _unitOfWork.SaveChangesAsync();

        return true;
    }

    public async Task<bool> DeactivateAsync(Guid id)
    {
        var member = await _unitOfWork.Members.GetByIdAsync(id);
        if (member == null)
            return false;

        member.Deactivate();
        await _unitOfWork.Members.UpdateAsync(member);
        await _unitOfWork.SaveChangesAsync();

        return true;
    }

    public async Task<bool> ActivateAsync(Guid id)
    {
        var member = await _unitOfWork.Members.GetByIdAsync(id);
        if (member == null)
            return false;

        member.Activate();
        await _unitOfWork.Members.UpdateAsync(member);
        await _unitOfWork.SaveChangesAsync();

        return true;
    }

    private static MemberDto MapToDto(Member member)
    {
        return new MemberDto
        {
            Id = member.Id,
            FirstName = member.FirstName,
            LastName = member.LastName,
            Email = member.Email,
            PhoneNumber = member.PhoneNumber,
            MembershipDate = member.MembershipDate,
            IsActive = member.IsActive,
            CreatedAt = member.CreatedAt,
            UpdatedAt = member.UpdatedAt
        };
    }
}
