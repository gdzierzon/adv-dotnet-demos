using System.Xml.Linq;

namespace Section9_5_LinqToXml
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Module 9, Section 9-5: LINQ to XML (System.Xml.Linq) ===\n");

            string dataDir = Path.Combine(AppContext.BaseDirectory, "Data");
            string departmentsPath = Path.Combine(dataDir, "Departments.xml");
            string staffPath = Path.Combine(dataDir, "Staff.xml");

            DemoQuerySingleXmlDocument(staffPath);
            DemoJoinTwoXmlDocuments(departmentsPath, staffPath);
            DemoFunctionalXmlConstructionAndModification(departmentsPath, staffPath);
        }

        /// <summary>
        /// Loads Staff.xml with XDocument.Load() and queries Descendants using explicit casts
        /// on elements and attributes.
        /// (Student Guide pp. 9-80 to 9-82)
        /// </summary>
        private static void DemoQuerySingleXmlDocument(string staffPath)
        {
            Console.WriteLine("--- 1. Querying an XDocument with Descendants & Typed Casts ---");

            XDocument staffDoc = XDocument.Load(staffPath);

            // Retrieve active staff members in Department 10 (Engineering)
            var engineeringStaff =
                from m in staffDoc.Descendants("Member")
                where (bool?)m.Attribute("active") == true
                   && (int?)m.Element("DeptId") == 10
                orderby (decimal?)m.Element("Salary") descending
                select new
                {
                    Name = (string?)m.Element("FullName") ?? string.Empty,
                    Role = (string?)m.Element("Role") ?? string.Empty,
                    Salary = (decimal?)m.Element("Salary") ?? 0m
                };

            Console.WriteLine("  Active Engineering Staff (DeptId == 10):");
            foreach (var person in engineeringStaff)
            {
                Console.WriteLine($"    {person.Name,-16} | {person.Role,-24} | {person.Salary:C0}");
            }

            Console.WriteLine();
        }

        /// <summary>
        /// Joins two separate XML documents (Departments.xml and Staff.xml) using LINQ join.
        /// (Models multi-document LINQ to XML joins cleanly without touching lab files.)
        /// </summary>
        private static void DemoJoinTwoXmlDocuments(string departmentsPath, string staffPath)
        {
            Console.WriteLine("--- 2. Joining Two XML Documents (Departments.xml + Staff.xml) ---");

            XDocument deptsDoc = XDocument.Load(departmentsPath);
            XDocument staffDoc = XDocument.Load(staffPath);

            var directory =
                from m in staffDoc.Descendants("Member")
                join d in deptsDoc.Descendants("Department")
                    on (int?)m.Element("DeptId") equals (int?)d.Element("DeptId")
                where (bool?)m.Attribute("active") == true
                orderby (string?)d.Element("DeptName"), (string?)m.Element("FullName")
                select new
                {
                    Department = (string?)d.Element("DeptName") ?? string.Empty,
                    Location = (string?)d.Element("Location") ?? string.Empty,
                    FullName = (string?)m.Element("FullName") ?? string.Empty,
                    Role = (string?)m.Element("Role") ?? string.Empty
                };

            Console.WriteLine($"  {"Department",-14} {"Location",-10} {"Name",-16} {"Role"}");
            Console.WriteLine($"  {new string('-', 14)} {new string('-', 10)} {new string('-', 16)} {new string('-', 24)}");
            foreach (var entry in directory)
            {
                Console.WriteLine($"  {entry.Department,-14} {entry.Location,-10} {entry.FullName,-16} {entry.Role}");
            }

            Console.WriteLine();
        }

        /// <summary>
        /// Demonstrates functional XML construction with XElement and XAttribute, modifying
        /// an element in memory, and transforming a LINQ query directly into XML.
        /// (Student Guide pp. 9-83 to 9-84)
        /// </summary>
        private static void DemoFunctionalXmlConstructionAndModification(string departmentsPath, string staffPath)
        {
            Console.WriteLine("--- 3. Creating & Modifying XML in Code (XElement & XAttribute) ---");

            // Functional construction directly modeled on Student Guide p. 9-84
            XElement contacts =
                new XElement("Contacts",
                    new XElement("Contact", new XAttribute("Id", "3"),
                        new XElement("Name", "Siddalee Grace"),
                        new XElement("Phone", "(817) 555-2006")),
                    new XElement("Contact", new XAttribute("Id", "4"),
                        new XElement("Name", "Elisha Aslan"),
                        new XElement("Phone", "(817) 555-2007")),
                    new XElement("Contact", new XAttribute("Id", "5"),
                        new XElement("Name", "Pursalane Faye"),
                        new XElement("Phone", "(817) 555-2009")));

            // Add a new element dynamically
            contacts.Add(
                new XElement("Contact", new XAttribute("Id", "6"),
                    new XElement("Name", "Zephaniah Hugh"),
                    new XElement("Phone", "(817) 555-2012")));

            string contactsOutputPath = Path.Combine(AppContext.BaseDirectory, "ContactsOutput.xml");
            contacts.Save(contactsOutputPath);

            Console.WriteLine(contacts);
            Console.WriteLine($"\n  Saved to: {contactsOutputPath}\n");

            // Bonus: Transform a LINQ query directly into a summary XML document
            XDocument deptsDoc = XDocument.Load(departmentsPath);
            XDocument staffDoc = XDocument.Load(staffPath);

            XElement summaryReport =
                new XElement("DepartmentHeadcount",
                    from d in deptsDoc.Descendants("Department")
                    let deptId = (int)d.Element("DeptId")!
                    let activeCount = staffDoc.Descendants("Member")
                        .Count(m => (int?)m.Element("DeptId") == deptId && (bool?)m.Attribute("active") == true)
                    select new XElement("Summary",
                        new XAttribute("Department", (string)d.Element("DeptName")!),
                        new XAttribute("ActiveHeadcount", activeCount)));

            Console.WriteLine("--- 4. LINQ-to-XML Functional Transformation (Summary Report) ---");
            Console.WriteLine(summaryReport);
            Console.WriteLine();
        }
    }
}
