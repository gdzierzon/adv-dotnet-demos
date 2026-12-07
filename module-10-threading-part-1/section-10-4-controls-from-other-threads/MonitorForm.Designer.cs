#nullable enable
namespace CrossThreadControlsDemo
{
    partial class MonitorForm
    {
        private System.ComponentModel.IContainer? components = null;

        private Label lblBatchSize = null!;
        private TextBox txtBatchSize = null!;
        private Label lblStatus = null!;
        private TextBox txtStatus = null!;
        private ProgressBar pBar = null!;
        private ListBox lstLog = null!;
        private Button btnStartSafe = null!;
        private Button btnStartUnsafe = null!;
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
            lblBatchSize = new Label();
            txtBatchSize = new TextBox();
            lblStatus = new Label();
            txtStatus = new TextBox();
            pBar = new ProgressBar();
            lstLog = new ListBox();
            btnStartSafe = new Button();
            btnStartUnsafe = new Button();
            btnCancel = new Button();
            SuspendLayout();

            // lblBatchSize
            lblBatchSize.AutoSize = true;
            lblBatchSize.Location = new System.Drawing.Point(16, 18);
            lblBatchSize.Name = "lblBatchSize";
            lblBatchSize.Size = new System.Drawing.Size(118, 15);
            lblBatchSize.Text = "Sensor Samples (5-50):";

            // txtBatchSize
            txtBatchSize.Location = new System.Drawing.Point(150, 15);
            txtBatchSize.Name = "txtBatchSize";
            txtBatchSize.Size = new System.Drawing.Size(70, 23);
            txtBatchSize.Text = "15";

            // lblStatus
            lblStatus.AutoSize = true;
            lblStatus.Location = new System.Drawing.Point(16, 52);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new System.Drawing.Size(42, 15);
            lblStatus.Text = "Status:";

            // txtStatus
            txtStatus.Location = new System.Drawing.Point(70, 49);
            txtStatus.Name = "txtStatus";
            txtStatus.ReadOnly = true;
            txtStatus.Size = new System.Drawing.Size(440, 23);
            txtStatus.Text = "Idle — click 'Start Safe Monitor' to see InvokeRequired + Invoke.";

            // pBar
            pBar.Location = new System.Drawing.Point(16, 84);
            pBar.Name = "pBar";
            pBar.Size = new System.Drawing.Size(494, 24);
            pBar.Step = 1;

            // lstLog
            lstLog.FormattingEnabled = true;
            lstLog.Location = new System.Drawing.Point(16, 120);
            lstLog.Name = "lstLog";
            lstLog.Size = new System.Drawing.Size(494, 199);

            // btnStartSafe
            btnStartSafe.Location = new System.Drawing.Point(16, 332);
            btnStartSafe.Name = "btnStartSafe";
            btnStartSafe.Size = new System.Drawing.Size(165, 32);
            btnStartSafe.Text = "Start Safe Monitor (Invoke)";
            btnStartSafe.UseVisualStyleBackColor = true;
            btnStartSafe.Click += btnStartSafe_Click;

            // btnStartUnsafe
            btnStartUnsafe.Location = new System.Drawing.Point(190, 332);
            btnStartUnsafe.Name = "btnStartUnsafe";
            btnStartUnsafe.Size = new System.Drawing.Size(195, 32);
            btnStartUnsafe.Text = "Demo Unsafe Cross-Thread Call";
            btnStartUnsafe.UseVisualStyleBackColor = true;
            btnStartUnsafe.Click += btnStartUnsafe_Click;

            // btnCancel
            btnCancel.Enabled = false;
            btnCancel.Location = new System.Drawing.Point(394, 332);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new System.Drawing.Size(116, 32);
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;

            // MonitorForm
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(526, 380);
            Controls.Add(lblBatchSize);
            Controls.Add(txtBatchSize);
            Controls.Add(lblStatus);
            Controls.Add(txtStatus);
            Controls.Add(pBar);
            Controls.Add(lstLog);
            Controls.Add(btnStartSafe);
            Controls.Add(btnStartUnsafe);
            Controls.Add(btnCancel);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "MonitorForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Section 10-4: Sensor Telemetry Monitor (Cross-Thread Controls)";
            FormClosing += MonitorForm_FormClosing;
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
