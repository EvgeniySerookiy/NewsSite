namespace NewsSite.Models;

public class NewsTranslation
{
    public int Id { get; set; }
    public int NewsId { get; set; }
    public string Language { get; set; }
    public string Title { get; set; }
    public string Subtitle { get; set; }
    public string Text { get; set; }
}