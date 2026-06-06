using HospitalApi.Data;
using HospitalApi.DTOs;
using HospitalApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HospitalApi.Controllers;

[ApiController]
[Route("api/patients")]
public sealed class PatientsController : ControllerBase
{
    private readonly HospitalContext _context;

    public PatientsController(HospitalContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<PatientDto>>> GetPatients([FromQuery] string? search)
    {
        IQueryable<Patient> query = _context.Patients
            .AsNoTracking()
            .Include(p => p.Admissions)
                .ThenInclude(a => a.Ward)
            .Include(p => p.BedAssignments)
                .ThenInclude(ba => ba.Bed)
                    .ThenInclude(b => b.BedType)
            .Include(p => p.BedAssignments)
                .ThenInclude(ba => ba.Bed)
                    .ThenInclude(b => b.Room)
                        .ThenInclude(r => r.Ward);

        if (!string.IsNullOrWhiteSpace(search))
        {
            string pattern = $"%{search.Trim()}%";
            query = query.Where(p =>
                EF.Functions.Like(p.FirstName, pattern) ||
                EF.Functions.Like(p.LastName, pattern));
        }

        List<Patient> patients = await query
            .AsSplitQuery()
            .OrderBy(p => p.Pesel)
            .ToListAsync();

        return Ok(patients.Select(MapPatient));
    }

    [HttpPost("{pesel}/bedassignments")]
    public async Task<ActionResult<CreatedBedAssignmentDto>> CreateBedAssignment(
        string pesel,
        [FromBody] CreateBedAssignmentRequest request)
    {
        if (request.To is not null && request.To <= request.From)
        {
            return BadRequest(new { message = "Pole 'to' musi być późniejsze niż pole 'from'." });
        }

        bool patientExists = await _context.Patients.AnyAsync(p => p.Pesel == pesel);
        if (!patientExists)
        {
            return NotFound(new { message = $"Nie znaleziono pacjenta o numerze PESEL '{pesel}'." });
        }

        bool wardExists = await _context.Wards.AnyAsync(w => w.Name == request.Ward);
        if (!wardExists)
        {
            return NotFound(new { message = $"Nie znaleziono oddziału '{request.Ward}'." });
        }

        bool bedTypeExists = await _context.BedTypes.AnyAsync(bt => bt.Name == request.BedType);
        if (!bedTypeExists)
        {
            return NotFound(new { message = $"Nie znaleziono typu łóżka '{request.BedType}'." });
        }

        IQueryable<Bed> freeBedsQuery = _context.Beds
            .Include(b => b.BedType)
            .Include(b => b.Room)
                .ThenInclude(r => r.Ward)
            .Where(b => b.BedType.Name == request.BedType && b.Room.Ward.Name == request.Ward);

        if (request.To is not null)
        {
            DateTime requestedTo = request.To.Value;
            freeBedsQuery = freeBedsQuery.Where(b => !b.BedAssignments.Any(ba =>
                ba.From < requestedTo &&
                (ba.To == null || request.From < ba.To.Value)));
        }
        else
        {
            freeBedsQuery = freeBedsQuery.Where(b => !b.BedAssignments.Any(ba =>
                ba.To == null || request.From < ba.To.Value));
        }

        Bed? bed = await freeBedsQuery
            .OrderBy(b => b.Id)
            .FirstOrDefaultAsync();

        if (bed is null)
        {
            return NotFound(new
            {
                message = $"Brak wolnego łóżka typu '{request.BedType}' w oddziale '{request.Ward}' dla podanego okresu."
            });
        }

        var assignment = new BedAssignment
        {
            PatientPesel = pesel,
            BedId = bed.Id,
            From = request.From,
            To = request.To,
            Bed = bed
        };

        _context.BedAssignments.Add(assignment);
        await _context.SaveChangesAsync();

        return Created(
            $"/api/patients/{pesel}/bedassignments/{assignment.Id}",
            new CreatedBedAssignmentDto(
                assignment.Id,
                assignment.PatientPesel,
                assignment.From,
                assignment.To,
                MapBed(assignment.Bed)));
    }

    private static PatientDto MapPatient(Patient patient) => new(
        patient.Pesel,
        patient.FirstName,
        patient.LastName,
        patient.Age,
        patient.Sex ? "Male" : "Female",
        patient.Admissions
            .OrderBy(a => a.Id)
            .Select(a => new AdmissionDto(
                a.Id,
                a.AdmissionDate,
                a.DischargeDate,
                MapWard(a.Ward))),
        patient.BedAssignments
            .OrderBy(ba => ba.Id)
            .Select(MapBedAssignment));

    private static BedAssignmentDto MapBedAssignment(BedAssignment assignment) => new(
        assignment.Id,
        assignment.From,
        assignment.To,
        MapBed(assignment.Bed));

    private static BedDto MapBed(Bed bed) => new(
        bed.Id,
        new BedTypeDto(
            bed.BedType.Id,
            bed.BedType.Name,
            bed.BedType.Description),
        new RoomDto(
            bed.Room.Id,
            bed.Room.HasTv,
            MapWard(bed.Room.Ward)));

    private static WardDto MapWard(Ward ward) => new(
        ward.Id,
        ward.Name,
        ward.Description);
}
