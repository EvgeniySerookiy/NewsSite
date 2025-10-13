using Dapper;
using NewsSite.Application.Dtos;
using NewsSite.Application.Interfaces;
using NewsSite.Controllers.Read.Requests;
using NewsSite.ErrorContext;
using NewsSite.Interfaces;

namespace NewsSite.Application.Handles.Read;

public class NewsReadHandler(ISqlConnectionFactory sqlConnectionFactory) : INewsReadHandler
{
    public async Task<Result<IEnumerable<GetNewsRequest>, Error>> GetAllNews(
        CancellationToken cancellationToken)
    {
        try
        {
            using var connection = sqlConnectionFactory.Connection();

            var sql = @"
            SELECT
                n.""Id"" AS Id,
                n.""ImageUrl"",
                t.""Id"" AS ""TranslationId"",
                t.""Language"",
                t.""Title"",
                t.""Subtitle"",
                t.""Text""
            FROM ""News"" n
            LEFT JOIN ""NewsTranslation"" t ON n.""Id"" = t.""NewsId""
            ORDER BY n.""CreatedAt"" DESC;
        ";

            var newsDictionary = new Dictionary<int, GetNewsRequest>();

            await connection.QueryAsync<GetNewsRequest, ReadNewsTranslationDto, GetNewsRequest>(
                new CommandDefinition(
                    commandText: sql,
                    cancellationToken: cancellationToken
                ),
                (news, translation) =>
                {
                    if (!newsDictionary.TryGetValue(news.Id, out var newsEntry))
                    {
                        newsEntry = news;
                        newsEntry.Translations = new List<ReadNewsTranslationDto>();
                        newsDictionary.Add(newsEntry.Id, newsEntry);
                    }

                    if (translation != null)
                        newsEntry.Translations.Add(translation);

                    return newsEntry;
                },
                splitOn: "TranslationId"
            );

            return Result<IEnumerable<GetNewsRequest>, Error>.Success(newsDictionary.Values);
        }
        catch (Exception ex)
        {
            return Result<IEnumerable<GetNewsRequest>, Error>.Failure(Errors.News.Database(ex.Message));
        }
    }


    public async Task<Result<IEnumerable<GetNewsRequest>, Error>> GetLatestNews(
        int count,
        CancellationToken cancellationToken)
    {
        if (count <= 0)
            return Result<IEnumerable<GetNewsRequest>, Error>.Failure(Errors.News.InvalidCount(count));

        try
        {
            using var connection = sqlConnectionFactory.Connection();

            var parameters = new DynamicParameters();
            parameters.Add("@Count", count);

            var sql = @"
                SELECT
                    n.""Id"" AS ""Id"",
                    n.""ImageUrl"",
                    t.""Id"" AS ""TranslationId"",
                    t.""Language"",
                    t.""Title"",
                    t.""Subtitle"",
                    t.""Text""
                FROM ""News"" n
                INNER JOIN (
                SELECT ""Id""
                FROM ""News""
                ORDER BY ""CreatedAt"" DESC
                LIMIT @Count
                ) AS LatestNews ON n.""Id"" = LatestNews.""Id""
                LEFT JOIN ""NewsTranslation"" t ON n.""Id"" = t.""NewsId""
                ORDER BY n.""CreatedAt"" DESC;
        ";

            var newsDictionary = new Dictionary<int, GetNewsRequest>();

            var result = await connection.QueryAsync<GetNewsRequest, ReadNewsTranslationDto, GetNewsRequest>(
                new CommandDefinition(
                    commandText: sql,
                    parameters: parameters,
                    cancellationToken: cancellationToken
                ),
                (news, translation) =>
                {
                    if (!newsDictionary.TryGetValue(news.Id, out var newsEntry))
                    {
                        newsEntry = news;
                        newsEntry.Translations = new List<ReadNewsTranslationDto>();
                        newsDictionary.Add(newsEntry.Id, newsEntry);
                    }

                    if (translation != null)
                        newsEntry.Translations.Add(translation);

                    return newsEntry;
                },
                splitOn: "TranslationId"
            );
            
            return Result<IEnumerable<GetNewsRequest>, Error>.Success(newsDictionary.Values);
        }
        catch (Exception ex)
        {
            return Result<IEnumerable<GetNewsRequest>, Error>.Failure(Errors.News.Database(ex.Message));
        }
    }

    public async Task<Result<GetNewsRequest, Error>> GetNewsById(
        int id, 
        CancellationToken cancellationToken)
    {
        try
        {
            using var connection = sqlConnectionFactory.Connection();

            var parameters = new DynamicParameters();
            parameters.Add("@Id", id);

            var sql = @"
            SELECT
                n.""Id"" AS Id,
                n.""ImageUrl"",
                t.""Id"" AS ""TranslationId"",
                t.""Language"",
                t.""Title"",
                t.""Subtitle"",
                t.""Text""
            FROM ""News"" n
            LEFT JOIN ""NewsTranslation"" t ON n.""Id"" = t.""NewsId""
            WHERE n.""Id"" = @Id;
        ";
            GetNewsRequest newsEntry = null;

            await connection.QueryAsync<GetNewsRequest, ReadNewsTranslationDto, GetNewsRequest>(
                sql,
                (news, translation) =>
                {
                    if (newsEntry == null)
                    {
                        newsEntry = news;
                        newsEntry.Translations = new List<ReadNewsTranslationDto>();
                    }

                    if (translation != null)
                        newsEntry.Translations.Add(translation);

                    return newsEntry;
                },
                parameters,
                splitOn: "TranslationId"
            );

            if (newsEntry == null)
            {
                return Result<GetNewsRequest, Error>.Failure(Errors.News.NotFound(id));
            }
            
            return Result<GetNewsRequest, Error>.Success(newsEntry);
            
        }
        catch (Exception ex)
        {
            return Result<GetNewsRequest, Error>.Failure(Errors.News.Database(ex.Message));
        }
    }
}