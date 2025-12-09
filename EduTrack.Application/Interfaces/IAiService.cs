namespace EduTrack.Application.Interfaces;

public interface IAiService
{
    Task<string> InterpretQueryAsync(string naturalLanguageQuery);
}
