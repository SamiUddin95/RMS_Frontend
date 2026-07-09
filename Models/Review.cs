namespace ORM.Frontend.Models;

public class Review
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public int Rating { get; set; }
    public int FoodRating { get; set; }
    public int ServiceRating { get; set; }
    public int AmbianceRating { get; set; }
    public string? Comment { get; set; }
    public float? SentimentScore { get; set; }
    public string? SentimentLabel { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class CreateReview
{
    public int OrderId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public int Rating { get; set; }
    public int FoodRating { get; set; }
    public int ServiceRating { get; set; }
    public int AmbianceRating { get; set; }
    public string? Comment { get; set; }
}
