// See https://aka.ms/new-console-template for more information
public class Image
{
    public int width { get; set; }
    public int height { get; set; }
    public string url { get; set; }
    public string webpUrl { get; set; }
}


public class Image460
{
    public int width { get; set; }
    public int height { get; set; }
    public string url { get; set; }
    public string webpUrl { get; set; }
}

public class Image460sv
{
    public int width { get; set; }
    public int height { get; set; }
    public string url { get; set; }
    public int hasAudio { get; set; }
    public int duration { get; set; }
    public string vp8Url { get; set; }
    public string h265Url { get; set; }
    public string av1Url { get; set; }
}

public class Image700
{
    public int width { get; set; }
    public int height { get; set; }
    public string url { get; set; }
    public string webpUrl { get; set; }
}

public class ImageFbThumbnail
{
    public int width { get; set; }
    public int height { get; set; }
    public string url { get; set; }
}

public class ImageMetaByType
{
    public string type { get; set; }
    public Image image { get; set; }
    public ImageXLarge imageXLarge { get; set; }
}

public class Images
{
    public Image700 image700 { get; set; }
    public Image460 image460 { get; set; }
    public ImageFbThumbnail imageFbThumbnail { get; set; }
    public Image460sv image460sv { get; set; }
}

public class ImageXLarge
{
    public int width { get; set; }
    public int height { get; set; }
    public string url { get; set; }
}

public class Medium
{
    public ImageMetaByType imageMetaByType { get; set; }
    public SourceMeta sourceMeta { get; set; }
    public string hash { get; set; }
}
