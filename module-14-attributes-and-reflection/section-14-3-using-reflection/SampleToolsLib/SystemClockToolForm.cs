using System.Windows.Forms;
using ToolContractsLib;

namespace SampleToolsLib;

[ToolScreen(
    "System Clock & Uptime",
    Category = "Diagnostics",
    Description = "Displays local time, UTC time, machine name, and .NET runtime version.")]
public class SystemClockToolForm : Form
{
    private readonly Label _lblInfo;
    private readonly Button _btnRefresh;

    public SystemClockToolForm()
    {
        Text = "System Clock & Uptime";
        Width = 420;
        Height = 230;
        StartPosition = FormStartPosition.CenterParent;

        _lblInfo = new Label
        {
            Left = 20,
            Top = 20,
            Width = 365,
            Height = 110,
            Font = new System.Drawing.Font("Segoe UI", 10F)
        };

        _btnRefresh = new Button
        {
            Text = "Refresh",
            Left = 20,
            Top = 140,
            Width = 100,
            Height = 32
        };
        _btnRefresh.Click += (_, _) => UpdateInfo();

        Controls.Add(_lblInfo);
        Controls.Add(_btnRefresh);
        UpdateInfo();
    }

    private void UpdateInfo()
    {
        _lblInfo.Text =
            $"Local Time : {DateTime.Now:yyyy-MM-dd HH:mm:ss}\n" +
            $"UTC Time   : {DateTime.UtcNow:yyyy-MM-dd HH:mm:ss}\n" +
            $"Machine    : {Environment.MachineName}\n" +
            $"Runtime    : {Environment.Version}";
    }
}
