using NewsSite.Application.Dtos;

namespace NewsSite.Controllers.Read.Requests;

public class GetNewsRequest
{
    public int Id { get; init; }
    public string ImageUrl { get; init; }
    public List<ReadNewsTranslationDto> Translations { get; set; } = new();
}