using BlogEngine.Models;
using Tests.Common;

namespace BlogEngine.IntegrationTests.TestDataBuilders;

public class BlogPostBuilder : TestDataBuilder<BlogPost>
{
    protected override BlogPost CreateEntity()
    {
        return new BlogPost
        {
            Title = "Integration Test Post",
            Content = "This is content for integration testing.",
            Author = "Integration Tester"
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
