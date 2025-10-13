using Microsoft.AspNetCore.Mvc;
using NewsSite.Controllers.Read.Requests;
using NewsSite.ErrorContext;

namespace NewsSite.Application.Interfaces;

public interface INewsReadHandler
{
    Task<Result<IEnumerable<GetNewsRequest>, Error>> GetAllNews(
        CancellationToken cancellationToken);

    Task<Result<IEnumerable<GetNewsRequest>, Error>> GetLatestNews(
        [FromQuery] int count,
        CancellationToken cancellationToken);
    
    Task<Result<GetNewsRequest, Error>> GetNewsById(
        int id,
        CancellationToken cancellationToken);
}