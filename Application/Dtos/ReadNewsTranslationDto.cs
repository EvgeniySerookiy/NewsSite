namespace NewsSite.Application.Dtos;

public class ReadNewsTranslationDto
{
    public int TranslationId { get; init; }
    public string Language { get; init; }
    public string Title { get; init; }
    public string Subtitle { get; init; } 
    public string Text { get; init; }
}