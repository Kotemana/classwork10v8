// See https://aka.ms/new-console-template for more information
public class AwardUser
{
    public string userId { get; set; }
    public string accountId { get; set; }
    public string username { get; set; }
    public string fullName { get; set; }
    public string emojiStatus { get; set; }
    public string about { get; set; }
    public string avatarUrl { get; set; }
    public string profileUrl { get; set; }
    public bool isActivePro { get; set; }
    public bool isActiveProPlus { get; set; }
    public bool isVerifiedAccount { get; set; }
    public List<Achievement> achievements { get; set; }
    public int creationTs { get; set; }
    public int activeTs { get; set; }
    public Preferences preferences { get; set; }
}

