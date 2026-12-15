namespace QuickInfoService.Services;

public sealed record QuickInfoEntry(
    string Term,
    string Category,
    string Summary,
    string Signature,
    string Example);

public sealed class QuickInfoService
{
    private static readonly IReadOnlyDictionary<string, QuickInfoEntry> Entries =
        new Dictionary<string, QuickInfoEntry>(StringComparer.OrdinalIgnoreCase)
        {
            ["async/await"] = new(
                "async/await",
                "C# language",
                "Write asynchronous code with a readable, sequential style. An async method can await tasks without blocking the calling thread.",
                "async Task MethodNameAsync()",
                "public async Task<string> LoadAsync()\n{\n    return await httpClient.GetStringAsync(\"/api/items\");\n}"),
            ["Blazor"] = new(
                "Blazor",
                "ASP.NET Core",
                "Build interactive web UIs with reusable Razor components written in C#. This demo uses server-side interactivity.",
                "@page \"/\"",
                "<button @onclick=\"Increment\">Clicked @count times</button>"),
            ["Dependency injection"] = new(
                "Dependency injection",
                "ASP.NET Core",
                "Provide a class with its dependencies instead of constructing them directly. ASP.NET Core manages registrations and lifetimes.",
                "builder.Services.AddSingleton<IClock, SystemClock>();",
                "public sealed class GreetingService(IClock clock)\n{\n    public string GetGreeting() => $\"Hello at {clock.Now:t}\";\n}"),
            ["LINQ"] = new(
                "LINQ",
                "C# language",
                "Query collections with a consistent syntax using standard operators such as Where, Select, and OrderBy.",
                "source.Where(predicate).Select(selector)",
                "var names = people\n    .Where(person => person.IsActive)\n    .Select(person => person.Name);"),
            ["Minimal API"] = new(
                "Minimal API",
                "ASP.NET Core",
                "Create HTTP APIs with a concise endpoint-focused programming model, without requiring controller classes.",
                "app.MapGet(\"/api/items\", handler);",
                "app.MapGet(\"/api/hello\", () => Results.Ok(new { message = \"Hello\" }));"),
            ["QuickInfoService"] = new(
                "QuickInfoService",
                "This demo",
                "A small backend service that looks up sample .NET concepts. The Blazor page and JSON API both use this same service.",
                "QuickInfoEntry? Find(string? term)",
                "var info = quickInfoService.Find(\"Blazor\");")
        };

    public IReadOnlyCollection<QuickInfoEntry> GetAll() =>
        Entries.Values.OrderBy(entry => entry.Term).ToArray();

    public QuickInfoEntry? Find(string? term)
    {
        if (string.IsNullOrWhiteSpace(term))
        {
            return null;
        }

        return Entries.TryGetValue(term.Trim(), out var entry) ? entry : null;
    }
}
