using EduTrack.Domain.Enums;

namespace EduTrack.Application.DTOs;

public class StudentRegisterDto
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string DocumentNumber { get; set; } = string.Empty;
    public DocumentType DocumentType { get; set; }
    public int ProgramId { get; set; }
}

public class StudentLoginDto
{
    public string Email { get; set; } = string.Empty;
    public string DocumentNumber { get; set; } = string.Empty;
}

public class StudentDto
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string ProgramName { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string CurrentSemester { get; set; } = string.Empty;
}
