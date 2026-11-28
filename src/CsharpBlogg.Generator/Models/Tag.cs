namespace CsharpBlogg.Generator.Models;

public class Tag : ContentItem
{
    public string TagName { get; set; } = "undefined";

    public override void Normalize()
    {
        base.Normalize();
        TagName = TagName.ToLowerInvariant(); // Gjør alle tags til små bokstaver
    }

}