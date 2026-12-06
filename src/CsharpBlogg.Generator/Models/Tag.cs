using YamlDotNet.Core;

namespace CsharpBlogg.Generator.Models;

public class Tag: ContentItem
{
    //public string TagName { get; set; } = "undefined";

    public Tag(string tagName)
    {
        Title = tagName;
        Slug = tagName;
        Template = "tag";
        Html = "Dette er en tag";
    }

}