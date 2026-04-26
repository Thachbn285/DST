using DoHospital.Application.DTOs;
using DoHospital.Domain.Interfaces;
using MediatR;

namespace DoHospital.Application.Queries;

public record GetAllPatientsQuery : IRequest<IEnumerable<PatientDto>>;

public class GetAllPatientsHandler : IRequestHandler<GetAllPatientsQuery, IEnumerable<PatientDto>>
{
    private readonly IPatientRepository _patientRepository;

    public GetAllPatientsHandler(IPatientRepository patientRepository)
    {
        _patientRepository = patientRepository;
    }

    public async Task<IEnumerable<PatientDto>> Handle(GetAllPatientsQuery request, CancellationToken cancellationToken)
    {
        var patients = await _patientRepository.GetAllAsync();
        return patients.Select(p => new PatientDto
        {
            Id = p.Id,
            FirstName = p.FirstName,
            LastName = p.LastName,
            Email = p.Email,
            Phone = p.Phone,
            DateOfBirth = p.DateOfBirth,
            Gender = p.Gender.ToString(),
            BloodType = p.BloodType.ToString(),
            PatientNumber = p.PatientNumber
        });
    }
}
