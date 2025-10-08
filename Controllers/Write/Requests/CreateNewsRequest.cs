using NewsSite.Application.Dtos;
using NewsSite.Application.Handles.Write.Command;

namespace NewsSite.Controllers.Write.Requests;

public record CreateNewsRequest(
    string ImageUrl,
    IEnumerable<NewsTranslationDto> Translations)
{
    public CreateNewsCommand ToCommand() =>
        new (ImageUrl, Translations);
}
    