using FluentValidation;
using Microsoft.EntityFrameworkCore;
using NewsSite.Application.Handles.Write.Command;
using NewsSite.Application.Interfaces;
using NewsSite.Data;
using NewsSite.ErrorContext;
using NewsSite.Models;

namespace NewsSite.Application.Handles.Write;

public class NewsWriteHandler(WriteDbContext context, IValidator<News> validator) : INewsWriteHandler
{
    public async Task<Result<News, Error>> CreateNews(
        CreateNewsCommand command, 
        CancellationToken cancellationToken)
    {
        var news = MapToEntity(command);

        var validationResult = await validator.ValidateAsync(news, cancellationToken);
        if (!validationResult.IsValid)
        {
            return Result<News, Error>.Failure(ValidationErrorMapper.ToSingleError(validationResult.Errors));
        }

        context.News.Add(news);
        await context.SaveChangesAsync(cancellationToken);
        
        return Result<News, Error>.Success(news);
    }

    private static News MapToEntity(CreateNewsCommand command)
    {
        return new News
        {
            ImageUrl = command.ImageUrl,
            CreatedAt = DateTime.UtcNow,
            Translations = command.Translations.Select(t => new NewsTranslation
            {
                Id = t.Id,
                NewsId = t.NewsId,
                Language = t.Language,
                Title = t.Title,
                Subtitle = t.Subtitle,
                Text = t.Text
            }).ToList()
        };
    }

    public async Task<Result<News, Error>> PutNews(
        int id, 
        CreateNewsCommand command, 
        CancellationToken cancellationToken)
    {
        var existingNews = await context.News
            .Include(n => n.Translations)
            .FirstOrDefaultAsync(n => n.Id == id, cancellationToken);
    
        if (existingNews == null)
            return Result<News, Error>.Failure(Errors.News.NotFound(id));
    
        existingNews.ImageUrl = command.ImageUrl;
    
        foreach (var translationDto in command.Translations)
        {
            var existingTranslation = existingNews.Translations
                .FirstOrDefault(t => t.Language == translationDto.Language);
    
            if (existingTranslation != null)
            {
                existingTranslation.Title = translationDto.Title;
                existingTranslation.Subtitle = translationDto.Subtitle;
                existingTranslation.Text = translationDto.Text;
            }
            else
            {
                existingNews.Translations.Add(new NewsTranslation
                {
                    Language = translationDto.Language,
                    Title = translationDto.Title,
                    Subtitle = translationDto.Subtitle,
                    Text = translationDto.Text
                });
            }
        }
    
        var languagesToKeep = command.Translations.Select(t => t.Language).ToList();
        existingNews.Translations.RemoveAll(t => !languagesToKeep.Contains(t.Language));
    
        var validationResult = await validator.ValidateAsync(existingNews, cancellationToken);
        if (!validationResult.IsValid)
            return Result<News, Error>.Failure(ValidationErrorMapper.ToSingleError(validationResult.Errors));
    
        await context.SaveChangesAsync(cancellationToken);
        return Result<News, Error>.Success(existingNews);
    }
    
    public async Task<Result<News, Error>> DeleteNews(int id, CancellationToken cancellationToken)
    {
        var news = await context.News
            .Include(n => n.Translations)
            .FirstOrDefaultAsync(n => n.Id == id, cancellationToken);
    
        if (news == null)
            return Result<News, Error>.Failure(Errors.News.NotFound(id));
    
        context.News.Remove(news);
        await context.SaveChangesAsync(cancellationToken);
    
        return Result<News, Error>.Success(news);
    }
}