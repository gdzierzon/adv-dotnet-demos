using System.Diagnostics;

namespace AsyncAwaitWinForms;

/// <summary>
/// Section 11-3: UI Responsiveness in WinForms (.NET 10 Modern Style)
///   1. Synchronous calls freeze the UI thread for ~6 seconds (contrast demo).
///   2. Sequential 'await' keeps the UI responsive and updates TextBoxes directly on the UI
///      thread without Control.Invoke (thanks to WinForms SynchronizationContext).
///   3. Concurrent 'await Task.WhenAll(...)' keeps the UI responsive AND finishes ~4x faster (~1.5s)!
/// </summary>
public partial class DashboardForm : Form
{
    private int _uiPingCount;
    private CancellationTokenSource? _cts;

    public DashboardForm()
    {
        InitializeComponent();
        FormClosing += (_, _) =>
        {
            _cts?.Cancel();
            _cts?.Dispose();
        };
    }

    // Contrast: synchronous blocking call freezes whichever thread calls it (here, the UI thread).
    private static string FetchRegionalFeedSync(string city, string indexName)
    {
        Thread.Sleep(1500);
        return FormatFeed(city, indexName);
    }

    // Modern async I/O call: Task.Delay stands in for HttpClient.GetStringAsync(url, token).
    // No thread is blocked while waiting for the reply.
    private static async Task<string> FetchRegionalFeedAsync(string city, string indexName, CancellationToken token)
    {
        await Task.Delay(1500, token);
        return FormatFeed(city, indexName);
    }

    private static string FormatFeed(string city, string indexName)
    {
        int tempF = Random.Shared.Next(48, 86);
        double changePct = Math.Round((Random.Shared.NextDouble() * 4.0) - 2.0, 2);
        return $"{city}: {tempF}°F | {indexName} {changePct:+0.00;-0.00}%";
    }

    private CancellationToken BeginFetch(string modeLabel)
    {
        _cts?.Dispose();
        _cts = new CancellationTokenSource();

        txtFeed1.Text = "Loading...";
        txtFeed2.Text = "Loading...";
        txtFeed3.Text = "Loading...";
        txtFeed4.Text = "Loading...";
        lblStatus.Text = $"Running: {modeLabel} (try dragging the form or clicking the Ping button!)";
        SetFetchButtonsEnabled(false);

        return _cts.Token;
    }

    private void SetFetchButtonsEnabled(bool enabled)
    {
        btnSync.Enabled = enabled;
        btnAsyncSequential.Enabled = enabled;
        btnAsyncParallel.Enabled = enabled;
    }

    // 1. Contrast: synchronous handler blocks the UI message pump for ~6 seconds.
    private void btnSync_Click(object? sender, EventArgs e)
    {
        BeginFetch("Synchronous (UI FROZEN)");
        Refresh(); // Force repaint before freezing

        Stopwatch sw = Stopwatch.StartNew();
        try
        {
            txtFeed1.Text = FetchRegionalFeedSync("New York", "S&P 500");
            txtFeed2.Text = FetchRegionalFeedSync("London", "FTSE 100");
            txtFeed3.Text = FetchRegionalFeedSync("Tokyo", "Nikkei 225");
            txtFeed4.Text = FetchRegionalFeedSync("Sydney", "ASX 200");
        }
        finally
        {
            sw.Stop();
            SetFetchButtonsEnabled(true);
            lblStatus.Text = $"Sync finished in {sw.Elapsed.TotalSeconds:F2}s — notice the UI was frozen!";
        }
    }

    // 2. Sequential await: keeps UI responsive, updates controls directly (no Control.Invoke needed).
    private async void btnAsyncSequential_Click(object? sender, EventArgs e)
    {
        CancellationToken token = BeginFetch("Async Sequential (UI Responsive)");

        Stopwatch sw = Stopwatch.StartNew();
        try
        {
            txtFeed1.Text = await FetchRegionalFeedAsync("New York", "S&P 500", token);
            txtFeed2.Text = await FetchRegionalFeedAsync("London", "FTSE 100", token);
            txtFeed3.Text = await FetchRegionalFeedAsync("Tokyo", "Nikkei 225", token);
            txtFeed4.Text = await FetchRegionalFeedAsync("Sydney", "ASX 200", token);

            lblStatus.Text = $"Async Sequential finished in {sw.Elapsed.TotalSeconds:F2}s — UI stayed responsive!";
        }
        catch (OperationCanceledException)
        {
            lblStatus.Text = "Cancelled.";
        }
        finally
        {
            sw.Stop();
            SetFetchButtonsEnabled(true);
        }
    }

    // 3. Concurrent async with Task.WhenAll: responsive UI AND ~4x faster (~1.5s total)!
    private async void btnAsyncParallel_Click(object? sender, EventArgs e)
    {
        CancellationToken token = BeginFetch("Async Parallel via Task.WhenAll (UI Responsive & Fast)");

        Stopwatch sw = Stopwatch.StartNew();
        try
        {
            Task<string> nyTask = FetchRegionalFeedAsync("New York", "S&P 500", token);
            Task<string> lonTask = FetchRegionalFeedAsync("London", "FTSE 100", token);
            Task<string> tokTask = FetchRegionalFeedAsync("Tokyo", "Nikkei 225", token);
            Task<string> sydTask = FetchRegionalFeedAsync("Sydney", "ASX 200", token);

            string[] feeds = await Task.WhenAll(nyTask, lonTask, tokTask, sydTask);

            txtFeed1.Text = feeds[0];
            txtFeed2.Text = feeds[1];
            txtFeed3.Text = feeds[2];
            txtFeed4.Text = feeds[3];

            lblStatus.Text = $"Async Task.WhenAll finished in {sw.Elapsed.TotalSeconds:F2}s — responsive AND parallel!";
        }
        catch (OperationCanceledException)
        {
            lblStatus.Text = "Cancelled.";
        }
        finally
        {
            sw.Stop();
            SetFetchButtonsEnabled(true);
        }
    }

    // Proves live in class whether the UI message loop is responsive or blocked.
    private void btnPingUi_Click(object? sender, EventArgs e)
    {
        _uiPingCount++;
        btnPingUi.Text = $"Click Me While Loading to Test UI Responsiveness (UI Pings: {_uiPingCount})";
    }
}
