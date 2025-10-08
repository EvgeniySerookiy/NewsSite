namespace NewsSite.Application.Dtos;

public record NewsTranslationDto(
    int Id,
    int NewsId,
    string Language,
    string Title,
    string Subtitle,
    string Text);