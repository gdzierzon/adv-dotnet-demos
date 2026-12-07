using System.Windows.Forms;
using ToolContractsLib;

namespace SampleToolsLib;

[ToolScreen(
    "Scratchpad Notes",
    Category = "Productivity",
    Description = "Lightweight in-memory scratchpad window for quick notes.")]
public class ScratchNotesForm : Form
{
    private readonly TextBox _txtNotes;
    private readonly Label _lblCount;

    public ScratchNotesForm()
    {
        Text = "Scratchpad Notes";
        Width = 440;
        Height = 280;
        StartPosition = FormStartPosition.CenterParent;

        _txtNotes = new TextBox
        {
            Left = 16,
            Top = 16,
            Width = 390,
            Height = 180,
            Multiline = true,
            ScrollBars = ScrollBars.Vertical,
            Text = "Type quick notes here..."
        };
        _txtNotes.TextChanged += (_, _) => UpdateCount();

        _lblCount = new Label { Left = 16, Top = 206, Width = 390 };

        Controls.Add(_txtNotes);
        Controls.Add(_lblCount);
        UpdateCount();
    }

    private void UpdateCount()
    {
        _lblCount.Text = $"Characters: {_txtNotes.Text.Length}";
    }
}
