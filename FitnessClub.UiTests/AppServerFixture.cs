using System.Diagnostics;

namespace FitnessClub.UiTests;

// Запускає застосунок у середовищі UiTest (окрема база, однакові початкові дані)
// і зупиняє його після всіх UI-тестів.
public sealed class AppServerFixture : IDisposable
{
    public const string BaseUrl = "http://localhost:5199";
    private readonly Process? _process;

    public AppServerFixture()
    {
        if (IsRunning())
        {
            return;
        }

        var projectDir = Path.Combine(FindSolutionDir(), "FitnessClub.Mvc");
        var startInfo = new ProcessStartInfo("dotnet", "run --no-launch-profile")
        {
            WorkingDirectory = projectDir,
            UseShellExecute = false,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            CreateNoWindow = true
        };
        startInfo.Environment["ASPNETCORE_ENVIRONMENT"] = "UiTest";
        startInfo.Environment["ASPNETCORE_URLS"] = BaseUrl;

        _process = Process.Start(startInfo)!;
        _process.OutputDataReceived += (_, _) => { };
        _process.ErrorDataReceived += (_, _) => { };
        _process.BeginOutputReadLine();
        _process.BeginErrorReadLine();

        var deadline = DateTime.Now.AddSeconds(90);
        while (!IsRunning())
        {
            if (_process.HasExited || DateTime.Now > deadline)
            {
                throw new InvalidOperationException("Не вдалося запустити FitnessClub.Mvc для UI-тестів");
            }

            Thread.Sleep(500);
        }
    }

    public void Dispose()
    {
        if (_process is { HasExited: false })
        {
            _process.Kill(entireProcessTree: true);
            _process.WaitForExit(5000);
        }

        _process?.Dispose();
    }

    private static bool IsRunning()
    {
        try
        {
            using var client = new HttpClient { Timeout = TimeSpan.FromSeconds(2) };
            return client.GetAsync(BaseUrl).GetAwaiter().GetResult().IsSuccessStatusCode;
        }
        catch
        {
            return false;
        }
    }

    private static string FindSolutionDir()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "FitnessClub.sln")))
        {
            dir = dir.Parent;
        }

        return dir?.FullName ?? throw new DirectoryNotFoundException("Не знайдено FitnessClub.sln");
    }
}

[CollectionDefinition("UI")]
public class UiCollection : ICollectionFixture<AppServerFixture> { }
