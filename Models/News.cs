namespace NewsSite.Models;

public class News
{
    public int Id { get; set; }
    public string ImageUrl { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public List<NewsTranslation> Translations { get; set; } = new();
}