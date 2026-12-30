---
published: 2026-12-15
title: Testing av metoder
tags: [ssg-prosjekt, csharp, testing]
---
**Etter å ha laget to enkle testfiler av metoder i bloggprosjektet mitt innser jeg hvor nyttig og viktig det er. I tillegg til å finne feil, var det lettere å finne mangler og edge-cases i koden.**

I .NET er xUnit det mest utbredte og populære rammeverket for testing av kode. Jeg har lite erfaring med testing generelt, så jeg måtte begynne helt på bunn.

## Installasjon

Slik jeg forstår det, er det anbefalt å:

1. Opprette testingen som et eget prosjekt.
2. Samle hovedprosjektet og testprosjektet i en felles løsning (solution).
3. Legge til en prosjektreferanse fra testprosjektet til hovedprosjektet.

Første steg opprettes enkelt med en kommando fra terminalen:

```xml
dotnet new xunit -n CsharpBlogg.Generator.Tests -o tests/CsharpBlogg.Generator.Tests
```

Jeg hadde allerede en `.slnx`-fil, så jeg la enkelt til testprosjektet fra terminalen:

```xml
dotnet sln add tests/CsharpBlogg.Generator.Tests/CsharpBlogg.Generator.Tests.csproj
```

Da ser filen slik ut:

```xml
<Solution>
  <Folder Name="/src/">
    <Project Path="src/CsharpBlogg.Generator/CsharpBlogg.Generator.csproj" />
  </Folder>
  <Folder Name="/tests/">
    <Project Path="tests/CsharpBlogg.Generator.Tests/CsharpBlogg.Generator.Tests.csproj" />
  </Folder>
</Solution>
```

Tredje steg er å legge til en referanse til hovedprosjektet fra testprosjektet. 

```xml
dotnet add tests/CsharpBlogg.Generator.Tests/CsharpBlogg.Generator.Tests.csproj reference src/CsharpBlogg.Generator/CsharpBlogg.Generator.csproj
```

Fordelen med dette er blant annet:

- Én sannhetskilde. Vi kan skrive `using` og bruke metoder fra hovedprosjektet uten å kopiere kode/filer.
- Kompilering og byggerekkefølge. En referanse forteller at hovedprosjektet skal bygges først, og at testprosjektet skal forholde seg til `.dll`-filen.
- Enveis avhengighet. Hovedprosjektet trenger ikke å vite noe om testprosjektet.
- Ikke automatisk fri tilgang. Synlighetsreglene i C# gjelder fortsatt.

## Testoppsettet

Jeg lærte at testfilene gjerne navngis med navnet på metoden man ønsker å teste.

Jeg startet derfor med å opprette `SlugGeneratorTests.cs`. Her testes en metode som konverterer metadata, tittel eller filnavn til en slug.

Filen ble etablert som følger:

```csharp
namespace CsharpBlogg.Generator.Tests.Utilities;
using CsharpBlogg.Generator.Utilities;

public class SlugGeneratorTests
{
}
```

Her ser vi for øvrig eksempel på `using` i testprosjektet, som er tilgjengelig via referansen til hovedprosjektet nevnt i avsnittet over.

Deretter leste jeg om testmønsteret "arrange, act, assert", og forskjellene mellom "theory" og "fact".

### Fact

Skal man teste ett fast scenario, så bruker man gjerne "fact". Det er en test uten parametere som alltid sjekker det samme. 

Den er typisk å bruke når det ikke finnes naturlige varianter, eller når en sjekker én spesifikk situasjon (for eksempel UpperCaseToLowerCase).

```csharp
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
```

### Testmønsteret 

I eksempelet over ser vi også et eksempel på testmønsteret AAA. 

Man starter med "arrange" eller oppsett. Her gjør man klart det testen trenger, om det er inputdata, avhengigheter/objekter eller forventede verdier.

"Act" er handlingen, selve operasjonen man vil teste.

"Assert" er påstanden eller sjekken som kontrollerer utfallet. Ofte er det en sammenligning (`Assert.Equal(expected, slug)`), men det kan også være en tilstandssjekk som Assert.Empty(slug), Assert.True(...) eller at et unntak blir kastet. Det finnes mange typer.

### Theory 

```csharp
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
```

"Theory" derimot utfører samme test på flere ulike varianter. Det er en test med parametre (som "inlinedata" vist i eksempelet) som kjører en gang per rad.

I testrapporten dukker hver rad opp som separate kjøringer, noe som gjør det lett å se hvilken variant som eventuelt feiler. 

Derfor er det også en fordel å holde testene uavhengige, med ett tydelig ansvar per test. Ikke jag 100 % dekning på bekostning av det viktigste eller mest feilutsatte.

Oppsummert kan vi si at hver testmetode representerer én regel og [Theory] med [InlineData] brukes for varianter av samme regel.

### Navnekonvensjon

Det er også verdt å nevne navngivningen av testmetodene. Navnet bør beskrive regelen fremfor enkeltrader eller generell handling.

Som for eksempel `MultipleSpacesBetweenWordsToOneDash` fremfor `SpaceToDash` eller `SlugGeneratorWithSpace`

## Hvorfor teste?

Testing gjør koden bedre og mer robust, og ikke minst hjelper deg som programmerer til å finne feil. Det opplevde jeg nesten med en gang.

Underveis ble flere skjulte antakelser synlige: 

- At valg av slug-grunnlag (YAML, tittel eller filnavn) hører hjemme utenfor SlugGenerator.
- Hva som skjer når en tittel gir tom slug (for eksempel "???")
- Hvordan norske bokstaver (æ/ø/å og Æ/Ø/Å) håndteres


## Hva mer lærte jeg?

- Test atferd (hva metoden gir tilbake), ikke intern implementasjon som lett endres ved refaktorering.
- En test uten Assert (eller som aldri kaller koden som testes) kan bestå uten å bevise noe; det er verdifullt å se en test feile («bli rød») minst én gang.
- Å skrive tester avslører uavklarte designvalg og skjulte antakelser (som .html-suffiks i slug, ø -> o vs. æ -> ae / å -> aa, og tom slug ved "???").
- Definer forventet atferd på forhånd: Skriv ned input og forventet output før jeg koder eller endrer kode, og unngå å kopiere selve implementasjonslogikken inn i testen.
- Unngå overflødige varianter og blandede regler: Fjern rader som ikke tilfører noe nytt, behold kun varianter som gir ny innsikt, og unngå å blande to ulike regler i samme testmetode eller testrad.

## Begge testfilene

Under følger de to jeg laget, og som nå kan kjøres med kommandoen `dotnet test`.

### SlugGeneratorTests

```csharp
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

```

### SetSlugTests

```csharp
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
```