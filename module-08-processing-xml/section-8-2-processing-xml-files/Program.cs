using System.Text;
using System.Xml;
using System.Xml.Schema;

namespace Section8_2_ProcessingXmlFiles
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Module 8, Section 8-2: Processing XML Files ===\n");

            string dataDir = Path.Combine(AppContext.BaseDirectory, "Data");
            string myBooksPath = Path.Combine(dataDir, "MyBooks.xml");

            DemoXmlReaderStreaming(myBooksPath);
            DemoXmlNodeReader(myBooksPath);
            DemoXmlWriter();
            DemoXmlSchemaValidation(
                Path.Combine(dataDir, "BookCatalog.xsd"),
                Path.Combine(dataDir, "BookCatalogValid.xml"),
                Path.Combine(dataDir, "BookCatalogInvalid.xml"));
        }

        /// <summary>
        /// Reads MyBooks.xml forward-only one node at a time, displaying depth indentation,
        /// attributes, text values, and end elements.
        /// (Student Guide pp. 8-12 to 8-14)
        /// </summary>
        private static void DemoXmlReaderStreaming(string filename)
        {
            Console.WriteLine("--- 1. Streaming Read with XmlReader.Create() ---");

            // [NET 10 NOTE]: XmlReader.Create with XmlReaderSettings is preferred over legacy new XmlTextReader()
            // because it enforces secure defaults (DtdProcessing.Prohibit) and standard XML conformance.
            XmlReaderSettings settings = new XmlReaderSettings
            {
                IgnoreWhitespace = true,
                IgnoreComments = true
            };

            string indent = string.Empty;

            using (XmlReader reader = XmlReader.Create(filename, settings))
            {
                while (reader.Read())
                {
                    switch (reader.NodeType)
                    {
                        case XmlNodeType.Element:
                            indent = new string(' ', reader.Depth * 4);
                            Console.Write($"{indent}Begin Node: {reader.Name}");

                            if (reader.HasAttributes)
                            {
                                Console.Write("  Attributes: ");
                                for (int i = 0; i < reader.AttributeCount; i++)
                                {
                                    reader.MoveToAttribute(i);
                                    Console.Write($"({reader.Name} = {reader.Value}) ");
                                }
                                reader.MoveToElement();
                            }
                            Console.WriteLine();
                            break;

                        case XmlNodeType.Text:
                            Console.WriteLine($"{indent}    Text: {reader.Value}");
                            break;

                        case XmlNodeType.EndElement:
                            indent = new string(' ', reader.Depth * 4);
                            Console.WriteLine($"{indent}End Node: {reader.Name}");
                            break;
                    }
                }
            }

            Console.WriteLine();
        }

        /// <summary>
        /// Demonstrates reading an in-memory XmlDocument using streaming XmlNodeReader.
        /// (Student Guide pp. 8-15 to 8-16)
        /// </summary>
        private static void DemoXmlNodeReader(string filename)
        {
            Console.WriteLine("--- 2. Reading an In-Memory XmlDocument with XmlNodeReader ---");

            XmlDocument doc = new XmlDocument();
            doc.Load(filename);

            using (XmlNodeReader reader = new XmlNodeReader(doc))
            {
                while (reader.Read())
                {
                    if (reader.NodeType == XmlNodeType.Element && reader.Name == "title")
                    {
                        Console.WriteLine($"  Book Title: {reader.ReadElementContentAsString()}");
                    }
                }
            }

            Console.WriteLine();
        }

        /// <summary>
        /// Writes a well-formed, indented XML document using XmlWriter.Create() and XmlWriterSettings.
        /// (Student Guide pp. 8-17 to 8-19)
        /// </summary>
        private static void DemoXmlWriter()
        {
            Console.WriteLine("--- 3. Writing Formatted XML with XmlWriter & XmlWriterSettings ---");

            var staff = new List<(int Id, string Name, string Role)>
            {
                (1, "Wile E. Coyote", "Field Engineer"),
                (2, "Road Runner", "Logistics Specialist"),
                (3, "Bugs Bunny", "Operations Lead")
            };

            string outputPath = Path.Combine(AppContext.BaseDirectory, "GeneratedStaff.xml");

            // [NET 10 NOTE]: XmlWriter.Create + XmlWriterSettings replaces legacy new XmlTextWriter()
            // and validates XML conformance automatically.
            XmlWriterSettings writerSettings = new XmlWriterSettings
            {
                Indent = true,
                IndentChars = "  ",
                Encoding = Encoding.UTF8
            };

            using (XmlWriter writer = XmlWriter.Create(outputPath, writerSettings))
            {
                writer.WriteStartDocument();
                writer.WriteStartElement("StaffDirectory");
                writer.WriteAttributeString("Company", "ACME Corp");

                foreach (var member in staff)
                {
                    writer.WriteStartElement("Member");
                    writer.WriteAttributeString("ID", member.Id.ToString());
                    writer.WriteElementString("Name", member.Name);
                    writer.WriteElementString("Role", member.Role);
                    writer.WriteEndElement();
                }

                writer.WriteEndElement(); // </StaffDirectory>
                writer.WriteEndDocument();
            }

            Console.WriteLine($"  Wrote XML to: {outputPath}\n");
            Console.WriteLine(File.ReadAllText(outputPath));
        }

        /// <summary>
        /// Validates both a valid and an invalid XML document against BookCatalog.xsd using XmlSchemaSet.
        /// (Student Guide pp. 8-20 to 8-25)
        /// </summary>
        private static void DemoXmlSchemaValidation(string xsdPath, string validXmlPath, string invalidXmlPath)
        {
            Console.WriteLine("--- 4. Validating XML against an XSD Schema (XmlSchemaSet) ---");

            ValidateDocument(xsdPath, validXmlPath, "BookCatalogValid.xml");
            ValidateDocument(xsdPath, invalidXmlPath, "BookCatalogInvalid.xml");
        }

        private static void ValidateDocument(string xsdPath, string xmlPath, string label)
        {
            Console.WriteLine($"  Validating {label}:");

            bool badDataFound = false;

            XmlSchemaSet schemas = new XmlSchemaSet();
            schemas.Add(string.Empty, xsdPath);

            XmlReaderSettings settings = new XmlReaderSettings
            {
                ValidationType = ValidationType.Schema,
                Schemas = schemas
            };

            settings.ValidationEventHandler += (sender, e) =>
            {
                Console.WriteLine($"    [Validation {e.Severity}] {e.Message}");
                badDataFound = true;
            };

            using (XmlReader reader = XmlReader.Create(xmlPath, settings))
            {
                while (reader.Read())
                {
                    // Validation fires automatically as nodes are streamed.
                }
            }

            if (!badDataFound)
            {
                Console.WriteLine("    Validation successful — 0 errors found.");
            }

            Console.WriteLine();
        }
    }
}
