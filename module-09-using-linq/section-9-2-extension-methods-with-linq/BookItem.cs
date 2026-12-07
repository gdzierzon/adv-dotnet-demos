namespace Section9_2_ExtensionMethodsWithLinq
{
    public class BookItem
    {
        public string Title { get; set; }
        public decimal Price { get; set; }

        public BookItem(string title, decimal price)
        {
            Title = title;
            Price = price;
        }
    }
}
