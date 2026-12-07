using System;
using System.Threading;
using System.Windows.Forms;

namespace CrossThreadControlsDemo
{
    /// <summary>
    /// Demonstrates all Student Guide §10-4 patterns for safely updating WinForms controls
    /// from a background Thread:
    ///   1. MethodInvoker (parameterless void method: ProgressBar.PerformStep)
    ///   2. Custom delegate (method with parameter/return: ListBox.Items.Add)
    ///   3. Getter &amp; Setter delegates for control properties (TextBox.Text)
    ///   4. Control.BeginInvoke (asynchronous marshaling) vs. Control.Invoke (synchronous)
    ///   5. Safe demonstration of the InvalidOperationException thrown by unsafe direct access
    /// </summary>
    public partial class MonitorForm : Form
    {
        // Custom delegates matching Student Guide §10-4 (pp. 10-39 to 10-42)
        private delegate int AddLogItemInvoker(object item);
        private delegate string GetTextInvoker();
        private delegate void SetTextInvoker(string newValue);

        private CancellationTokenSource? _cts;

        public MonitorForm()
        {
            InitializeComponent();
        }

        private void btnStartSafe_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(txtBatchSize.Text, out int sampleCount) || sampleCount < 5 || sampleCount > 50)
            {
                MessageBox.Show(this, "Enter a sample count between 5 and 50.", "Invalid Input",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            lstLog.Items.Clear();
            pBar.Minimum = 0;
            pBar.Maximum = sampleCount;
            pBar.Value = 0;

            btnStartSafe.Enabled = false;
            btnStartUnsafe.Enabled = false;
            btnCancel.Enabled = true;
            txtStatus.Text = $"Starting background sensor thread (UI Thread #{Environment.CurrentManagedThreadId})...";

            _cts?.Dispose();
            _cts = new CancellationTokenSource();
            CancellationToken token = _cts.Token;

            // Launch a background Thread (same pattern students use in Lab 10.1, different domain).
            Thread worker = new Thread(() => PollSensorsOnBackgroundThread(sampleCount, token))
            {
                Name = "SensorPollThread",
                IsBackground = true
            };
            worker.Start();
        }

        private void PollSensorsOnBackgroundThread(int sampleCount, CancellationToken token)
        {
            int workerThreadId = Environment.CurrentManagedThreadId;

            try
            {
                // Pattern 3a: Reading a control property safely via a custom getter delegate (SG p. 10-40)
                string initialStatus = ReadStatusTextSafely();
                AddLogEntrySafely($"[Worker #{workerThreadId}] Previous status: {initialStatus}");

                for (int i = 1; i <= sampleCount; i++)
                {
                    if (token.IsCancellationRequested)
                    {
                        SetStatusTextSafely($"Cancelled after {i - 1} of {sampleCount} samples.");
                        AddLogEntrySafely($"[Worker #{workerThreadId}] Cancelled cooperatively.");
                        return;
                    }

                    // Simulate sensor acquisition latency off the UI thread.
                    Thread.Sleep(180);
                    double tempC = Math.Round(20.0 + Random.Shared.NextDouble() * 8.0, 2);

                    // Pattern 1: MethodInvoker for parameterless void method (SG p. 10-38)
                    StepProgressBarSafely();

                    // Pattern 2: Custom delegate for ListBox.Items.Add(object) -> int (SG p. 10-39)
                    AddLogEntrySafely($"[Worker #{workerThreadId}] Sample {i:D2}/{sampleCount:D2}: Temp = {tempC:F2} °C");

                    // Pattern 3b: Custom setter delegate for TextBox.Text (SG p. 10-42)
                    SetStatusTextSafely($"Reading sample {i} of {sampleCount} ({tempC:F2} °C)...");
                }

                // Pattern 4: BeginInvoke (asynchronous — does not block the worker thread)
                if (IsHandleCreated && !IsDisposed)
                {
                    BeginInvoke(new SetTextInvoker(SetStatusTextDirect),
                        $"Completed {sampleCount} samples cleanly on Worker #{workerThreadId}.");
                }
            }
            finally
            {
                // Modern C# shorthand: Control.Invoke accepts an Action directly in .NET 10.
                if (IsHandleCreated && !IsDisposed)
                {
                    BeginInvoke(() =>
                    {
                        btnStartSafe.Enabled = true;
                        btnStartUnsafe.Enabled = true;
                        btnCancel.Enabled = false;
                    });
                }
            }
        }

        // Pattern 1 — MethodInvoker (Student Guide p. 10-38)
        private void StepProgressBarSafely()
        {
            if (pBar.InvokeRequired)
            {
                MethodInvoker mi = new MethodInvoker(pBar.PerformStep);
                Invoke(mi);
            }
            else
            {
                pBar.PerformStep();
            }
        }

        // Pattern 2 — Custom delegate (Student Guide p. 10-39)
        private void AddLogEntrySafely(string entry)
        {
            if (lstLog.InvokeRequired)
            {
                AddLogItemInvoker ai = new AddLogItemInvoker(lstLog.Items.Add);
                Invoke(ai, entry);
            }
            else
            {
                lstLog.Items.Add(entry);
            }
        }

        // Pattern 3a — Reading a property via custom getter delegate (Student Guide p. 10-40)
        private string GetStatusTextDirect() => txtStatus.Text;

        private string ReadStatusTextSafely()
        {
            if (txtStatus.InvokeRequired)
            {
                GetTextInvoker gi = new GetTextInvoker(GetStatusTextDirect);
                return (string)(Invoke(gi) ?? string.Empty);
            }

            return txtStatus.Text;
        }

        // Pattern 3b — Writing a property via custom setter delegate (Student Guide p. 10-42)
        private void SetStatusTextDirect(string newValue) => txtStatus.Text = newValue;

        private void SetStatusTextSafely(string newValue)
        {
            if (txtStatus.InvokeRequired)
            {
                SetTextInvoker si = new SetTextInvoker(SetStatusTextDirect);
                Invoke(si, newValue);
            }
            else
            {
                txtStatus.Text = newValue;
            }
        }

        // Demonstrates what happens when a background thread touches a WinForms control directly
        // without InvokeRequired / Invoke (Student Guide p. 10-37).
        private void btnStartUnsafe_Click(object? sender, EventArgs e)
        {
            Thread badThread = new Thread(() =>
            {
                try
                {
                    // Ensure cross-thread check is active even when run without a debugger attached.
                    Control.CheckForIllegalCrossThreadCalls = true;

                    // INTENTIONAL BUG FOR CLASSROOM DEMO: touching txtStatus from a non-UI thread!
                    txtStatus.Text = "Attempting illegal cross-thread update...";
                }
                catch (InvalidOperationException ex)
                {
                    AddLogEntrySafely($"[CAUGHT {ex.GetType().Name}] {ex.Message}");
                    SetStatusTextSafely("Unsafe update blocked! See log for InvalidOperationException.");
                }
            })
            {
                IsBackground = true
            };

            badThread.Start();
        }

        private void btnCancel_Click(object? sender, EventArgs e)
        {
            _cts?.Cancel();
            btnCancel.Enabled = false;
        }

        private void MonitorForm_FormClosing(object? sender, FormClosingEventArgs e)
        {
            _cts?.Cancel();
            _cts?.Dispose();
        }
    }
}
