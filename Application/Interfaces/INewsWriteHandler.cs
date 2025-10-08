using Microsoft.AspNetCore.Mvc;
using NewsSite.Application.Handles.Write.Command;
using NewsSite.ErrorContext;
using NewsSite.Models;

namespace NewsSite.Application.Interfaces;

public interface INewsWriteHandler
{
    Task<Result<News, Error>> CreateNews(
        [FromBody] CreateNewsCommand command,
        CancellationToken cancellationToken);

    Task<Result<News, Error>> PutNews(
        [FromRoute] int id,
        [FromBody] CreateNewsCommand command,
        CancellationToken cancellationToken);
    
    Task<Result<News, Error>> DeleteNews(
        [FromRoute] int id,
        CancellationToken cancellationToken);
}