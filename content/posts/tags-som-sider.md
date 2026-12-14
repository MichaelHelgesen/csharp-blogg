---
published: 2026-12-07
title: Tags som egne sider
tags: [ssg-prosjekt, csharp]
---

**For å samle alle poster med felles emneknagg måtte jeg opprette en egen side for hver tag. Det innebar å utvide med en tag-model, samt en funksjon for å konvertere strenger til denne nye modellen.**

Så langt i utviklingen av mitt SSG-prosjekt var tag-ene kun en liste med strenger som jeg hentet ut fra YAML-headeren i hver post, og samlet i en liste med unike forekomster i `SiteContent`:

```csharp
﻿namespace CsharpBlogg.Generator.Models
{
    internal class SiteContent
    {
        public SiteConfig SiteConfig { get; set; } = new SiteConfig();
        public List<Post> Posts { get; set; } = [];
        public List<Page> Pages { get; set; } = [];
        public List<ContentItem> PostsAndPages => new List<ContentItem>(Posts).Concat(Pages).ToList();
        public List<ContentItem> PublishedPosts { get; set; } = [];
        public List<ContentItem> PublishedPages { get; set; } = [];
        public List<ContentItem> PublishedSlugs { get; set; } = [];
        public List<string> AllTags { get; set; } = [];

        public SiteContent(SiteConfig siteConfig, List<Post> posts, List<Page> pages)
        {
            SiteConfig = siteConfig;
            Posts = posts;
            Pages = pages;
            PublishedPosts = new List<ContentItem>(Posts).Where(c => c.Published != null && c.Published <= DateTime.Now && !string.IsNullOrEmpty(c.Slug) && !c.Draft).ToList();
            PublishedPages = new List<ContentItem>(Pages).Where(c => c.Published != null && c.Published <= DateTime.Now && !string.IsNullOrEmpty(c.Slug) && !c.Draft).ToList();
            PublishedSlugs = new List<ContentItem>(PublishedPosts).Concat(PublishedPages).ToList();
            AllTags = [.. posts.SelectMany(p => p.Tags).Distinct()];
        }
    }
}
```

Her ser du at jeg henter ut alle tag-ene fra de publiserte postene, og samler dem i en liste med unike forekomster.

Utfordringen på dette stadiet var at tag-ene kun var strenger, og ikke objekter som kunne inneholde mer informasjon. Skulle jeg brukt tag-navnene som slug, ville jeg risikert å få problemer med spesialtegn og mellomrom. Jeg trengte derfor å konvertere tag-navnene til objekter som kunne inneholde tittel, slug og template.

## Ny modell for tag-er

Jeg opprettet en ny modell for tag-ene, `Tag.cs`, som arver fra `ContentItem`. Denne modellen har en konstruktør som tar inn tag-navnet, og setter tittel, slug og template. Slug-en genereres ved hjelp av en eksisterende metode for å konvertere strenger til korrekt slug-format.

```csharp
public class Tag: ContentItem
{
    public Tag(string tagName)
    {
        Title = tagName;
        Slug = SlugGenerator.Slug(tagName);
        Template = "tag";
    }
}
```

Spørsmålet videre var hvordan jeg skulle konvertere listen med strenger til en liste med `Tag`-objekter. 

### Konvertering av strenger til tag-objekter

YAML-parseren ser jo etter en property `Tags` med matchende type (liste med strenger). Jeg kunne ikke bare bytte datatypen til `Tag`, for da ville det blitt mismatch mellom datatypene.

Jeg opprettet derfor en ny property i `Post.cs` som heter `RawTags`, og som parseren kan fylle via en alias-funksjon `[YamlMember(Alias = "tags")]`. Det betyr at når parseren ser etter `tags` i YAML-headeren, vil den fylle `RawTags`-listen med strenger.

