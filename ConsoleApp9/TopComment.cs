// See https://aka.ms/new-console-template for more information
public class TopComment
{
    public string commentId { get; set; }
    public Author author { get; set; }
    public string type { get; set; }
    public List<Medium> media { get; set; }
    public string text { get; set; }
    public int likeCount { get; set; }
    public int dislikeCount { get; set; }
    public int timestamp { get; set; }
}

