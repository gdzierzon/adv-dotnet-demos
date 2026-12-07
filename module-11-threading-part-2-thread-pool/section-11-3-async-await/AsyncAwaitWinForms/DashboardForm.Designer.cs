#nullable enable
namespace AsyncAwaitWinForms
{
    partial class DashboardForm
    {
        private System.ComponentModel.IContainer? components = null;

        private Label lblHeader = null!;
        private Label lblFeed1 = null!;
        private TextBox txtFeed1 = null!;
        private Label lblFeed2 = null!;
        private TextBox txtFeed2 = null!;
        private Label lblFeed3 = null!;
        private TextBox txtFeed3 = null!;
        private Label lblFeed4 = null!;
        private TextBox txtFeed4 = null!;
        private Button btnSync = null!;
        private Button btnAsyncSequential = null!;
        private Button btnAsyncParallel = null!;
        private Button btnPingUi = null!;
        private Label lblStatus = null!;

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
            lblHeader = new Label();
            lblFeed1 = new Label();
            txtFeed1 = new TextBox();
            lblFeed2 = new Label();
            txtFeed2 = new TextBox();
            lblFeed3 = new Label();
            txtFeed3 = new TextBox();
            lblFeed4 = new Label();
            txtFeed4 = new TextBox();
            btnSync = new Button();
            btnAsyncSequential = new Button();
            btnAsyncParallel = new Button();
            btnPingUi = new Button();
            lblStatus = new Label();
            SuspendLayout();

            // lblHeader
            lblHeader.AutoSize = true;
            lblHeader.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            lblHeader.Location = new System.Drawing.Point(16, 14);
            lblHeader.Name = "lblHeader";
            lblHeader.Size = new System.Drawing.Size(375, 19);
            lblHeader.Text = "Global Weather & Market Feeds (4 slow 1.5s remote calls)";

            // Feed 1
            lblFeed1.AutoSize = true;
            lblFeed1.Location = new System.Drawing.Point(16, 52);
            lblFeed1.Name = "lblFeed1";
            lblFeed1.Size = new System.Drawing.Size(64, 15);
            lblFeed1.Text = "New York:";

            txtFeed1.Location = new System.Drawing.Point(96, 49);
            txtFeed1.Name = "txtFeed1";
            txtFeed1.ReadOnly = true;
            txtFeed1.Size = new System.Drawing.Size(420, 23);

            // Feed 2
            lblFeed2.AutoSize = true;
            lblFeed2.Location = new System.Drawing.Point(16, 86);
            lblFeed2.Name = "lblFeed2";
            lblFeed2.Size = new System.Drawing.Size(51, 15);
            lblFeed2.Text = "London:";

            txtFeed2.Location = new System.Drawing.Point(96, 83);
            txtFeed2.Name = "txtFeed2";
            txtFeed2.ReadOnly = true;
            txtFeed2.Size = new System.Drawing.Size(420, 23);

            // Feed 3
            lblFeed3.AutoSize = true;
            lblFeed3.Location = new System.Drawing.Point(16, 120);
            lblFeed3.Name = "lblFeed3";
            lblFeed3.Size = new System.Drawing.Size(42, 15);
            lblFeed3.Text = "Tokyo:";

            txtFeed3.Location = new System.Drawing.Point(96, 117);
            txtFeed3.Name = "txtFeed3";
            txtFeed3.ReadOnly = true;
            txtFeed3.Size = new System.Drawing.Size(420, 23);

            // Feed 4
            lblFeed4.AutoSize = true;
            lblFeed4.Location = new System.Drawing.Point(16, 154);
            lblFeed4.Name = "lblFeed4";
            lblFeed4.Size = new System.Drawing.Size(48, 15);
            lblFeed4.Text = "Sydney:";

            txtFeed4.Location = new System.Drawing.Point(96, 151);
            txtFeed4.Name = "txtFeed4";
            txtFeed4.ReadOnly = true;
            txtFeed4.Size = new System.Drawing.Size(420, 23);

            // btnSync
            btnSync.Location = new System.Drawing.Point(16, 192);
            btnSync.Name = "btnSync";
            btnSync.Size = new System.Drawing.Size(160, 34);
            btnSync.Text = "1. Sync (Freezes UI)";
            btnSync.UseVisualStyleBackColor = true;
            btnSync.Click += btnSync_Click;

            // btnAsyncSequential
            btnAsyncSequential.Location = new System.Drawing.Point(186, 192);
            btnAsyncSequential.Name = "btnAsyncSequential";
            btnAsyncSequential.Size = new System.Drawing.Size(160, 34);
            btnAsyncSequential.Text = "2. Async Sequential";
            btnAsyncSequential.UseVisualStyleBackColor = true;
            btnAsyncSequential.Click += btnAsyncSequential_Click;

            // btnAsyncParallel
            btnAsyncParallel.Location = new System.Drawing.Point(356, 192);
            btnAsyncParallel.Name = "btnAsyncParallel";
            btnAsyncParallel.Size = new System.Drawing.Size(160, 34);
            btnAsyncParallel.Text = "3. Async WhenAll";
            btnAsyncParallel.UseVisualStyleBackColor = true;
            btnAsyncParallel.Click += btnAsyncParallel_Click;

            // btnPingUi
            btnPingUi.Location = new System.Drawing.Point(16, 238);
            btnPingUi.Name = "btnPingUi";
            btnPingUi.Size = new System.Drawing.Size(500, 32);
            btnPingUi.Text = "Click Me While Loading to Test UI Responsiveness (UI Pings: 0)";
            btnPingUi.UseVisualStyleBackColor = true;
            btnPingUi.Click += btnPingUi_Click;

            // lblStatus
            lblStatus.AutoSize = true;
            lblStatus.Location = new System.Drawing.Point(16, 284);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new System.Drawing.Size(340, 15);
            lblStatus.Text = "Ready — try clicking the responsiveness button during each fetch.";

            // DashboardForm
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(534, 316);
            Controls.Add(lblHeader);
            Controls.Add(lblFeed1);
            Controls.Add(txtFeed1);
            Controls.Add(lblFeed2);
            Controls.Add(txtFeed2);
            Controls.Add(lblFeed3);
            Controls.Add(txtFeed3);
            Controls.Add(lblFeed4);
            Controls.Add(txtFeed4);
            Controls.Add(btnSync);
            Controls.Add(btnAsyncSequential);
            Controls.Add(btnAsyncParallel);
            Controls.Add(btnPingUi);
            Controls.Add(lblStatus);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "DashboardForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Section 11-3: Async/Await WinForms Dashboard";
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
