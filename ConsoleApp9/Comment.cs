// See https://aka.ms/new-console-template for more information
public class Comment
{
    public string listType { get; set; }
    public int updateTs { get; set; }
    public string latestCommentText { get; set; }
    public string opToken { get; set; }
    public bool canAnonymous { get; set; }
    public int pinnedCommentCount { get; set; }
}

