using MediatR;
using DoGym.Application.Commands;
using DoGym.Application.DTOs;
using DoGym.Application.Interfaces;

namespace DoGym.Application.Handlers;

public class CreateMemberCommandHandler : IRequestHandler<CreateMemberCommand, MemberDTO>
{
    private readonly IMemberService _memberService;

    public CreateMemberCommandHandler(IMemberService memberService)
    {
        _memberService = memberService;
    }

    public async Task<MemberDTO> Handle(CreateMemberCommand request, CancellationToken cancellationToken)
    {
        var command = new CreateMemberCommand
        {
            FirstName = request.FirstName,
            LastName = request.LastName,
            Email = request.Email,
            PhoneNumber = request.PhoneNumber,
            DateOfBirth = request.DateOfBirth,
            Address = request.Address,
            EmergencyContactName = request.EmergencyContactName,
            EmergencyContactPhone = request.EmergencyContactPhone,
            MembershipType = request.MembershipType,
            MembershipStartDate = request.MembershipStartDate,
            MembershipEndDate = request.MembershipEndDate,
            MedicalConditions = request.MedicalConditions,
            FitnessGoals = request.FitnessGoals
        };

        return await _memberService.CreateMemberAsync(command);
    }
}

public class UpdateMemberCommandHandler : IRequestHandler<UpdateMemberCommand, MemberDTO?>
{
    private readonly IMemberService _memberService;

    public UpdateMemberCommandHandler(IMemberService memberService)
    {
        _memberService = memberService;
    }

    public async Task<MemberDTO?> Handle(UpdateMemberCommand request, CancellationToken cancellationToken)
    {
        var command = new UpdateMemberCommand
        {
            FirstName = request.FirstName,
            LastName = request.LastName,
            PhoneNumber = request.PhoneNumber,
            Address = request.Address,
            EmergencyContactName = request.EmergencyContactName,
            EmergencyContactPhone = request.EmergencyContactPhone,
            MedicalConditions = request.MedicalConditions,
            FitnessGoals = request.FitnessGoals,
            ProfilePicture = request.ProfilePicture
        };

        return await _memberService.UpdateMemberAsync(request.Id, command);
    }
}

public class DeleteMemberCommandHandler : IRequestHandler<DeleteMemberCommand, bool>
{
    private readonly IMemberService _memberService;

    public DeleteMemberCommandHandler(IMemberService memberService)
    {
        _memberService = memberService;
    }

    public async Task<bool> Handle(DeleteMemberCommand request, CancellationToken cancellationToken)
    {
        return await _memberService.DeleteMemberAsync(request.Id);
    }
}

public class UpdateMembershipCommandHandler : IRequestHandler<UpdateMembershipCommand, bool>
{
    private readonly IMemberService _memberService;

    public UpdateMembershipCommandHandler(IMemberService memberService)
    {
        _memberService = memberService;
    }

    public async Task<bool> Handle(UpdateMembershipCommand request, CancellationToken cancellationToken)
    {
        var command = new UpdateMembershipCommand
        {
            MembershipType = request.MembershipType,
            StartDate = request.StartDate,
            EndDate = request.EndDate
        };

        return await _memberService.UpdateMembershipAsync(request.Id, command);
    }
}

public class ActivateMemberCommandHandler : IRequestHandler<ActivateMemberCommand, bool>
{
    private readonly IMemberService _memberService;

    public ActivateMemberCommandHandler(IMemberService memberService)
    {
        _memberService = memberService;
    }

    public async Task<bool> Handle(ActivateMemberCommand request, CancellationToken cancellationToken)
    {
        return await _memberService.ActivateMemberAsync(request.Id);
    }
}

public class DeactivateMemberCommandHandler : IRequestHandler<DeactivateMemberCommand, bool>
{
    private readonly IMemberService _memberService;

    public DeactivateMemberCommandHandler(IMemberService memberService)
    {
        _memberService = memberService;
    }

    public async Task<bool> Handle(DeactivateMemberCommand request, CancellationToken cancellationToken)
    {
        return await _memberService.DeactivateMemberAsync(request.Id);
    }
}

public class UpdateLastVisitCommandHandler : IRequestHandler<UpdateLastVisitCommand, bool>
{
    private readonly IMemberService _memberService;

    public UpdateLastVisitCommandHandler(IMemberService memberService)
    {
        _memberService = memberService;
    }

    public async Task<bool> Handle(UpdateLastVisitCommand request, CancellationToken cancellationToken)
    {
        return await _memberService.UpdateLastVisitAsync(request.Id);
    }
}
