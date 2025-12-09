

namespace EduTrack.Infrastructure.Services;

using EduTrack.Application.Interfaces;

public class OpenAiService : IAiService
{
    // Configure API Key etc
    
    public async Task<string> InterpretQueryAsync(string naturalLanguageQuery)
    {
        // Call ChatGPT/Gemini API to convert natural language to SQL or meaningful intent.
        // For the scope of this task and without a real API key provided in environment, 
        // we will mock a simple rule-based interpretation or "Simulate" the AI call.
        
        await Task.Delay(100); // Simulate network
        
        // Simple keyword matching simulation
        if (naturalLanguageQuery.Contains("activos", StringComparison.OrdinalIgnoreCase))
            return "SELECT * FROM Students WHERE Status = 1"; // Active
            
        if (naturalLanguageQuery.Contains("Ingeniería", StringComparison.OrdinalIgnoreCase))
            return "SELECT * FROM Students s JOIN AcademicPrograms p ON s.AcademicProgramId = p.Id WHERE p.Name LIKE '%Ingeniería%'";

        return "UNKNOWN_INTENT";
    }
}
