using BlogEngine.Services;
using BlogEngine.UnitTests.TestDataBuilders;

namespace BlogEngine.UnitTests.Services;

public class BlogServiceTests
{
    private readonly BlogService _blogService;

    public BlogServiceTests()
    {
        _blogService = new BlogService();
    }

    [Fact]
    public async Task CreatePostAsync_ShouldCreatePostWithId()
    {
        // Arrange
        var post = new BlogPostBuilder().Build();

        // Act
        var result = await _blogService.CreatePostAsync(post);

        // Assert
        Assert.NotNull(result);
        Assert.True(result.Id > 0);
        Assert.Equal(post.Title, result.Title);
        Assert.Equal(post.Content, result.Content);
        Assert.Equal(post.Author, result.Author);
    }

    [Fact]
    public async Task GetAllPostsAsync_ShouldReturnAllPosts()
    {
        // Arrange
        var post1 = new BlogPostBuilder().WithTitle("Post 1").Build();
        var post2 = new BlogPostBuilder().WithTitle("Post 2").Build();
        await _blogService.CreatePostAsync(post1);
        await _blogService.CreatePostAsync(post2);

        // Act
        var result = await _blogService.GetAllPostsAsync();

        // Assert
        Assert.Equal(2, result.Count());
    }

    [Fact]
    public async Task GetPostByIdAsync_ShouldReturnPost_WhenExists()
    {
        // Arrange
        var post = new BlogPostBuilder().Build();
        var createdPost = await _blogService.CreatePostAsync(post);

        // Act
        var result = await _blogService.GetPostByIdAsync(createdPost.Id);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(createdPost.Id, result.Id);
    }

    [Fact]
    public async Task GetPostByIdAsync_ShouldReturnNull_WhenNotExists()
    {
        // Act
        var result = await _blogService.GetPostByIdAsync(999);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task GetPostBySlugAsync_ShouldReturnPost_WhenExists()
    {
        // Arrange
        var post = new BlogPostBuilder().WithTitle("My Test Post").Build();
        var createdPost = await _blogService.CreatePostAsync(post);

        // Act
        var result = await _blogService.GetPostBySlugAsync("my-test-post");

        // Assert
        Assert.NotNull(result);
        Assert.Equal(createdPost.Id, result.Id);
    }

    [Fact]
    public async Task UpdatePostAsync_ShouldUpdatePost_WhenExists()
    {
        // Arrange
        var post = new BlogPostBuilder().Build();
        var createdPost = await _blogService.CreatePostAsync(post);
        var updatedPost = new BlogPostBuilder()
            .WithTitle("Updated Title")
            .WithContent("Updated Content")
            .Build();

        // Act
        var result = await _blogService.UpdatePostAsync(createdPost.Id, updatedPost);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Updated Title", result.Title);
        Assert.Equal("Updated Content", result.Content);
        Assert.NotNull(result.UpdatedAt);
    }

    [Fact]
    public async Task UpdatePostAsync_ShouldReturnNull_WhenNotExists()
    {
        // Arrange
        var post = new BlogPostBuilder().Build();

        // Act
        var result = await _blogService.UpdatePostAsync(999, post);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task DeletePostAsync_ShouldReturnTrue_WhenExists()
    {
        // Arrange
        var post = new BlogPostBuilder().Build();
        var createdPost = await _blogService.CreatePostAsync(post);

        // Act
        var result = await _blogService.DeletePostAsync(createdPost.Id);

        // Assert
        Assert.True(result);
        var deletedPost = await _blogService.GetPostByIdAsync(createdPost.Id);
        Assert.Null(deletedPost);
    }

    [Fact]
    public async Task DeletePostAsync_ShouldReturnFalse_WhenNotExists()
    {
        // Act
        var result = await _blogService.DeletePostAsync(999);

        // Assert
        Assert.False(result);
    }
}
