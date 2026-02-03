using BlogEngine.Models;
using BlogEngine.Services;
using Microsoft.AspNetCore.Mvc;

namespace BlogEngine.Controllers;

public class BlogController : Controller
{
    private readonly IBlogService _blogService;

    public BlogController(IBlogService blogService)
    {
        _blogService = blogService;
    }

    public async Task<IActionResult> Index()
    {
        var posts = await _blogService.GetAllPostsAsync();
        return View(posts);
    }

    public async Task<IActionResult> Details(int id)
    {
        var post = await _blogService.GetPostByIdAsync(id);
        if (post == null) return NotFound();
        return View(post);
    }

    public async Task<IActionResult> DetailsBySlug(string slug)
    {
        var post = await _blogService.GetPostBySlugAsync(slug);
        if (post == null) return NotFound();
        return View("Details", post);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Create(BlogPost post)
    {
        if (!ModelState.IsValid) return View(post);

        await _blogService.CreatePostAsync(post);
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var post = await _blogService.GetPostByIdAsync(id);
        if (post == null) return NotFound();
        return View(post);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(int id, BlogPost post)
    {
        if (!ModelState.IsValid) return View(post);

        var updatedPost = await _blogService.UpdatePostAsync(id, post);
        if (updatedPost == null) return NotFound();
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _blogService.DeletePostAsync(id);
        if (!result) return NotFound();
        return RedirectToAction(nameof(Index));
    }
}
