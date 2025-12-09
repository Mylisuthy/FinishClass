using EduTrack.Application.Interfaces;
using EduTrack.Domain.Entities;
using EduTrack.Domain.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace EduTrack.Web.Controllers;

[Authorize(Roles = "Admin")]
public class StudentsController : Controller
{
    private readonly IStudentRepository _studentRepository;
    private readonly IAcademicProgramRepository _programRepository;
    private readonly IExcelImporter _excelImporter;
    private readonly IPdfService _pdfService;

    public StudentsController(
        IStudentRepository studentRepository, 
        IAcademicProgramRepository programRepository,
        IExcelImporter excelImporter,
        IPdfService pdfService)
    {
        _studentRepository = studentRepository;
        _programRepository = programRepository;
        _excelImporter = excelImporter;
        _pdfService = pdfService;
    }

    public async Task<IActionResult> Index()
    {
        var students = await _studentRepository.GetAllAsync();
        return View(students);
    }

    public async Task<IActionResult> Create()
    {
        ViewBag.Programs = new SelectList(await _programRepository.GetAllAsync(), "Id", "Name");
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Create(Student student)
    {
        // Simple validation handling
        if (ModelState.IsValid)
        {
            student.Status = EduTrack.Domain.Enums.StudentStatus.Active;
            student.EnrollmentDate = DateTime.UtcNow;
            await _studentRepository.AddAsync(student);
            return RedirectToAction(nameof(Index));
        }
        ViewBag.Programs = new SelectList(await _programRepository.GetAllAsync(), "Id", "Name");
        return View(student);
    }

    public async Task<IActionResult> Edit(int id)
    {
        var student = await _studentRepository.GetByIdAsync(id);
        if (student == null) return NotFound();
        
        ViewBag.Programs = new SelectList(await _programRepository.GetAllAsync(), "Id", "Name", student.AcademicProgramId);
        return View(student);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(int id, Student student)
    {
        if (id != student.Id) return NotFound();

        if (ModelState.IsValid)
        {
            await _studentRepository.UpdateAsync(student);
            return RedirectToAction(nameof(Index));
        }
        ViewBag.Programs = new SelectList(await _programRepository.GetAllAsync(), "Id", "Name", student.AcademicProgramId);
        return View(student);
    }
    
    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        var student = await _studentRepository.GetByIdAsync(id);
        if (student != null)
        {
            await _studentRepository.DeleteAsync(student);
        }
        return RedirectToAction(nameof(Index));
    }

    public IActionResult Import()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Import(IFormFile file)
    {
        if (file == null || file.Length == 0)
        {
            ModelState.AddModelError("", "Please select a file.");
            return View();
        }

        using var stream = file.OpenReadStream();
        try
        {
            var students = await _excelImporter.ImportStudentsFromExcelAsync(stream);
            foreach (var student in students)
            {
                // In a real scenario, handle duplicates or updates here
                // For now, assume new
                await _studentRepository.AddAsync(student);
            }
            ViewBag.Message = $"Successfully imported {students.Count} students.";
        }
        catch (Exception ex)
        {
             ModelState.AddModelError("", "Error importing: " + ex.Message);
             return View();
        }

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> DownloadPdf(int id)
    {
        var student = await _studentRepository.GetByIdAsync(id);
        if (student == null) return NotFound();

        var bytes = _pdfService.GenerateStudentAcademicPdf(student);
        return File(bytes, "application/pdf", $"AcademicReport_{student.DocumentNumber}.pdf");
    }
}
