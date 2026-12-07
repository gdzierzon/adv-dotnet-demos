#nullable enable
namespace ReflectionHostWinForms;

partial class ToolLauncherForm
{
    private System.ComponentModel.IContainer? components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        this.lblHeader = new System.Windows.Forms.Label();
        this.lstTools = new System.Windows.Forms.ListBox();
        this.lblDescription = new System.Windows.Forms.Label();
        this.btnBrowseDll = new System.Windows.Forms.Button();
        this.btnOpenTool = new System.Windows.Forms.Button();
        this.SuspendLayout();

        // lblHeader
        this.lblHeader.AutoSize = true;
        this.lblHeader.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        this.lblHeader.Location = new System.Drawing.Point(16, 16);
        this.lblHeader.Name = "lblHeader";
        this.lblHeader.Size = new System.Drawing.Size(260, 19);
        this.lblHeader.Text = "Dynamically Discovered Tool Screens:";

        // lstTools
        this.lstTools.FormattingEnabled = true;
        this.lstTools.Location = new System.Drawing.Point(16, 44);
        this.lstTools.Name = "lstTools";
        this.lstTools.Size = new System.Drawing.Size(440, 160);
        this.lstTools.SelectedIndexChanged += new System.EventHandler(this.lstTools_SelectedIndexChanged);

        // lblDescription
        this.lblDescription.Location = new System.Drawing.Point(16, 214);
        this.lblDescription.Name = "lblDescription";
        this.lblDescription.Size = new System.Drawing.Size(440, 40);
        this.lblDescription.Text = "Select a tool screen to view its [ToolScreenAttribute] description.";

        // btnBrowseDll
        this.btnBrowseDll.Location = new System.Drawing.Point(16, 266);
        this.btnBrowseDll.Name = "btnBrowseDll";
        this.btnBrowseDll.Size = new System.Drawing.Size(160, 34);
        this.btnBrowseDll.Text = "Load Plugin DLL...";
        this.btnBrowseDll.UseVisualStyleBackColor = true;
        this.btnBrowseDll.Click += new System.EventHandler(this.btnBrowseDll_Click);

        // btnOpenTool
        this.btnOpenTool.Location = new System.Drawing.Point(296, 266);
        this.btnOpenTool.Name = "btnOpenTool";
        this.btnOpenTool.Size = new System.Drawing.Size(160, 34);
        this.btnOpenTool.Text = "Open Selected Tool";
        this.btnOpenTool.UseVisualStyleBackColor = true;
        this.btnOpenTool.Click += new System.EventHandler(this.btnOpenTool_Click);

        // ToolLauncherForm
        this.ClientSize = new System.Drawing.Size(474, 318);
        this.Controls.Add(this.btnOpenTool);
        this.Controls.Add(this.btnBrowseDll);
        this.Controls.Add(this.lblDescription);
        this.Controls.Add(this.lstTools);
        this.Controls.Add(this.lblHeader);
        this.Name = "ToolLauncherForm";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "Module 14 (§14-3) — Reflection Tool Launcher";
        this.Load += new System.EventHandler(this.ToolLauncherForm_Load);
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    private System.Windows.Forms.Label lblHeader = null!;
    private System.Windows.Forms.ListBox lstTools = null!;
    private System.Windows.Forms.Label lblDescription = null!;
    private System.Windows.Forms.Button btnBrowseDll = null!;
    private System.Windows.Forms.Button btnOpenTool = null!;
}
