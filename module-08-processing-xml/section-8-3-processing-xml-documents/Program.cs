using System.Globalization;
using System.Xml;
using System.Xml.XPath;

namespace Section8_3_ProcessingXmlDocuments
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Module 8, Section 8-3: Processing XML Documents (DOM & XPath) ===\n");

            string dataDir = Path.Combine(AppContext.BaseDirectory, "Data");
            string employeesPath = Path.Combine(dataDir, "CompanyEmployees.xml");
            string authorsPath = Path.Combine(dataDir, "Authors.xml");
            string booksPath = Path.Combine(dataDir, "Books.xml");

            DemoXmlDocumentDomUpdate(employeesPath);
            DemoXPathQueries(booksPath);
            DemoCrossDocumentXPathLookup(authorsPath, booksPath);
            DemoXPathNavigatorCursorTraversal(booksPath);
        }

        /// <summary>
        /// Loads CompanyEmployees.xml into an editable XmlDocument (DOM), selects nodes with XPath,
        /// updates matching elements, and saves an indented output file.
        /// (Student Guide pp. 8-28 to 8-33)
        /// </summary>
        private static void DemoXmlDocumentDomUpdate(string inputPath)
        {
            Console.WriteLine("--- 1. XmlDocument (DOM): Querying & Updating Nodes with XPath ---");

            XmlDocument doc = new XmlDocument();
            doc.Load(inputPath);

            XmlNode? root = doc.DocumentElement;
            if (root == null) return;

            // Find every employee whose nested name/last-name equals 'Daniel'
            XmlNodeList? matches = root.SelectNodes("//employee[name/last-name='Daniel']");
            if (matches != null)
            {
                Console.WriteLine($"  Found {matches.Count} employee(s) with last-name 'Daniel'. Applying 1.5x raise:");

                foreach (XmlNode emp in matches)
                {
                    // NOTE: Use relative XPath "pay" (not "//pay", which searches from the document root
                    // and would always return the very first <pay> node in the entire document!).
                    XmlNode? firstNameNode = emp.SelectSingleNode("name/first-name");
                    XmlNode? payNode = emp.SelectSingleNode("pay");

                    if (payNode != null)
                    {
                        decimal currentPay = decimal.Parse(payNode.InnerText, CultureInfo.InvariantCulture);
                        decimal newPay = currentPay * 1.5m;
                        payNode.InnerText = newPay.ToString("F2", CultureInfo.InvariantCulture);

                        Console.WriteLine(
                            $"    {firstNameNode?.InnerText} Daniel: {currentPay:C} -> {newPay:C}");
                    }
                }
            }

            string outputPath = Path.Combine(AppContext.BaseDirectory, "UpdatedEmployees.xml");
            XmlWriterSettings settings = new XmlWriterSettings { Indent = true, IndentChars = "  " };
            using (XmlWriter writer = XmlWriter.Create(outputPath, settings))
            {
                doc.Save(writer);
            }
            Console.WriteLine($"  Saved updated DOM to: {outputPath}\n");
        }

        /// <summary>
        /// Demonstrates XPathDocument + XPathNavigator + XPathNodeIterator with the core XPath syntax forms.
        /// (Student Guide pp. 8-31 & 8-34 to 8-37)
        /// </summary>
        private static void DemoXPathQueries(string booksPath)
        {
            Console.WriteLine("--- 2. XPathDocument & XPathNavigator Queries ---");

            XPathDocument booksDoc = new XPathDocument(booksPath);
            XPathNavigator nav = booksDoc.CreateNavigator();

            // Query A: All Title nodes anywhere in the document (//Title)
            Console.WriteLine("  All book titles (//Title):");
            XPathNodeIterator allTitles = nav.Select("//Title");
            while (allTitles.MoveNext())
            {
                Console.WriteLine($"    - {allTitles.Current?.Value}");
            }

            // Query B: Attribute predicate (//Book[@genre='scifi']/Title)
            Console.WriteLine("\n  Sci-Fi titles (//Book[@genre='scifi']/Title):");
            XPathNodeIterator sciFi = nav.Select("//Book[@genre='scifi']/Title");
            while (sciFi.MoveNext())
            {
                Console.WriteLine($"    - {sciFi.Current?.Value}");
            }

            // Query C: Sibling predicate (//Book/Title[../Price > 15])
            Console.WriteLine("\n  Books priced over $15 (//Book/Title[../Price > 15]):");
            XPathNodeIterator pricey = nav.Select("//Book/Title[../Price > 15]");
            while (pricey.MoveNext())
            {
                Console.WriteLine($"    - {pricey.Current?.Value}");
            }

            Console.WriteLine();
        }

        /// <summary>
        /// Demonstrates looking up an AuthorId in Authors.xml via SelectSingleNode(), then querying
        /// Books.xml for matching books via Select() — models cross-document XPath queries.
        /// </summary>
        private static void DemoCrossDocumentXPathLookup(string authorsPath, string booksPath)
        {
            Console.WriteLine("--- 3. Cross-Document XPath Lookup (Authors.xml -> Books.xml) ---");

            XPathDocument authorsDoc = new XPathDocument(authorsPath);
            XPathDocument booksDoc = new XPathDocument(booksPath);

            XPathNavigator authorNav = authorsDoc.CreateNavigator();
            XPathNavigator bookNav = booksDoc.CreateNavigator();

            string selectedAuthor = "J.R.R. Tolkien";
            string authorQuery = $"//Author[AuthorName='{selectedAuthor}']/AuthorId";
            XPathNavigator? authorIdNode = authorNav.SelectSingleNode(authorQuery);

            if (authorIdNode != null)
            {
                string authorId = authorIdNode.Value;
                Console.WriteLine($"  Author '{selectedAuthor}' has AuthorId = {authorId}. Matching books:");

                string booksQuery = $"//Book[AuthorId='{authorId}']";
                XPathNodeIterator matchingBooks = bookNav.Select(booksQuery);

                while (matchingBooks.MoveNext())
                {
                    XPathNavigator? currentBook = matchingBooks.Current;
                    string title = currentBook?.SelectSingleNode("Title")?.Value ?? string.Empty;
                    string price = currentBook?.SelectSingleNode("Price")?.Value ?? "0";
                    Console.WriteLine($"    - {title} (${price})");
                }
            }

            Console.WriteLine();
        }

        /// <summary>
        /// Demonstrates cursor-style node-by-node traversal with XPathNavigator (MoveToRoot,
        /// MoveToFirstChild, MoveToNext, MoveToParent).
        /// (Student Guide pp. 8-38 to 8-39)
        /// </summary>
        private static void DemoXPathNavigatorCursorTraversal(string booksPath)
        {
            Console.WriteLine("--- 4. Cursor-Style Traversal with XPathNavigator ---");

            XPathDocument doc = new XPathDocument(booksPath);
            XPathNavigator nav = doc.CreateNavigator();

            nav.MoveToRoot();              // Document root
            nav.MoveToFirstChild();        // <Library>
            bool hasBook = nav.MoveToFirstChild(); // First <Book>

            while (hasBook)
            {
                string genre = nav.GetAttribute("genre", string.Empty);
                string title = string.Empty;
                string price = string.Empty;

                bool hasField = nav.MoveToFirstChild();
                while (hasField)
                {
                    if (nav.Name == "Title") title = nav.Value;
                    if (nav.Name == "Price") price = nav.Value;
                    hasField = nav.MoveToNext();
                }

                Console.WriteLine($"  [{genre,-7}] {title,-30} ${price}");

                nav.MoveToParent();        // Back to current <Book>
                hasBook = nav.MoveToNext(); // Advance to next <Book>
            }

            Console.WriteLine();
        }
    }
}
