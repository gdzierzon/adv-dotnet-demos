namespace CrossThreadControlsDemo;

/// <summary>
/// Section 10-4: Working with Controls from Other Threads
///
/// The rule: only the UI thread may touch a control. Each button shows a different approach:
///   1. Unsafe   — a background thread touches a control directly (throws InvalidOperationException)
///   2. Classic  — a background Thread sends every update to the UI thread with InvokeRequired + Invoke
///   3. Modern   — async/await + IProgress&lt;T&gt;: no Invoke and no InvokeRequired needed at all
/// </summary>
public partial class MonitorForm : Form
{
    private const int SampleCount = 10;
    private CancellationTokenSource? _cts;

    public MonitorForm()
    {
        InitializeComponent();

        // WinForms only checks for cross-thread calls under the debugger by default.
        // Turn the check on always, so button 1 fails the same way with or without F5.
        Control.CheckForIllegalCrossThreadCalls = true;
    }

    // ─────────────────────────────────────────────────────────────────────────────
    // 1. UNSAFE: a background thread touches a control directly.
    // ─────────────────────────────────────────────────────────────────────────────
    private void btnUnsafe_Click(object? sender, EventArgs e)
    {
        lstLog.Items.Clear();

        Thread badThread = new Thread(() =>
        {
            try
            {
                lblStatus.Text = "Updated from a background thread!";   // ❌ not the UI thread
            }
            catch (InvalidOperationException ex)
            {
                // Report the error the safe way (see approach 2).
                Invoke(() => lstLog.Items.Add($"❌ {ex.GetType().Name}: {ex.Message}"));
            }
        })
        {
            IsBackground = true
        };

        badThread.Start();
    }

    // ─────────────────────────────────────────────────────────────────────────────
    // 2. CLASSIC (Student Guide): a worker Thread marshals each update with Invoke.
    // ─────────────────────────────────────────────────────────────────────────────
    private void btnThreadInvoke_Click(object? sender, EventArgs e)
    {
        CancellationToken token = StartRun("Thread + Invoke");

        Thread worker = new Thread(() =>
        {
            try
            {
                for (int i = 1; i <= SampleCount && !token.IsCancellationRequested; i++)
                {
                    double temperature = ReadSensor();          // slow work: runs on the background thread
                    ShowSampleSafely(i, temperature);           // UI update: must go to the UI thread
                }

                Invoke(() => FinishRun(token.IsCancellationRequested));
            }
            catch (InvalidOperationException)
            {
                // The form was closed while the thread was still running. Nothing left to update.
            }
        })
        {
            IsBackground = true
        };

        worker.Start();
    }

    // The classic InvokeRequired pattern: if we're on the wrong thread, call ourselves again on the UI thread.
    private void ShowSampleSafely(int sample, double temperature)
    {
        if (InvokeRequired)                                      // true when called from a background thread
        {
            Invoke(() => ShowSampleSafely(sample, temperature)); // run this same method on the UI thread
            return;
        }

        ShowSample(sample, temperature);                         // now we're on the UI thread: safe
    }

    // ─────────────────────────────────────────────────────────────────────────────
    // 3. MODERN: async/await + IProgress<T>. No Invoke, no InvokeRequired.
    // ─────────────────────────────────────────────────────────────────────────────
    private async void btnAsync_Click(object? sender, EventArgs e)   // async void is fine for event handlers
    {
        CancellationToken token = StartRun("async/await + IProgress<T>");

        // Progress<T> is created here, on the UI thread, so its callback always runs on the UI thread.
        var progress = new Progress<(int Sample, double Temperature)>(
            report => ShowSample(report.Sample, report.Temperature));

        try
        {
            // Run the slow loop on the thread pool; the UI thread stays free while we wait.
            await Task.Run(() => ReadAllSensors(progress, token), token);
            FinishRun(cancelled: false);        // code after 'await' is back on the UI thread
        }
        catch (OperationCanceledException)
        {
            FinishRun(cancelled: true);
        }
    }

    private static void ReadAllSensors(IProgress<(int Sample, double Temperature)> progress, CancellationToken token)
    {
        for (int i = 1; i <= SampleCount; i++)
        {
            token.ThrowIfCancellationRequested();
            progress.Report((i, ReadSensor()));  // safe to call from any thread
        }
    }

    // ─────────────────────────────────────────────────────────────────────────────
    // Shared helpers
    // ─────────────────────────────────────────────────────────────────────────────
    private static double ReadSensor()
    {
        Thread.Sleep(300);                       // simulate a slow sensor
        return Math.Round(20 + Random.Shared.NextDouble() * 8, 1);
    }

    private CancellationToken StartRun(string approach)
    {
        _cts?.Dispose();
        _cts = new CancellationTokenSource();

        lstLog.Items.Clear();
        pBar.Maximum = SampleCount;
        pBar.Value = 0;
        lblStatus.Text = $"Running: {approach} — try dragging the window, it stays responsive.";
        SetButtonsForRun(running: true);

        return _cts.Token;
    }

    private void ShowSample(int sample, double temperature)
    {
        pBar.Value = sample;
        lstLog.Items.Add($"Sample {sample,2}: {temperature:F1} °C   (updated on UI thread #{Environment.CurrentManagedThreadId})");
    }

    private void FinishRun(bool cancelled)
    {
        lblStatus.Text = cancelled ? "Cancelled." : "Done.";
        SetButtonsForRun(running: false);
    }

    private void SetButtonsForRun(bool running)
    {
        btnUnsafe.Enabled = !running;
        btnThreadInvoke.Enabled = !running;
        btnAsync.Enabled = !running;
        btnCancel.Enabled = running;
    }

    private void btnCancel_Click(object? sender, EventArgs e) => _cts?.Cancel();

    private void MonitorForm_FormClosing(object? sender, FormClosingEventArgs e) => _cts?.Cancel();
}
