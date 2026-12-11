namespace CrossThreadControlsDemo;

/// <summary>
/// Section 10-4: Working with Controls from Other Threads (.NET 10 Modern Style)
///
/// The rule: only the UI thread may touch a control. Each button shows a different scenario:
///   1. Unsafe                — Task.Run touches a control directly (throws InvalidOperationException)
///   2. async/await + IProgress — preferred modern pattern: no Invoke / InvokeRequired needed at all
///   3. Task.Run + BeginInvoke  — modern manual marshaling with a lambda (replaces custom delegates &amp; Thread)
/// </summary>
public partial class MonitorForm : Form
{
    private const int SampleCount = 10;
    private CancellationTokenSource? _cts;

    public MonitorForm()
    {
        InitializeComponent();

        // WinForms only checks for cross-thread calls under the debugger by default.
        // Turn the check on always so button 1 fails consistently with or without F5.
        Control.CheckForIllegalCrossThreadCalls = true;
    }

    // ─────────────────────────────────────────────────────────────────────────────
    // 1. UNSAFE: a ThreadPool worker touches a UI control directly.
    // ─────────────────────────────────────────────────────────────────────────────
    private async void btnUnsafe_Click(object? sender, EventArgs e)
    {
        lstLog.Items.Clear();

        await Task.Run(() =>
        {
            try
            {
                lblStatus.Text = "Updated from a ThreadPool thread!"; // ❌ not the UI thread
            }
            catch (InvalidOperationException ex)
            {
                // Safely marshal the error message back to the UI thread with a lambda
                BeginInvoke(() => lstLog.Items.Add($"❌ {ex.GetType().Name}: {ex.Message}"));
            }
        });
    }

    // ─────────────────────────────────────────────────────────────────────────────
    // 2. PREFERRED MODERN PATTERN: async/await + IProgress<T>.
    //    No Invoke, no InvokeRequired, no Thread.Sleep, no blocked threads.
    // ─────────────────────────────────────────────────────────────────────────────
    private async void btnAsync_Click(object? sender, EventArgs e) // async void is standard for UI event handlers
    {
        CancellationToken token = StartRun("async/await + IProgress<T>");

        // Progress<T> captures the UI SynchronizationContext here, so its callback always runs on the UI thread.
        var progress = new Progress<(int Sample, double Temperature)>(
                report => ShowSample(report.Sample, report.Temperature)
            );

        try
        {
            await ReadAllSensorsAsync(progress, token);
            FinishRun(cancelled: false); // code after 'await' automatically resumes on the UI thread
        }
        catch (OperationCanceledException)
        {
            FinishRun(cancelled: true);
        }
    }

    private static async Task ReadAllSensorsAsync(IProgress<(int Sample, double Temperature)> progress, CancellationToken token)
    {
        for (int i = 1; i <= SampleCount; i++)
        {
            double temperature = await ReadSensorAsync(token); // non-blocking async I/O simulation
            progress.Report((i, temperature));                 // safe to call from any thread
        }
    }

    // ─────────────────────────────────────────────────────────────────────────────
    // 3. MANUAL MARSHALING (Modern Lambda): Task.Run + BeginInvoke(() => ...).
    //    Useful when you must update the UI from CPU-bound background work without IProgress<T>.
    // ─────────────────────────────────────────────────────────────────────────────
    private async void btnBeginInvoke_Click(object? sender, EventArgs e)
    {
        CancellationToken token = StartRun("Task.Run + BeginInvoke lambda");

        try
        {
            await Task.Run(async () =>
            {
                for (int i = 1; i <= SampleCount; i++)
                {
                    double temperature = await ReadSensorAsync(token);
                    int sample = i;

                    // Marshal back to the UI thread using a lambda — no custom delegate type needed.
                    if (!IsDisposed)
                    {
                        BeginInvoke(() => ShowSample(sample, temperature));
                    }
                }
            }, token);

            FinishRun(cancelled: false);
        }
        catch (OperationCanceledException)
        {
            FinishRun(cancelled: true);
        }
    }

    // ─────────────────────────────────────────────────────────────────────────────
    // Shared helpers
    // ─────────────────────────────────────────────────────────────────────────────
    private static async Task<double> ReadSensorAsync(CancellationToken token)
    {
        await Task.Delay(300, token); // non-blocking wait (replaces Thread.Sleep)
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
        btnAsync.Enabled = !running;
        btnBeginInvoke.Enabled = !running;
        btnCancel.Enabled = running;
    }

    private void btnCancel_Click(object? sender, EventArgs e) => _cts?.Cancel();

    private void MonitorForm_FormClosing(object? sender, FormClosingEventArgs e)
    {
        _cts?.Cancel();
        _cts?.Dispose();
    }
}
