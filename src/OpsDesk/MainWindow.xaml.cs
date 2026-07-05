using System.Net.Http;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;

namespace OpsDesk;

public record ScriptItem(string Name)
{
    public string Label => "▶ " + Name;
}

/// <summary>
/// Ops Desk main window: binds the local Agentic OS dashboard API
/// (localhost:5099) into a native WPF surface. Read-only except the
/// automation buttons, which run token-free PowerShell scripts.
/// </summary>
public partial class MainWindow : Window
{
    private static readonly HttpClient Http = new() { BaseAddress = new Uri("http://localhost:5099") };
    private readonly DispatcherTimer _timer;

    public MainWindow()
    {
        InitializeComponent();
        _timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(30) };
        _timer.Tick += async (_, _) => await RefreshAsync();
        Loaded += async (_, _) => { await LoadScriptsAsync(); await RefreshAsync(); _timer.Start(); };
    }

    private static string Fmt(long n) => n switch
    {
        >= 1_000_000 => $"{n / 1e6:F1}M",
        >= 1_000 => $"{n / 1e3:F1}k",
        _ => n.ToString(),
    };

    private async Task<JsonDocument?> GetJson(string path)
    {
        try
        {
            using var resp = await Http.GetAsync(path);
            if (!resp.IsSuccessStatusCode) return null;
            return JsonDocument.Parse(await resp.Content.ReadAsStringAsync());
        }
        catch { return null; }
    }

    private async Task RefreshAsync()
    {
        var usage = await GetJson("/api/usage");
        var state = await GetJson("/api/state");
        if (usage is null || state is null)
        {
            StatusText.Text = "dashboard offline — start it: dotnet run --project C:\\OS\\code\\os-dashboard";
            return;
        }
        StatusText.Text = $"connected · refreshed {DateTime.Now:HH:mm:ss}";

        using (usage)
        {
            var w5 = usage.RootElement.GetProperty("window5h");
            var d = usage.RootElement.GetProperty("last24h");
            OutTok.Text = Fmt(w5.GetProperty("output").GetInt64());
            InTok.Text = Fmt(w5.GetProperty("input").GetInt64());
            CacheTok.Text = Fmt(w5.GetProperty("cacheRead").GetInt64());
            Msgs.Text = $"{w5.GetProperty("messages").GetInt32()} / {d.GetProperty("messages").GetInt32()}";
            ResetText.Text = w5.TryGetProperty("estReset", out var reset) && reset.ValueKind == JsonValueKind.String
                ? $"· resets ~{DateTimeOffset.Parse(reset.GetString()!).ToLocalTime():h:mm tt}"
                : "· idle";
        }

        using (state)
        {
            var root = state.RootElement;
            TrackerCount.Text = root.GetProperty("trackerRows").GetInt32().ToString();
            InboxCount.Text = root.GetProperty("inboxCount").GetInt32().ToString();
            SnapshotName.Text = root.TryGetProperty("snapshot", out var s) && s.ValueKind == JsonValueKind.String
                ? s.GetString()! : "none";
        }
    }

    private async Task LoadScriptsAsync()
    {
        var doc = await GetJson("/api/scripts");
        if (doc is null) return;
        using (doc)
        {
            ScriptList.ItemsSource = doc.RootElement.EnumerateArray()
                .Select(e => new ScriptItem(e.GetString()!)).ToList();
        }
    }

    private async void RunScript_Click(object sender, RoutedEventArgs e)
    {
        var name = (string)((Button)sender).Tag;
        RunOutput.Text = $"running {name}…";
        try
        {
            using var resp = await Http.PostAsync($"/api/run/{name}", null);
            if (resp.StatusCode == System.Net.HttpStatusCode.Conflict)
            {
                RunOutput.Text = $"{name} is already running.";
                return;
            }
            for (var i = 0; i < 150; i++) // poll up to 5 minutes
            {
                await Task.Delay(2000);
                using var st = await GetJson($"/api/run/{name}");
                if (st is null) break;
                var root = st.RootElement;
                RunOutput.Text = root.GetProperty("output").GetString() is { Length: > 0 } o ? o : "running…";
                if (root.GetProperty("done").GetBoolean())
                {
                    RunOutput.Text += $"\n— exit {root.GetProperty("exitCode")}";
                    await RefreshAsync();
                    return;
                }
            }
        }
        catch (Exception ex) { RunOutput.Text = "failed: " + ex.Message; }
    }
}
