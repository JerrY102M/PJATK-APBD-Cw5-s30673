namespace HospitalApi.DTOs;

public sealed record PatientDto(
    string Pesel,
    string FirstName,
    string LastName,
    int Age,
    string Sex,
    IEnumerable<AdmissionDto> Admissions,
    IEnumerable<BedAssignmentDto> BedAssignments);

public sealed record AdmissionDto(
    int Id,
    DateTime AdmissionDate,
    DateTime? DischargeDate,
    WardDto Ward);

public sealed record WardDto(
    int Id,
    string Name,
    string Description);

public sealed record BedAssignmentDto(
    int Id,
    DateTime From,
    DateTime? To,
    BedDto Bed);

public sealed record BedDto(
    int Id,
    BedTypeDto BedType,
    RoomDto Room);

public sealed record BedTypeDto(
    int Id,
    string Name,
    string Description);

public sealed record RoomDto(
    string Id,
    bool HasTv,
    WardDto Ward);
