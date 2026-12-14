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
