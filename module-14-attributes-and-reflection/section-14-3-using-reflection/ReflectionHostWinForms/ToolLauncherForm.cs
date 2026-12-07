using System.Reflection;
using System.Windows.Forms;
using ToolContractsLib;

namespace ReflectionHostWinForms;

/// <summary>
/// Dynamically loads SampleToolsLib.dll at runtime without a compile-time project reference,
/// discovers Form subclasses decorated with [ToolScreenAttribute], and opens them via
/// Assembly.CreateInstance + ShowDialog (mirroring Student Guide p. 14-37 and Lab 14.3).
/// </summary>
public partial class ToolLauncherForm : Form
{
    private sealed record DiscoveredTool(string DisplayText, string TypeFullName, string Description)
    {
        public override string ToString() => DisplayText;
    }

    private Assembly? _pluginAssembly;

    public ToolLauncherForm()
    {
        InitializeComponent();
    }

    private void ToolLauncherForm_Load(object? sender, EventArgs e)
    {
        string? defaultDll = FindDefaultToolsDll();
        if (defaultDll is not null)
        {
            LoadToolScreens(defaultDll);
        }
        else
        {
            lblDescription.Text =
                "SampleToolsLib.dll not found automatically. Build SampleToolsLib first, then click 'Load Plugin DLL...'.";
        }
    }

    private void btnBrowseDll_Click(object? sender, EventArgs e)
    {
        using OpenFileDialog dlg = new OpenFileDialog
        {
            Title = "Select a Tool Plugin Assembly",
            Filter = "Class Library (*.dll)|*.dll|All Files (*.*)|*.*"
        };

        if (dlg.ShowDialog(this) == DialogResult.OK)
        {
            LoadToolScreens(dlg.FileName);
        }
    }

    private void LoadToolScreens(string dllPath)
    {
        try
        {
            _pluginAssembly = Assembly.LoadFrom(dllPath);
            lstTools.Items.Clear();

            foreach (Type ty in _pluginAssembly.GetTypes())
            {
                if (!typeof(Form).IsAssignableFrom(ty) || ty.IsAbstract)
                {
                    continue;
                }

                object[] attrs = ty.GetCustomAttributes(typeof(ToolScreenAttribute), inherit: false);
                if (attrs.Length > 0 && attrs[0] is ToolScreenAttribute screenAttr)
                {
                    string display = $"[{screenAttr.Category}] {screenAttr.Title}";
                    lstTools.Items.Add(new DiscoveredTool(display, ty.FullName!, screenAttr.Description));
                }
            }

            lblDescription.Text = lstTools.Items.Count > 0
                ? $"Loaded {lstTools.Items.Count} tool screen(s) from {Path.GetFileName(dllPath)}."
                : $"No [ToolScreen]-decorated Forms found in {Path.GetFileName(dllPath)}.";
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, $"Failed to load assembly:\n{ex.Message}", "Reflection Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void lstTools_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (lstTools.SelectedItem is DiscoveredTool tool)
        {
            lblDescription.Text = $"{tool.Description}\nType: {tool.TypeFullName}";
        }
    }

    private void btnOpenTool_Click(object? sender, EventArgs e)
    {
        if (_pluginAssembly is null || lstTools.SelectedItem is not DiscoveredTool tool)
        {
            MessageBox.Show(this, "Please select a tool screen from the list.", "No Selection",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        try
        {
            // Dynamic instantiation by full type name (Student Guide p. 14-37)
            object? instance = _pluginAssembly.CreateInstance(tool.TypeFullName);
            if (instance is Form toolForm)
            {
                using (toolForm)
                {
                    toolForm.ShowDialog(this);
                }
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, $"Unable to instantiate {tool.TypeFullName}:\n{ex.Message}",
                "Instantiation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private static string? FindDefaultToolsDll()
    {
        string[] candidateRoots =
        {
            Directory.GetCurrentDirectory(),
            Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", ".."))
        };

        string[] relativePaths =
        {
            Path.Combine("..", "SampleToolsLib", "bin", "Debug", "net10.0-windows", "SampleToolsLib.dll"),
            Path.Combine("..", "SampleToolsLib", "bin", "Release", "net10.0-windows", "SampleToolsLib.dll")
        };

        foreach (string root in candidateRoots)
        {
            foreach (string rel in relativePaths)
            {
                string full = Path.GetFullPath(Path.Combine(root, rel));
                if (File.Exists(full))
                {
                    return full;
                }
            }
        }

        return null;
    }
}
