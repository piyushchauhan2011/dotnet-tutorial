using BlogEngine.Models;

namespace BlogEngine.Services;

public class BlogService : IBlogService
{
    private readonly List<BlogPost> _posts = new();
    private int _nextId = 1;

    public Task<IEnumerable<BlogPost>> GetAllPostsAsync()
    {
        return Task.FromResult(_posts.AsEnumerable());
    }

    public Task<BlogPost?> GetPostByIdAsync(int id)
    {
        return Task.FromResult(_posts.FirstOrDefault(p => p.Id == id));
    }

    public Task<BlogPost?> GetPostBySlugAsync(string slug)
    {
        return Task.FromResult(_posts.FirstOrDefault(p => p.Slug == slug));
    }

    public Task<BlogPost> CreatePostAsync(BlogPost post)
    {
        post.Id = _nextId++;
        post.CreatedAt = DateTime.UtcNow;
        _posts.Add(post);
        return Task.FromResult(post);
    }

    public Task<BlogPost?> UpdatePostAsync(int id, BlogPost updatedPost)
    {
        var existingPost = _posts.FirstOrDefault(p => p.Id == id);
        if (existingPost == null) return Task.FromResult<BlogPost?>(null);

        existingPost.Title = updatedPost.Title;
        existingPost.Content = updatedPost.Content;
        existingPost.Author = updatedPost.Author;
        existingPost.UpdatedAt = DateTime.UtcNow;

        return Task.FromResult<BlogPost?>(existingPost);
    }

    public Task<bool> DeletePostAsync(int id)
    {
        var post = _posts.FirstOrDefault(p => p.Id == id);
        if (post == null) return Task.FromResult(false);

        _posts.Remove(post);
        return Task.FromResult(true);
    }
}
