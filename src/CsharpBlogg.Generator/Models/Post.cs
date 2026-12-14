using YamlDotNet.Serialization;

namespace CsharpBlogg.Generator.Models;

public class Post : ContentItem
{
    // YAML-parseren fyller denne (hvis du bruker YamlDotNet, bruk [YamlMember(Alias = "tags")])
    // Hvis parseren mapper på property-navn automatisk, kan du kalle denne TagsRaw eller lignende
    [YamlMember(Alias = "tags")]
    public List<string> RawTags { get; set; } = new();

    [YamlIgnore]
    public List<Tag> Tags { get; private set; } = new();

    public override void Normalize()
    {
        base.Normalize();

        if (RawTags.Count == 0)
            RawTags.Add("no-tag");

        Tags = RawTags
            .Select(tag => new Tag(tag.ToLowerInvariant()))
            .ToList();
    }
}