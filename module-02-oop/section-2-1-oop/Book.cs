using System;

namespace OopFundamentals
{
    // Demonstrates Object Initializers (SG p. 2-34, using Book domain)
    class Book
    {
        private decimal price;

        public decimal Price
        {
            get { return price; }
            set { price = value; }
        }

        public string Title { get; set; } = "";
        public string Author { get; set; } = "";
        public DateTime PublishedDate { get; set; }

        public Book(string title, string author, DateTime publishedDate, decimal price)
        {
            Title = title;
            Author = author;
            PublishedDate = publishedDate;
            this.price = price;
        }
    }
}
