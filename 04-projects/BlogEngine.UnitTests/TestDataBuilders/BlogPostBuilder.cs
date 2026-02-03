using BlogEngine.Models;
using Tests.Common;

namespace BlogEngine.UnitTests.TestDataBuilders;

public class BlogPostBuilder : TestDataBuilder<BlogPost>
{
    protected override BlogPost CreateEntity()
    {
        return new BlogPost
        {
            Title = "Test Post",
            Content = "Test content",
            Author = "Test Author"
        };
    }

    public BlogPostBuilder WithTitle(string title)
    {
        Entity.Title = title;
        return this;
    }

    public BlogPostBuilder WithContent(string content)
    {
        Entity.Content = content;
        return this;
    }

    public BlogPostBuilder WithAuthor(string author)
    {
        Entity.Author = author;
        return this;
    }
}
