namespace TypesFundamentals
{
    // Small class hierarchy to demonstrate casting (models SG p. 1-14 Control / ListBox / TextBox
    // without requiring Windows-only WinForms types in a cross-platform console demo)
    class UIElement
    {
        public string Id { get; set; }
        public UIElement(string id) { Id = id; }
    }
}
