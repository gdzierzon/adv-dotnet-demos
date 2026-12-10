using System;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AsyncAwaitWinForms
{
    /// <summary>
    /// Demonstrates UI responsiveness in WinForms (Student Guide §11-3, pp. 11-36 to 11-48):
    ///   1. Synchronous calls freeze the UI thread for ~6 seconds.
    ///   2. Sequential 'await' keeps the UI responsive and updates TextBoxes directly on the UI
    ///      thread without Control.Invoke (thanks to WinForms SynchronizationContext).
    ///   3. Concurrent 'await Task.WhenAll(...)' keeps the UI responsive AND finishes in ~1.5 seconds!
    /// </summary>
    public partial class DashboardForm : Form
    {
        private int _uiPingCount = 0;

        public DashboardForm()
        {
            InitializeComponent();
        }

        // Simulates a slow remote service call (1.5 s latency) — SYNCHRONOUS version.
        // Thread.Sleep blocks whichever thread calls it. Called from a click handler, that's the UI thread.
        private static string FetchRegionalFeedSync(string city, string indexName)
        {
            Thread.Sleep(1500);
            return FormatFeed(city, indexName);
        }

        // The same call — ASYNC version. Task.Delay stands in for a real network call
        // (e.g. HttpClient.GetStringAsync): no thread is blocked while we wait for the reply.
        private static async Task<string> FetchRegionalFeedAsync(string city, string indexName)
        {
            await Task.Delay(1500);
            return FormatFeed(city, indexName);
        }

        private static string FormatFeed(string city, string indexName)
        {
            int tempF = Random.Shared.Next(48, 86);
            double changePct = Math.Round((Random.Shared.NextDouble() * 4.0) - 2.0, 2);
            return $"{city}: {tempF}°F | {indexName} {changePct:+0.00;-0.00}%";
        }

        private void ClearFeeds(string modeLabel)
        {
            txtFeed1.Text = "Loading...";
            txtFeed2.Text = "Loading...";
            txtFeed3.Text = "Loading...";
            txtFeed4.Text = "Loading...";
            lblStatus.Text = $"Running: {modeLabel} (try dragging the form or clicking the Ping button!)";
        }

        private void SetFetchButtonsEnabled(bool enabled)
        {
            btnSync.Enabled = enabled;
            btnAsyncSequential.Enabled = enabled;
            btnAsyncParallel.Enabled = enabled;
        }

        // 1. Synchronous handler — blocks the UI message pump for ~6 seconds!
        private void btnSync_Click(object? sender, EventArgs e)
        {
            ClearFeeds("Synchronous (UI FROZEN)");
            SetFetchButtonsEnabled(false);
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

        // 2. Async event handler (Student Guide p. 11-48): sequential awaits keep UI responsive.
        //    Notice NO Control.Invoke is needed because 'await' marshals continuation back to the UI thread!
        private async void btnAsyncSequential_Click(object? sender, EventArgs e)
        {
            ClearFeeds("Async Sequential (UI Responsive)");
            SetFetchButtonsEnabled(false);

            Stopwatch sw = Stopwatch.StartNew();
            try
            {
                txtFeed1.Text = await FetchRegionalFeedAsync("New York", "S&P 500");
                txtFeed2.Text = await FetchRegionalFeedAsync("London", "FTSE 100");
                txtFeed3.Text = await FetchRegionalFeedAsync("Tokyo", "Nikkei 225");
                txtFeed4.Text = await FetchRegionalFeedAsync("Sydney", "ASX 200");
            }
            finally
            {
                sw.Stop();
                SetFetchButtonsEnabled(true);
                lblStatus.Text = $"Async Sequential finished in {sw.Elapsed.TotalSeconds:F2}s — UI stayed responsive!";
            }
        }

        // 3. Concurrent async with Task.WhenAll: responsive UI AND ~4x faster (~1.5s total)!
        private async void btnAsyncParallel_Click(object? sender, EventArgs e)
        {
            ClearFeeds("Async Parallel via Task.WhenAll (UI Responsive & Fast)");
            SetFetchButtonsEnabled(false);

            Stopwatch sw = Stopwatch.StartNew();
            try
            {
                Task<string> nyTask = FetchRegionalFeedAsync("New York", "S&P 500");
                Task<string> lonTask = FetchRegionalFeedAsync("London", "FTSE 100");
                Task<string> tokTask = FetchRegionalFeedAsync("Tokyo", "Nikkei 225");
                Task<string> sydTask = FetchRegionalFeedAsync("Sydney", "ASX 200");

                string[] feeds = await Task.WhenAll(nyTask, lonTask, tokTask, sydTask);

                txtFeed1.Text = feeds[0];
                txtFeed2.Text = feeds[1];
                txtFeed3.Text = feeds[2];
                txtFeed4.Text = feeds[3];
            }
            finally
            {
                sw.Stop();
                SetFetchButtonsEnabled(true);
                lblStatus.Text = $"Async Task.WhenAll finished in {sw.Elapsed.TotalSeconds:F2}s — responsive AND parallel!";
            }
        }

        // Proves live in class whether the UI message loop is responsive or blocked.
        private void btnPingUi_Click(object? sender, EventArgs e)
        {
            _uiPingCount++;
            btnPingUi.Text = $"Click Me While Loading to Test UI Responsiveness (UI Pings: {_uiPingCount})";
        }
    }
}