Deretter opprettet jeg en ny property som heter `Tags`, som er en liste med `Tag`-objekter. Den merkes med `[YamlIgnore]`, slik at parseren ikke prøver å fylle den. 

Listen fylles så ved å konvertere `RawTags` til `Tag`-objekter i metoden `Normalize()`. 

```csharp
public class Post : ContentItem
{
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
```

### Oppdatering av SiteContent

Til slutt måtte jeg oppdatere `SiteContent` til å hente ut tag-ene fra den oppdaterte `Tags`-listen. Jeg endret listetypen fra `string` `Tag`, og brukte dessuten `PublishedPosts` som utgangspunkt. Da vet jeg at kun tag-er fra publiserte poster konverteres til sider.

```csharp
namespace CsharpBlogg.Generator.Models
{
    internal class SiteContent
    {
        public SiteConfig SiteConfig { get; set; } = new SiteConfig();
        public List<Post> Posts { get; set; } = [];
        public List<Page> Pages { get; set; } = [];
        public List<ContentItem> PostsAndPages => new List<ContentItem>(Posts).Concat(Pages).ToList();
        public List<Post> PublishedPosts { get; set; } = [];
        public List<Page> PublishedPages { get; set; } = [];
        public List<ContentItem> PublishedSlugs { get; set; } = [];
        public List<Tag> AllTags { get; set; } = [];

        public SiteContent(SiteConfig siteConfig, List<Post> posts, List<Page> pages)
        {
            SiteConfig = siteConfig;
            Posts = posts;
            Pages = pages;
            PublishedPosts = new List<Post>(Posts).Where(c => c.Published != null && c.Published <= DateTime.Now && !string.IsNullOrEmpty(c.Slug) && !c.Draft).ToList();
            PublishedPages = new List<Page>(Pages).Where(c => c.Published != null && c.Published <= DateTime.Now && !string.IsNullOrEmpty(c.Slug) && !c.Draft).ToList();
            PublishedSlugs = new List<ContentItem>(PublishedPosts).Concat(PublishedPages).ToList();
            AllTags = PublishedPosts
                .SelectMany(post => post.Tags)
                .DistinctBy(tag => tag.Title)
                .OrderBy(tag => tag.Title)
                .ToList();
            PublishedSlugs.AddRange(AllTags);
        }
    }
}
```

De ble også lagt til i listen `PublishedSlugs`, slik at de blir generert som egne sider sammens med postene og sidene.

## HTML-mal for tag-sider

Neste steg var å lage en mal for tag-sidene. Jeg opprettet `tag.html` i `Templates/partials`-mappen, og laget en enkel mal som viser tag-navnet og en liste over alle postene som har den tag-en.

Jeg brukte Scribans `for`-loop for å hente ut alle postene som har den aktuelle tag-en, og sorterte dem etter publiseringsdato i synkende rekkefølge:

```html
{{~ posts = [] ~}}
{{~ for post in sitecontent.published_posts | array.sort "published" | array.reverse ~}}
  {{~ if post.tags && (post.tags | array.map "title" | array.contains contentitem.title) ~}}
    {{~ posts = posts | array.add post ~}}
  {{~ end ~}}
{{~ end ~}}

<h1>Dette er en side for {{ contentitem.title }}</h1>

{{ postlist posts }}
```

## Legge til lenker til tag-sidene

I malen over alle poster måtte jeg også utføre endringer for å hente frem navn og lenke til tag-sidene fra den nye Tag-modellen, og ikke fra strengene. Jeg opprettet en ny partial `taglist.html`, som tar inn en liste med tag-objekter, og lager en liste med lenker til hver tag-side:

```html
 {{- tags = $0 -}}
<ul class="taglist">
	{{~ for tag in tags ~}}
		<li><a href="{{ tag.slug }}.html">#{{ tag.title }}</a></li>
	{{~ end ~}}
</ul>
```

Det virket!:

{{ figure "tag-side.png" "En fungerende tag-side" }}

