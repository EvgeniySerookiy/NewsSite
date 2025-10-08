using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NewsSite.Application.Interfaces;
using NewsSite.ErrorContext;

namespace NewsSite.Controllers.Write;

public class NewsWriteController(INewsWriteHandler newsWriteHandler) : ApplicationController
{
    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<ActionResult> CreateNews(
        [FromBody] Requests.CreateNewsRequest request,
        CancellationToken cancellationToken)
    {
        var result = await newsWriteHandler.CreateNews(request.ToCommand(), cancellationToken);
        
        return result.ToActionResult();
    }
    
    [HttpPut("{id}")]
    public async Task<IActionResult> PutNews(
        [FromRoute] int id,
        [FromBody] Requests.CreateNewsRequest request,
        CancellationToken cancellationToken)
    {
        var result = await newsWriteHandler.PutNews(id, request.ToCommand(), cancellationToken);
        
        return result.ToActionResult();
    }
    
    [Authorize(Roles = "Admin")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteNews(
        [FromRoute] int id,
        CancellationToken cancellationToken)
    {
        var  result = await newsWriteHandler.DeleteNews(id, cancellationToken);
        
        return result.ToActionResult();
    }
}