using EduTrack.Application.Interfaces;
using EduTrack.Domain.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EduTrack.Web.Controllers;

[Authorize(Roles = "Admin")]
public class HomeController : Controller
{
    private readonly IStudentRepository _studentRepository;
    private readonly IAiService _aiService;

    public HomeController(IStudentRepository studentRepository, IAiService aiService)
    {
        _studentRepository = studentRepository;
        _aiService = aiService;
    }

    public async Task<IActionResult> Index()
    {
        // Gather stats for dashboard
        var students = await _studentRepository.GetAllAsync();
        
        ViewBag.TotalStudents = students.Count();
        ViewBag.ActiveStudents = students.Count(s => s.Status == EduTrack.Domain.Enums.StudentStatus.Active);
        ViewBag.VirtualStudents = students.Count(s => s.AcademicProgram?.Modality == "Virtual"); // Assuming Modality is string or match enum

        return View();
    }

    [HttpPost]
    public async Task<IActionResult> AskAi(string query)
    {
        if (string.IsNullOrWhiteSpace(query)) return BadRequest("Query empty");

        // Interpreted SQL or Intent from AI
        var interpretation = await _aiService.InterpretQueryAsync(query);
        
        // Execute real query based on interpretation (Mocked for safety here)
        // In real app, we might use Dapper or raw SQL if interpretation returns SQL.
        // Or better, mapping intents to Repo methods.
        
        // Simulating response
        var responseText = $"AI Interpreted: {interpretation}. (Real execution requires defined safe queries)";
        
        if (interpretation.Contains("SELECT"))
        {
             // Mock execution result
             responseText = $"Based on your query '{query}', the system found: 42 students (Mock Result).";
        }

        return Json(new { response = responseText });
    }
    
    public IActionResult Privacy()
    {
        return View();
    }
    
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(); // Use default error model
    }
}
