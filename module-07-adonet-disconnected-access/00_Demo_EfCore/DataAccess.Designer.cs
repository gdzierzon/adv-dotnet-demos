namespace _00_Demo_EfCore;

partial class DataAccess
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    ///  Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        productsGridView = new DataGridView();
        categoriesComboBox = new ComboBox();
        saveButton = new Button();
        deleteButton = new Button();
        ((System.ComponentModel.ISupportInitialize)productsGridView).BeginInit();
        SuspendLayout();
        // 
        // productsGridView
        // 
        productsGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        productsGridView.Location = new Point(12, 74);
        productsGridView.Name = "productsGridView";
        productsGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        productsGridView.Size = new Size(776, 364);
        productsGridView.TabIndex = 0;
        // 
        // categoriesComboBox
        // 
        categoriesComboBox.FormattingEnabled = true;
        categoriesComboBox.Location = new Point(12, 12);
        categoriesComboBox.Name = "categoriesComboBox";
        categoriesComboBox.Size = new Size(345, 23);
        categoriesComboBox.TabIndex = 1;
        // 
        // saveButton
        // 
        saveButton.ForeColor = Color.FromArgb(192, 0, 0);
        saveButton.Location = new Point(584, 14);
        saveButton.Name = "saveButton";
        saveButton.Size = new Size(204, 23);
        saveButton.TabIndex = 2;
        saveButton.Text = "Save";
        saveButton.UseVisualStyleBackColor = true;
        saveButton.Click += saveButton_Click;
        // 
        // deleteButton
        // 
        deleteButton.Location = new Point(584, 43);
        deleteButton.Name = "deleteButton";
        deleteButton.Size = new Size(204, 23);
        deleteButton.TabIndex = 3;
        deleteButton.Text = "Delete";
        deleteButton.UseVisualStyleBackColor = true;
        deleteButton.Click += deleteButton_Click;
        // 
        // DataAccess
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(800, 450);
        Controls.Add(deleteButton);
        Controls.Add(saveButton);
        Controls.Add(categoriesComboBox);
        Controls.Add(productsGridView);
        Name = "DataAccess";
        Text = "DataAccess";
        Load += DataAccess_Load;
        ((System.ComponentModel.ISupportInitialize)productsGridView).EndInit();
        ResumeLayout(false);
    }

    #endregion

    private DataGridView productsGridView;
    private ComboBox categoriesComboBox;
    private Button saveButton;
    private Button deleteButton;
}
