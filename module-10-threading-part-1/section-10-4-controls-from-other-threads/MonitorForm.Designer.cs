#nullable enable
namespace CrossThreadControlsDemo
{
    partial class MonitorForm
    {
        private System.ComponentModel.IContainer? components = null;

        private Label lblStatus = null!;
        private ProgressBar pBar = null!;
        private ListBox lstLog = null!;
        private Button btnUnsafe = null!;
        private Button btnAsync = null!;
        private Button btnBeginInvoke = null!;
        private Button btnCancel = null!;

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
            lblStatus = new Label();
            pBar = new ProgressBar();
            lstLog = new ListBox();
            btnUnsafe = new Button();
            btnAsync = new Button();
            btnBeginInvoke = new Button();
            btnCancel = new Button();
            SuspendLayout();

            // lblStatus
            lblStatus.AutoSize = true;
            lblStatus.Location = new System.Drawing.Point(16, 16);
            lblStatus.Name = "lblStatus";
            lblStatus.Text = "Idle — pick one of the three approaches below.";

            // pBar
            pBar.Location = new System.Drawing.Point(16, 44);
            pBar.Name = "pBar";
            pBar.Size = new System.Drawing.Size(616, 24);

            // lstLog
            lstLog.FormattingEnabled = true;
            lstLog.HorizontalScrollbar = true;
            lstLog.Location = new System.Drawing.Point(16, 80);
            lstLog.Name = "lstLog";
            lstLog.Size = new System.Drawing.Size(616, 214);

            // btnUnsafe
            btnUnsafe.Location = new System.Drawing.Point(16, 308);
            btnUnsafe.Name = "btnUnsafe";
            btnUnsafe.Size = new System.Drawing.Size(140, 36);
            btnUnsafe.Text = "1. Unsafe update";
            btnUnsafe.UseVisualStyleBackColor = true;
            btnUnsafe.Click += btnUnsafe_Click;

            // btnAsync
            btnAsync.Location = new System.Drawing.Point(164, 308);
            btnAsync.Name = "btnAsync";
            btnAsync.Size = new System.Drawing.Size(180, 36);
            btnAsync.Text = "2. async/await + IProgress";
            btnAsync.UseVisualStyleBackColor = true;
            btnAsync.Click += btnAsync_Click;

            // btnBeginInvoke
            btnBeginInvoke.Location = new System.Drawing.Point(352, 308);
            btnBeginInvoke.Name = "btnBeginInvoke";
            btnBeginInvoke.Size = new System.Drawing.Size(172, 36);
            btnBeginInvoke.Text = "3. Task.Run + BeginInvoke";
            btnBeginInvoke.UseVisualStyleBackColor = true;
            btnBeginInvoke.Click += btnBeginInvoke_Click;

            // btnCancel
            btnCancel.Enabled = false;
            btnCancel.Location = new System.Drawing.Point(532, 308);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new System.Drawing.Size(100, 36);
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;

            // MonitorForm
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(648, 360);
            Controls.Add(lblStatus);
            Controls.Add(pBar);
            Controls.Add(lstLog);
            Controls.Add(btnUnsafe);
            Controls.Add(btnAsync);
            Controls.Add(btnBeginInvoke);
            Controls.Add(btnCancel);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "MonitorForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Section 10-4: Updating Controls from Other Threads (.NET 10)";
            FormClosing += MonitorForm_FormClosing;
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
