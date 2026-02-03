using Microsoft.Playwright;

namespace TodoApi.E2ETests;

public class UITests
{
    [Fact]
    public async Task HomePage_LoadsAndShowsTodos()
    {
        // Note: This test assumes the app is running on http://localhost:5000
        // In a real CI/CD, you'd start the app programmatically

        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions { Headless = false });
        var page = await browser.NewPageAsync();

        // Navigate to home page
        await page.GotoAsync("http://localhost:5000");

        // Check title
        var title = await page.TitleAsync();
        Assert.Contains("Todo", title);

        // Check if todos are displayed
        var todoTable = page.Locator("table");
        await todoTable.WaitForAsync();

        var rows = page.Locator("tbody tr");
        var count = await rows.CountAsync();
        Assert.True(count > 0, "Should have at least one todo");

        // Wait a bit to see the UI
        await Task.Delay(3000);
    }

    [Fact]
    public async Task ApiEndpoint_ReturnsTodos()
    {
        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync();
        var page = await browser.NewPageAsync();

        // Navigate to API endpoint
        var response = await page.APIRequest.GetAsync("http://localhost:5000/api/todos");

        Assert.Equal(200, response.Status);
        var json = await response.JsonAsync();
        Assert.NotNull(json);
    }
}
