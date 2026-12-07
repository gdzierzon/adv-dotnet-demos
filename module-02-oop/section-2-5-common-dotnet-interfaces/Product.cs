using System;
using System.Collections.Generic;

namespace CommonDotNetInterfaces
{
    // Implements IComparable<Product> and ICloneable (SG p. 2-82, 2-86, 2-92).
    // Uses Product domain (distinct from Lab 2.1's Person/FamilyList) while modeling
    // the exact IComparable<T> and StreamReader file-loading patterns students need.
    public class Product : IComparable<Product>, ICloneable
    {
        public string Name { get; set; }
        public decimal Price { get; set; }
        public string Category { get; set; }
        public SupplierInfo Supplier { get; set; }

        public Product(string name, decimal price, string category, string supplierName = "Contoso Supply")
        {
            Name = name;
            Price = price;
            Category = category;
            Supplier = new SupplierInfo(supplierName);
        }

        // Default ordering: by Name ascending, then by Price ascending.
        // [NET 10 NOTE]: IComparable<T>.CompareTo expects a nullable parameter 'Product? other'
        // under <Nullable>enable</Nullable>. Omitting '?' triggers warning CS8767!
        public int CompareTo(Product? other)
        {
            if (other is null)
            {
                return 1; // Non-null instance sorts after null
            }

            int nameCompare = string.Compare(Name, other.Name, StringComparison.OrdinalIgnoreCase);
            if (nameCompare != 0)
            {
                return nameCompare;
            }

            return Price.CompareTo(other.Price);
        }

        // Deep copy via ICloneable (SG p. 2-89 to 2-92)
        public object Clone()
        {
            return new Product(Name, Price, Category, Supplier.SupplierName);
        }

        // Shallow copy for contrast with Clone()
        public Product ShallowCopy()
        {
            return (Product)this.MemberwiseClone();
        }

        public override string ToString()
        {
            return $"{Name,-22} | {Category,-12} | {Price,8:C} | Supplier: {Supplier.SupplierName}";
        }

        // Nested IComparer<T> helper class for alternative sorting (SG p. 2-86)
        public class PriceDescendingComparer : IComparer<Product>
        {
            // [NET 10 NOTE]: IComparer<T>.Compare parameters are nullable ('Product? x, Product? y')
            // to match the interface nullability contract cleanly in .NET 10.
            public int Compare(Product? x, Product? y)
            {
                if (ReferenceEquals(x, y)) return 0;
                if (x is null) return 1;
                if (y is null) return -1;

                int priceCompare = y.Price.CompareTo(x.Price); // Descending
                if (priceCompare != 0)
                {
                    return priceCompare;
                }

                return string.Compare(x.Name, y.Name, StringComparison.OrdinalIgnoreCase);
            }
        }
    }
}
