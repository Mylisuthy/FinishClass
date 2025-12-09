using EduTrack.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace EduTrack.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StudentsController : ControllerBase
{
    private readonly IStudentService _studentService;
    private readonly IPdfService _pdfService;

    public StudentsController(IStudentService studentService, IPdfService pdfService)
    {
        _studentService = studentService;
        _pdfService = pdfService;
    }

    [HttpGet("programs")]
    public async Task<IActionResult> GetPrograms()
    {
        var programs = await _studentService.GetProgramsAsync();
        return Ok(programs);
    }

    [Authorize]
    [HttpGet("me")]
    public async Task<IActionResult> GetProfile()
    {
        var studentIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
        if (studentIdClaim == null || !int.TryParse(studentIdClaim.Value, out int studentId))
        {
            return Unauthorized();
        }

        var student = await _studentService.GetProfileAsync(studentId);
        if (student == null) return NotFound();

        return Ok(student);
    }

    [Authorize]
    [HttpGet("me/pdf")]
    public async Task<IActionResult> DownloadPdf()
    {
        var studentIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
        if (studentIdClaim == null || !int.TryParse(studentIdClaim.Value, out int studentId))
        {
            return Unauthorized();
        }

        var student = await _studentService.GetProfileAsync(studentId);
        if (student == null) return NotFound();

        var pdfBytes = _pdfService.GenerateStudentAcademicPdf(student);
        
        return File(pdfBytes, "application/pdf", $"AcademicReport_{student.DocumentNumber}.pdf");
    }
}
