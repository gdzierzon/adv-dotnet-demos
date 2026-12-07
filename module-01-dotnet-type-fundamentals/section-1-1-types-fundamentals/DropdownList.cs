namespace TypesFundamentals
{
    class DropdownList : UIElement
    {
        public int SelectedIndex { get; set; }
        public DropdownList(string id, int selectedIndex) : base(id) { SelectedIndex = selectedIndex; }
    }
}
