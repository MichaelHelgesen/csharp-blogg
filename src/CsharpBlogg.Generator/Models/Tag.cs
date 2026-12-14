using CsharpBlogg.Generator.Utilities;
namespace CsharpBlogg.Generator.Models;

public class Tag: ContentItem
{
    public Tag(string tagName)
    {
        Title = tagName;
        Slug = SlugGenerator.Slug(tagName);
        Template = "tag";
    }
}