namespace CsharpBlogg.Generator.Tests.Utilities;

using CsharpBlogg.Generator.Utilities;

public class SlugGeneratorTests
{
    [Theory]
    [InlineData("Dette er en tittel med mellomrom mellom ord", "dette-er-en-tittel-med-mellomrom-mellom-ord")]
    [InlineData("Tittel   med       mange  mellomrom", "tittel-med-mange-mellomrom")]
    public void MultipleSpacesBetweenWordsToOneDash(string title, string expectedSlug)
    {
        // Act
        var slug = SlugGenerator.Slug(title);

        // Assert
        Assert.Equal(expectedSlug, slug);
    }

    [Theory]
    [InlineData("    Tittel med luft foran", "tittel-med-luft-foran")]
    [InlineData("Tittel med luft bak     ", "tittel-med-luft-bak")]
    [InlineData("--Tittel med doble streker--", "tittel-med-doble-streker")]
    public void TrimEnds(string title, string expectedSlug)
    {
        // Act
        var slug = SlugGenerator.Slug(title);

        // Assert
        Assert.Equal(expectedSlug, slug);
    }

    [Theory]
    [InlineData("-")]
    [InlineData("")]
    [InlineData("???")]
    public void MissingLettersAndNumbersToEmptySlug(string title)
    {
        // Act
        var slug = SlugGenerator.Slug(title);

        // Assert
        Assert.Empty(slug);
    }

    [Theory]
    [InlineData("¤a%&", "a")]
    [InlineData("@1-2a*^¨", "1-2a")]
    [InlineData("@-a-2a-*^¨", "a-2a")]
    public void RemoveAllButLettersNumbersAndDashes(string title, string expectedSlug)
    {
        // Act
        var slug = SlugGenerator.Slug(title);

        // Assert
        Assert.Equal(expectedSlug, slug);
    }

    [Theory]
    [InlineData("æ", "ae")]
    [InlineData("ø", "o")]
    [InlineData("å", "aa")]
    [InlineData("Æ", "ae")]
    [InlineData("Ø", "o")]
    [InlineData("Å", "aa")]
    public void NorwegianLettersToEnglish(string title, string expectedSlug)
    {
        // Act
        var slug = SlugGenerator.Slug(title);

        // Assert
        Assert.Equal(expectedSlug, slug);
    }

    [Fact]
    public void RemoveDoubleDashes()
    {
        // Arrange
        string title = "dette--er------en--test";

        // Act
        var slug = SlugGenerator.Slug(title);

        // Assert
        Assert.Equal("dette-er-en-test", slug);
    }

    [Fact]
    public void UpperCaseToLowerCase()
    {
        // Arrange
        string title = "ALL CAPS";

        // Act
        var slug = SlugGenerator.Slug(title);

        // Assert
        Assert.Equal("all-caps", slug);
    }
}
