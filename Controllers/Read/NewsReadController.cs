using Microsoft.AspNetCore.Mvc;
using NewsSite.Application.Interfaces;
using NewsSite.ErrorContext;

namespace NewsSite.Controllers.Read;

public class NewsReadController(INewsReadHandler newsReadHandler) : ApplicationController
{
    [HttpGet]
    public async Task<ActionResult> GetAllNews(
        CancellationToken cancellationToken)
    {
        var result = await newsReadHandler.GetAllNews(cancellationToken);

        return result.ToActionResult();
    }

    [HttpGet("latest")]
    public async Task<ActionResult> GetLatestNews(
        [FromQuery] int count,
        CancellationToken cancellationToken)
    {
        var result = await newsReadHandler.GetLatestNews(count, cancellationToken);
        
        return result.ToActionResult();
    }
    
    [HttpGet("{id}")]
    public async Task<ActionResult> GetNewsById(
        int id,
        CancellationToken cancellationToken)
    {
        var result = await newsReadHandler.GetNewsById(id, cancellationToken);
        
        return result.ToActionResult();
    }
}