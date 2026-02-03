using BlogEngine.Models;

namespace BlogEngine.Services;

public interface IBlogService
{
    Task<IEnumerable<BlogPost>> GetAllPostsAsync();
    Task<BlogPost?> GetPostByIdAsync(int id);
    Task<BlogPost?> GetPostBySlugAsync(string slug);
    Task<BlogPost> CreatePostAsync(BlogPost post);
    Task<BlogPost?> UpdatePostAsync(int id, BlogPost post);
    Task<bool> DeletePostAsync(int id);
}
