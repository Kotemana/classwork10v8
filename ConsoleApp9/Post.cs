// See https://aka.ms/new-console-template for more information
public class Post
{
    public string id { get; set; }
    public string url { get; set; }
    public string title { get; set; }
    public string description { get; set; }
    public string type { get; set; }
    public int nsfw { get; set; }
    public int upVoteCount { get; set; }
    public int downVoteCount { get; set; }
    public TopComment topComment { get; set; }
    public int creationTs { get; set; }
    public int promoted { get; set; }
    public bool gamFlagged { get; set; }
    public bool isMeme { get; set; }
    public int isVoteMasked { get; set; }
    public int hasLongPostCover { get; set; }
    public Images images { get; set; }
    public string sourceDomain { get; set; }
    public string sourceUrl { get; set; }
    public List<AwardUser> awardUsers { get; set; }
    public int awardState { get; set; }
    public int awardUsersCount { get; set; }
    public int superVotePoints { get; set; }
    public int superVoteUsersCount { get; set; }
    public Creator creator { get; set; }
    public bool isAnonymous { get; set; }
    public int commentsCount { get; set; }
    public Comment comment { get; set; }
    public PostSection postSection { get; set; }
    public List<Tag> tags { get; set; }
    public List<string> annotationTags { get; set; }
    public List<string> interests { get; set; }
}

