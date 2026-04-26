using MediatR;
using DoGym.Application.DTOs;
using DoGym.Application.Interfaces;

namespace DoGym.Application.Commands;

public class CreateMemberCommand : IRequest<MemberDTO>
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public DateTime DateOfBirth { get; set; }
    public string Address { get; set; } = string.Empty;
    public string EmergencyContactName { get; set; } = string.Empty;
    public string EmergencyContactPhone { get; set; } = string.Empty;
    public MembershipType MembershipType { get; set; }
    public DateTime MembershipStartDate { get; set; }
    public DateTime MembershipEndDate { get; set; }
    public string MedicalConditions { get; set; } = string.Empty;
    public string FitnessGoals { get; set; } = string.Empty;
}

public class UpdateMemberCommand : IRequest<MemberDTO?>
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string EmergencyContactName { get; set; } = string.Empty;
    public string EmergencyContactPhone { get; set; } = string.Empty;
    public string MedicalConditions { get; set; } = string.Empty;
    public string FitnessGoals { get; set; } = string.Empty;
    public string ProfilePicture { get; set; } = string.Empty;
}

public class DeleteMemberCommand : IRequest<bool>
{
    public int Id { get; set; }
}

public class UpdateMembershipCommand : IRequest<bool>
{
    public int Id { get; set; }
    public MembershipType MembershipType { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
}

public class ActivateMemberCommand : IRequest<bool>
{
    public int Id { get; set; }
}

public class DeactivateMemberCommand : IRequest<bool>
{
    public int Id { get; set; }
}

public class UpdateLastVisitCommand : IRequest<bool>
{
    public int Id { get; set; }
}
