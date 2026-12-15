---
published: 2026-12-15
title: Testing av metoder
---
> [!Tip]
> dfs
Oppsummering
Hele økten følger din første reise inn i testing i C# med xUnit på CsharpBlogg.Generator (etter en kort start i Node). Den går fra overordnet testfilosofi og prosjektstruktur til å bygge, feilsøke, rydde opp og fullføre testklassen SlugGeneratorTests.

Grunnlag, struktur og oppstart: Du lærte Arrange – Act – Assert, testpyramiden (enhetstester nederst, deretter integrasjons- og ende-til-ende-tester) og hvorfor tester bør ligge i et eget prosjekt ved siden av src (for eksempel tests/CsharpBlogg.Generator.Tests/) knyttet sammen i en .sln / .slnx i roten. Du fikk på plass prosjektreferanse fra testprosjektet til generatoren, løste dotnet run --project ved flere prosjekter og oppdaget at malens tomme UnitTest1.Test1 kjørte før egen testfil var på plass.

Iterasjon og regeloppdeling i SlugGeneratorTests: Du begynte med én [Theory] som blandet flere mellomrom- og trim-tilfeller, prøvde å dele opp i flere [Fact]-metoder (hvor du mistet varianter og kalte testen uten å kalle SlugGenerator i ett forsøk), og landet til slutt på en struktur der hver testmetode representerer én regel og [Theory] med [InlineData] brukes for varianter av samme regel.

Designvalg og ferdig testklasse: Underveis ble flere skjulte antakelser synlige: at valg av slug-grunnlag (YAML, tittel eller filnavn) hører hjemme utenfor SlugGenerator, hva som skjer når en tittel gir tom slug (for eksempel "???"), hvordan norske bokstaver (æ/ø/å og Æ/Ø/Å) håndteres, og at navngivning bør beskrive regelen fremfor enkeltrader. Til slutt endte du med en ryddig og komplett SlugGeneratorTests-klasse klar for commit.

Hva spurte jeg om / forsto jeg ikke?
Grunnleggende tilnærming og oppsett: Du spurte etter en overordnet tilnærming og prinsipper for tidlig testing i C# (med kun kort erfaring fra Node), om testprosjektet skal ligge i /src, og hvordan du oppretter prosjekt, løsning og referanse med dotnet.

Kommandoer, stier og prosjektreferanser: Du møtte feil på retning/sti med dotnet add ... reference ... og lurte på hvorfor dotnet run krevde --project etter at testprosjektet kom til.

Første test og kjøring: Du prøvde først SlugGeneratorWithSpace og Test1, brukte Arrange som variabelnavn, kalte SlugGenerator(title) som en metode, la forventet verdi i result under //Assert, savnet autofullføring på Assert og så at UnitTest1.Test1 kjørte i stedet for din egen test.

Struktur og sammenslåing av tester: Du spurte om reglene burde deles i [Fact]-metoder, om du burde lage en ny klasse for neste test, og testet med .html på slutten av forventet slug.

Design- og grensetilfeller underveis:

Du pekte på at manglende tittel fører til bruk av filnavn, og lurte på hvordan det henger sammen med slug-testing.

Du prøvde en variant av EmptyTitleOrSingleDashToEmptySlug der Assert.Equal sjekket expectedSlug mot "" uten å kalle SlugGenerator.Slug(title), og spurte om rekkefølgen i Assert.Equal / Assert.Empty.

Du jobbet deg frem til bedre testnavn (som MissingLettersAndNumbersToEmptySlug og UpperCaseToLowerCase) og skilde ut ÆØÅ i egne rader i NorwegianLettersToEnglish fremfor å blande det inn i UpperCaseToLowerCase.

Hva lærte jeg?
Arrange – Act – Assert: Sett opp data/forventninger, kall metoden, og bekreft utfallet (for eksempel med Assert.Equal(expected, actual) eller Assert.Empty(slug)).

Testprinsipper og arbeidsvaner:

Test atferd (hva metoden gir tilbake), ikke intern implementasjon som lett endres ved refaktorering.

Hold testene uavhengige, ha ett tydelig ansvar per test, og ikke jag 100 % dekning på bekostning av det viktigste eller mest feilutsatte.

En test uten Assert (eller som aldri kaller koden som testes) kan bestå uten å bevise noe; det er verdifullt å se en test feile («bli rød») minst én gang.

Å skrive tester avslører uavklarte designvalg og skjulte antakelser (som .html-suffiks i slug, ø -> o vs. æ -> ae / å -> aa, og tom slug ved "???").

.NET-struktur og xUnit-mønstre:

Legg testprosjektet utenfor src (for eksempel tests/...) i en løsning (.sln / .slnx) med referanse fra tester til produktkode, og speil mappestruktur og klassenavn (SlugGeneratorTests).

Bruk [Fact] for ett konkret tilfelle og [Theory] med [InlineData] for flere varianter av én og samme regel – uten å slå sammen ulike regler til én stor teori.

Gi tester navn som beskriver regelen (og ikke bare enkeltradene), og plasser tester for fallback/grunnlag der den logikken faktisk hører hjemme.

Hva må jeg huske på?
Definer forventet atferd på forhånd: Skriv ned input og forventet output før du koder eller endrer kode, og unngå å kopiere selve implementasjonslogikken inn i testen.

Sjekk at riktig test faktisk kjører og kan feile: Bekreft at testen oppdages av testkjøreren, fjern eller gi nytt navn til ubrukte maltester, og se at testen feiler når forventet verdi eller atferd brytes.

Unngå overflødige varianter og blandede regler: Fjern rader som ikke tilfører noe nytt, behold kun varianter som gir ny innsikt, og unngå å blande to ulike regler i samme testmetode eller testrad.

Håndter synlighet, editor-last og stier riktig: Husk InternalsVisibleTo hvis interne klasser skal testes, sjekk at editor/løsning har lastet begge prosjektene ved manglende autofullføring, og bruk relative stier fremfor maskinspesifikke absolutte stier.

Dokumenter bevisste valg: Når du lander på en regel (som ø -> o eller håndtering av tom slug), er testen en tydelig dokumentasjon på valget.

Sjekkliste for neste test
[ ] Avklar hvilket ansvar/klasse neste test skal gjelde (for eksempel valg av slug-grunnlag mellom YAML, tittel og filnavn, og hva som skjer når slugen blir tom).

[ ] Lag testklassen i riktig mappe under testprosjektet med navnerom som speiler prosjekt- og mappestrukturen, og med Tests-suffiks.

[ ] Velg [Fact] for enkeltstående tilfeller eller [Theory] med [InlineData] for flere varianter av én regel, og gi metoden et navn som beskriver regelen.

[ ] Skriv tydelige Arrange, Act og Assert-deler, der metoden som testes faktisk kalles og resultatet sjekkes med riktig Assert-metode og argumentrekkefølge.

[ ] Lagre filen, kjør dotnet test (og bekreft testoppføringen/resultatet), se testen bli grønn, og test gjerne at den blir rød med en meningsfull feilmelding før du går videre.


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