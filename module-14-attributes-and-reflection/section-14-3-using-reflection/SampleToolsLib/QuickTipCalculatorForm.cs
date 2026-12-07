using System.Windows.Forms;
using ToolContractsLib;

namespace SampleToolsLib;

[ToolScreen(
    "Quick Tip Calculator",
    Category = "Utilities",
    Description = "Calculates tip amount and total bill from a meal subtotal.")]
public class QuickTipCalculatorForm : Form
{
    private readonly TextBox _txtSubtotal;
    private readonly NumericUpDown _nudTipPercent;
    private readonly Label _lblResult;

    public QuickTipCalculatorForm()
    {
        Text = "Quick Tip Calculator";
        Width = 380;
        Height = 230;
        StartPosition = FormStartPosition.CenterParent;

        Label lblSub = new Label { Text = "Bill Subtotal ($):", Left = 20, Top = 24, Width = 120 };
        _txtSubtotal = new TextBox { Left = 150, Top = 20, Width = 180, Text = "64.50" };

        Label lblPct = new Label { Text = "Tip Percent (%):", Left = 20, Top = 62, Width = 120 };
        _nudTipPercent = new NumericUpDown
        {
            Left = 150,
            Top = 58,
            Width = 100,
            Minimum = 0,
            Maximum = 50,
            Value = 18
        };

        Button btnCalc = new Button { Text = "Calculate", Left = 150, Top = 98, Width = 100, Height = 30 };
        btnCalc.Click += BtnCalc_Click;

        _lblResult = new Label { Left = 20, Top = 142, Width = 320, Height = 40 };

        Controls.AddRange(new Control[] { lblSub, _txtSubtotal, lblPct, _nudTipPercent, btnCalc, _lblResult });
    }

    private void BtnCalc_Click(object? sender, EventArgs e)
    {
        if (decimal.TryParse(_txtSubtotal.Text, out decimal subtotal) && subtotal >= 0)
        {
            decimal tip = Math.Round(subtotal * (_nudTipPercent.Value / 100m), 2);
            _lblResult.Text = $"Tip: {tip:C}   |   Total: {(subtotal + tip):C}";
        }
        else
        {
            _lblResult.Text = "Please enter a valid non-negative subtotal.";
        }
    }
}
