using NewsSite.Application.Dtos;
using NewsSite.Controllers.Write.Requests;

namespace NewsSite.Application.Handles.Write.Command;

public record CreateNewsCommand(
    string ImageUrl,
    IEnumerable<NewsTranslationDto> Translations);