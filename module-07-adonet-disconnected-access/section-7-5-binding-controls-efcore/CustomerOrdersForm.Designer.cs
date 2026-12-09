namespace Section7_5_BindingControlsEfCore
{
    partial class CustomerOrdersForm
    {
        private System.ComponentModel.IContainer components = null;

        private Label lblCustomer = null!;
        private ComboBox cboCustomers = null!;
        private Label lblCustomerId = null!;
        private TextBox txtCustomerId = null!;
        private Label lblContactName = null!;
        private TextBox txtContactName = null!;
        private Label lblCountry = null!;
        private TextBox txtCountry = null!;
        private Label lblOrdersHeader = null!;
        private DataGridView dgvOrders = null!;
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
            lblCustomer = new Label();
            cboCustomers = new ComboBox();
            lblCustomerId = new Label();
            txtCustomerId = new TextBox();
            lblContactName = new Label();
            txtContactName = new TextBox();
            lblCountry = new Label();
            txtCountry = new TextBox();
            lblOrdersHeader = new Label();
            dgvOrders = new DataGridView();
            lblStatus = new Label();

            ((System.ComponentModel.ISupportInitialize)dgvOrders).BeginInit();
            SuspendLayout();

            // lblCustomer
            lblCustomer.AutoSize = true;
            lblCustomer.Location = new Point(16, 18);
            lblCustomer.Name = "lblCustomer";
            lblCustomer.Size = new Size(65, 15);
            lblCustomer.Text = "Customer:";

            // cboCustomers
            cboCustomers.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCustomers.FormattingEnabled = true;
            cboCustomers.Location = new Point(100, 15);
            cboCustomers.Name = "cboCustomers";
            cboCustomers.Size = new Size(300, 23);
            cboCustomers.SelectedIndexChanged += cboCustomers_SelectedIndexChanged;

            // lblCustomerId
            lblCustomerId.AutoSize = true;
            lblCustomerId.Location = new Point(420, 18);
            lblCustomerId.Name = "lblCustomerId";
            lblCustomerId.Size = new Size(92, 15);
            lblCustomerId.Text = "SelectedValue:";

            // txtCustomerId
            txtCustomerId.Location = new Point(518, 15);
            txtCustomerId.Name = "txtCustomerId";
            txtCustomerId.ReadOnly = true;
            txtCustomerId.Size = new Size(100, 23);

            // lblContactName
            lblContactName.AutoSize = true;
            lblContactName.Location = new Point(16, 52);
            lblContactName.Name = "lblContactName";
            lblContactName.Size = new Size(54, 15);
            lblContactName.Text = "Contact:";

            // txtContactName
            txtContactName.Location = new Point(100, 49);
            txtContactName.Name = "txtContactName";
            txtContactName.ReadOnly = true;
            txtContactName.Size = new Size(200, 23);

            // lblCountry
            lblCountry.AutoSize = true;
            lblCountry.Location = new Point(320, 52);
            lblCountry.Name = "lblCountry";
            lblCountry.Size = new Size(53, 15);
            lblCountry.Text = "Country:";

            // txtCountry
            txtCountry.Location = new Point(380, 49);
            txtCountry.Name = "txtCountry";
            txtCountry.ReadOnly = true;
            txtCountry.Size = new Size(140, 23);

            // lblOrdersHeader
            lblOrdersHeader.AutoSize = true;
            lblOrdersHeader.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblOrdersHeader.Location = new Point(16, 90);
            lblOrdersHeader.Name = "lblOrdersHeader";
            lblOrdersHeader.Size = new Size(120, 15);
            lblOrdersHeader.Text = "Customer Orders:";

            // dgvOrders
            dgvOrders.AllowUserToAddRows = false;
            dgvOrders.AllowUserToDeleteRows = false;
            dgvOrders.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvOrders.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvOrders.Location = new Point(16, 112);
            dgvOrders.Name = "dgvOrders";
            dgvOrders.ReadOnly = true;
            dgvOrders.Size = new Size(650, 280);

            // lblStatus
            lblStatus.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lblStatus.AutoSize = true;
            lblStatus.ForeColor = SystemColors.GrayText;
            lblStatus.Location = new Point(16, 404);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(100, 15);
            lblStatus.Text = "Loading...";

            // CustomerOrdersForm
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(682, 432);
            Controls.Add(lblCustomer);
            Controls.Add(cboCustomers);
            Controls.Add(lblCustomerId);
            Controls.Add(txtCustomerId);
            Controls.Add(lblContactName);
            Controls.Add(txtContactName);
            Controls.Add(lblCountry);
            Controls.Add(txtCountry);
            Controls.Add(lblOrdersHeader);
            Controls.Add(dgvOrders);
            Controls.Add(lblStatus);
            Name = "CustomerOrdersForm";
            Text = "Section 7-5: WinForms Master-Detail Data Binding with EF Core (Customers & Orders)";
            Load += CustomerOrdersForm_Load;

            ((System.ComponentModel.ISupportInitialize)dgvOrders).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
