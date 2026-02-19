using System.Text.Json;

var response = JsonSerializer.Deserialize<NineGagResponse>(File.ReadAllText("Data.json"));
Console.WriteLine(response.data.posts.Count);

var topRated = response.data.posts.OrderByDescending(x => x.upVoteCount).FirstOrDefault();
Console.WriteLine($"Top rated post: {topRated.title} with {topRated.upVoteCount} upvotes.");