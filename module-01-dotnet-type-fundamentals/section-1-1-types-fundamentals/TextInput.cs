namespace TypesFundamentals
{
    class TextInput : UIElement
    {
        public string Text { get; set; }
        public TextInput(string id, string text) : base(id) { Text = text; }
    }
}
