using System.Net;
using System.Net.Http.Json;
using BlogEngine.IntegrationTests.TestDataBuilders;
using BlogEngine.Models;
using Microsoft.AspNetCore.Mvc.Testing;

namespace BlogEngine.IntegrationTests.Controllers;

public class BlogControllerTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;

    public BlogControllerTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory;
        _client = _factory.CreateClient();
    }

    [Fact]
    public async Task Index_ReturnsSuccessAndHtmlContent()
    {
        // Act
        var response = await _client.GetAsync("/");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var content = await response.Content.ReadAsStringAsync();
        Assert.Contains("Blog Posts", content);
    }

    [Fact]
    public async Task Create_Post_ReturnsSuccessAndRedirects()
    {
        // Arrange
        var formData = new Dictionary<string, string>
        {
            ["Title"] = "Integration Test Post",
            ["Content"] = "This is content for integration testing.",
            ["Author"] = "Integration Tester"
        };
        var content = new FormUrlEncodedContent(formData);

        // Create a client that doesn't follow redirects
        var client = _factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false
        });

        // Act
        var response = await client.PostAsync("/Blog/Create", content);

        // Assert
        Assert.Equal(HttpStatusCode.Found, response.StatusCode);
        Assert.Equal("/", response.Headers.Location?.ToString());
    }

    [Fact]
    public async Task Details_ReturnsNotFound_WhenPostDoesNotExist()
    {
        // Act
        var response = await _client.GetAsync("/Blog/Details/999");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task DetailsBySlug_ReturnsNotFound_WhenPostDoesNotExist()
    {
        // Act
        var response = await _client.GetAsync("/blog/non-existent-slug");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
