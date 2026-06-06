using System.ComponentModel.DataAnnotations;

namespace HospitalApi.DTOs;

public sealed class CreateBedAssignmentRequest
{
    [Required]
    public DateTime From { get; init; }

    public DateTime? To { get; init; }

    [Required]
    public string BedType { get; init; } = null!;

    [Required]
    public string Ward { get; init; } = null!;
}

public sealed record CreatedBedAssignmentDto(
    int Id,
    string PatientPesel,
    DateTime From,
    DateTime? To,
    BedDto Bed);
