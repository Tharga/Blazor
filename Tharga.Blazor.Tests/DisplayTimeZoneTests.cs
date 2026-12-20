using System.Text.RegularExpressions;
using Bunit;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Tharga.Blazor.Framework;
using Tharga.Blazor.Framework.Localization;
using Tharga.Toolkit;

namespace Tharga.Blazor.Tests;

[CollectionDefinition(Name, DisableParallelization = true)]
public class DisplayTimeZoneCollection
{
    public const string Name = "DisplayTimeZone";
}

[Collection(DisplayTimeZoneCollection.Name)]
public class DisplayTimeZoneTests : BunitContext
{
    private const string SolutionFile = "Tharga.Blazor.sln";
    private const string LibraryFolder = "Tharga.Blazor";

    private static readonly DateTime WinterUtc = new(2026, 11, 17, 13, 0, 0, DateTimeKind.Utc);
    private static readonly DateTime SummerUtc = new(2026, 7, 1, 13, 0, 0, DateTimeKind.Utc);

    private static readonly Regex ServerClock = new(@"\.ToLocalTime\(\)|\bDateTime\.(Now|Today)\b|\bDateTimeOffset\.Now\b|\bTimeZoneInfo\.Local\b");

    public DisplayTimeZoneTests()
    {
        Services.AddSingleton<IBlazorLanguageProvider>(new FakeLanguageProvider());
        Services.AddSingleton<IOptions<BlazorOptions>>(new OptionsWrapper<BlazorOptions>(new BlazorOptions()));
        Services.AddSingleton<LanguageResolver>();
        SetRendererInfo(new RendererInfo("Server", isInteractive: true));
    }

    protected override void Dispose(bool disposing)
    {
        DisplayTimeZone.Current = null;
        base.Dispose(disposing);
    }

    private string RenderAbsolute(DateTime date)
    {
        var view = Render<DateTimeView>(parameters => parameters
            .Add(x => x.Date, date)
            .Add(x => x.Display, EDateTimeDisplay.Absolute));

        return view.Find("span").TextContent;
    }

    [Theory]
    [InlineData(false, "2026-11-17 14:00:00")]
    [InlineData(true, "2026-07-01 15:00:00")]
    public void DateTimeView_shows_the_display_zone(bool summer, string expected)
    {
        DisplayTimeZone.Current = TimeZoneInfo.FindSystemTimeZoneById("Europe/Stockholm");

        Assert.Equal(expected, RenderAbsolute(summer ? SummerUtc : WinterUtc));
    }

    [Fact]
    public void Views_do_not_read_the_server_clock()
    {
        var library = Path.Combine(FindRepositoryRoot(), LibraryFolder);
        var files = Directory.EnumerateFiles(library, "*.*", SearchOption.AllDirectories)
            .Where(x => x.EndsWith(".razor") || x.EndsWith(".cs"))
            .Where(x => !IsBuildOutput(library, x))
            .ToArray();

        var offenders = files
            .SelectMany(file => File.ReadLines(file).Select((line, index) => (file, line, number: index + 1)))
            .Where(x => ServerClock.IsMatch(x.line))
            .Select(x => $"{Path.GetRelativePath(library, x.file)}:{x.number}: {x.line.Trim()}")
            .ToArray();

        Assert.NotEmpty(files);
        Assert.Empty(offenders);
    }

    private static bool IsBuildOutput(string library, string file)
    {
        var first = Path.GetRelativePath(library, file).Split(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar)[0];
        return first is "bin" or "obj";
    }

    private static string FindRepositoryRoot()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory != null && !File.Exists(Path.Combine(directory.FullName, SolutionFile)))
        {
            directory = directory.Parent;
        }

        return directory?.FullName ?? throw new InvalidOperationException($"{SolutionFile} was not found above {AppContext.BaseDirectory}.");
    }
}
