using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

namespace CommonDotNetInterfaces
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=================================================================");
            Console.WriteLine("Module 2, Section 2-5: Implementing Common .NET Interfaces (.NET 10)");
            Console.WriteLine("=================================================================");

            // 1. Load products from products.txt using StreamReader & sort via IComparable<T>
            Console.WriteLine("\n--- 1. Loading File & Sorting with IComparable<Product> (Name, then Price) ---");
            List<Product> products = LoadProducts(Path.Combine(AppContext.BaseDirectory, "products.txt"));

            products.Sort(); // Uses Product.CompareTo(Product? other)
            foreach (Product p in products)
            {
                Console.WriteLine("  {0}", p);
            }

            // 2. Alternative ordering via nested IComparer<Product> (SG p. 2-86 to 2-87)
            Console.WriteLine("\n--- 2. Sorting with IComparer<Product> (Price Descending) ---");
            products.Sort(new Product.PriceDescendingComparer());
            foreach (Product p in products)
            {
                Console.WriteLine("  {0}", p);
            }

            // 3. ICloneable: Reference Copy vs. Shallow Copy vs. Deep Clone (SG p. 2-89 to 2-92)
            Console.WriteLine("\n--- 3. ICloneable: Reference Assignment vs. Shallow Copy vs. Deep Copy ---");
            Product original = new Product("Ergonomic Chair", 299.00m, "Furniture", "Northwind Seating");

            // Reference assignment: both variables point to the same object
            Product refAlias = original;
            refAlias.Price = 279.00m;
            Console.WriteLine("  After mutating refAlias.Price:  original.Price = {0:C} (CHANGED!)", original.Price);

            // Shallow copy: separate Product, but shared SupplierInfo reference
            Product shallow = original.ShallowCopy();
            shallow.Supplier.SupplierName = "Shared Supplier Mutation";
            Console.WriteLine("  After mutating shallow.Supplier: original.Supplier = \"{0}\" (SHARED!)",
                original.Supplier.SupplierName);

            // Deep clone via ICloneable.Clone(): independent Product AND independent SupplierInfo
            original.Supplier.SupplierName = "Northwind Seating";
            Product deepCopy = (Product)original.Clone();
            deepCopy.Price = 199.00m;
            deepCopy.Supplier.SupplierName = "Independent Supplier";
            Console.WriteLine("  Original after deep clone edit:  Price={0:C}, Supplier=\"{1}\"",
                original.Price, original.Supplier.SupplierName);
            Console.WriteLine("  DeepCopy after edit:             Price={0:C}, Supplier=\"{1}\"",
                deepCopy.Price, deepCopy.Supplier.SupplierName);

            // 4. IDisposable & 'using' Statement (SG p. 2-99 to 2-102)
            Console.WriteLine("\n--- 4. IDisposable: Explicit Dispose() and 'using' Statement ---");
            ResourceManager manualMgr = new ResourceManager();
            manualMgr.DoWork("manual");
            manualMgr.Dispose();

            Console.WriteLine();
            using (ResourceManager scopedMgr = new ResourceManager())
            {
                scopedMgr.DoWork("inside using block");
            } // Dispose() runs automatically here, even if an exception occurs
        }

        static List<Product> LoadProducts(string filePath)
        {
            List<Product> results = new List<Product>();
            using (StreamReader reader = new StreamReader(filePath))
            {
                string? line;
                while ((line = reader.ReadLine()) != null)
                {
                    if (string.IsNullOrWhiteSpace(line)) continue;
                    string[] parts = line.Split(',');
                    string name = parts[0].Trim();
                    decimal price = decimal.Parse(parts[1].Trim(), CultureInfo.InvariantCulture);
                    string category = parts[2].Trim();
                    results.Add(new Product(name, price, category));
                }
            }
            return results;
        }
    }
}
