namespace CsharpBlogg.Generator.Tests.Utilities;
using CsharpBlogg.Generator.Models;

public class SetSlugTests
{
    [Theory]
    [InlineData("", "", "")]
    [InlineData(" ", " ", " ")]
    [InlineData("--", "--", "--")]
    [InlineData("???", "???", "???")]
    [InlineData(null, null, "???")]
    public void ThrowExceptionIfAllSlugSourceConvertsToEmpty(string? slug, string? title, string filename)
    {
        // Arrange
        var contentItem = new Post
        {
            Slug = slug,
            Title = title,
            Filename = filename
        };

        // Act Assert
        Assert.Throws<InvalidOperationException>(() => contentItem.SetSlug()); 
    }

    [Theory]
    [InlineData("slug", "title", "filename", "slug")]
    [InlineData("", "title", "filename", "title")]
    [InlineData("", "", "filename", "filename")]
    [InlineData(null, "title", "filename", "title")]
    [InlineData(null, null, "filename", "filename")]
    [InlineData(null, "???", "filename", "filename")]
    [InlineData("---", "tittel", "filename", "tittel")]
    public void GenerateSlugInOrder1Slug2Title3Filename(string? slug, string? title, string filename, string expectedSlug)
    {
        // Arrange
        var contentItem = new Post
        {
            Slug = slug,
            Title = title,
            Filename = filename
        };

        // Act
        contentItem.SetSlug();

        // Assert
        Assert.Equal(expectedSlug, contentItem.Slug);
    }
}
