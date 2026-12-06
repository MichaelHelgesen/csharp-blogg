using CsharpBlogg.Generator.Models;

namespace CsharpBlogg.Generator.Services
{
    public static class TagIndex
    {
        public static List<Tag> TagToHtml(List<string> tagArray)
        {
            List<Tag> TagObjects = new();

            foreach (var tag in tagArray)
            {
                Tag tagItem = new(tag);
                TagObjects.Add(tagItem);
            }

            return TagObjects;
        }
    }
}
