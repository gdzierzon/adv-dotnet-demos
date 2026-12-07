using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization;
using System.Text.Json;
using System.Xml;
using System.Xml.Serialization;

namespace AppendixASerialization
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            Console.WriteLine("=================================================================");
            Console.WriteLine(" Appendix A: Serialization in .NET 10");
            Console.WriteLine("=================================================================");
            Console.WriteLine();

            ShowLegacyMigrationNote();

            string outputDir = Path.Combine(Path.GetTempPath(), "AdvNet_AppendixA_Serialization");
            Directory.CreateDirectory(outputDir);
            Console.WriteLine($"Serialization output folder: {outputDir}");
            Console.WriteLine();

            DemoSystemTextJson(outputDir);
            DemoXmlSerializer(outputDir);
            DemoDataContractSerializer(outputDir);

            Console.WriteLine("All three .NET 10 serialization demos completed successfully.");
        }

        private static void ShowLegacyMigrationNote()
        {
            // [NET 10 NOTE]:
            // In .NET Framework 4.x, Appendix A covered BinaryFormatter and SoapFormatter.
            //   - BinaryFormatter was obsoleted in .NET 5 (SYSLIB0011) and PERMANENTLY REMOVED
            //     from the runtime in .NET 9+ due to unfixable deserialization security vulnerabilities
            //     (calling it throws PlatformNotSupportedException).
            //   - SoapFormatter was never ported to .NET Core / .NET 5+.
            // Modern .NET 10 applications use System.Text.Json (primary), XmlSerializer, or DataContractSerializer.
            Console.WriteLine("[NET 10 MIGRATION NOTE]");
            Console.WriteLine("  - BinaryFormatter: Permanently removed in .NET 9+ (SYSLIB0011 / security risk).");
            Console.WriteLine("  - SoapFormatter:   Removed from modern .NET.");
            Console.WriteLine("  - Recommended replacements demonstrated below:");
            Console.WriteLine("      1. System.Text.Json.JsonSerializer  (fast, modern default)");
            Console.WriteLine("      2. System.Xml.Serialization.XmlSerializer (matches Student Guide)");
            Console.WriteLine("      3. System.Runtime.Serialization.DataContractSerializer (private fields & circular refs)");
            Console.WriteLine();
        }

        private static void DemoSystemTextJson(string outputDir)
        {
            Console.WriteLine("--- 1. System.Text.Json.JsonSerializer (Modern Replacement for Binary/SOAP) ---");

            // Same employees from Student Guide Appendix A (Zack, Cameron, James)
            List<Employee> myStaff = new List<Employee>
            {
                new Employee(10, "Zack", 42.50f) { InternalAuditNote = "Top Secret" },
                new Employee(20, "Cameron", 48.00f) { InternalAuditNote = "Top Secret" },
                new Employee(30, "James", 55.25f) { InternalAuditNote = "Top Secret" }
            };

            JsonSerializerOptions options = new JsonSerializerOptions
            {
                WriteIndented = true
            };

            string jsonPath = Path.Combine(outputDir, "Staff.json");

            // Serialize to file
            using (FileStream writeStream = File.Create(jsonPath))
            {
                JsonSerializer.Serialize(writeStream, myStaff, options);
            }

            Console.WriteLine("Serialized JSON output (notice [JsonPropertyName] and omitted [JsonIgnore]):");
            Console.WriteLine(File.ReadAllText(jsonPath));

            // Deserialize from file
            List<Employee>? staffFromJson;
            using (FileStream readStream = File.OpenRead(jsonPath))
            {
                staffFromJson = JsonSerializer.Deserialize<List<Employee>>(readStream, options);
            }

            Console.WriteLine("Deserialized employees from JSON:");
            if (staffFromJson is not null)
            {
                foreach (Employee emp in staffFromJson)
                {
                    Console.WriteLine($"  {emp} | InternalAuditNote = \"{emp.InternalAuditNote}\"");
                }
            }

            Console.WriteLine();
        }

        private static void DemoXmlSerializer(string outputDir)
        {
            Console.WriteLine("--- 2. System.Xml.Serialization.XmlSerializer (Matches Student Guide) ---");

            // [NET 10 NOTE]: XmlSerializer is still fully supported in .NET 10.
            // Just like the Student Guide teaches, classes need a public parameterless constructor,
            // and custom collections must implement IEnumerable and provide a public Add method.
            EmployeeList myStaff = new EmployeeList();
            myStaff.Add(new Employee(10, "Zack"));
            myStaff.Add(new Employee(20, "Cameron"));
            myStaff.Add(new Employee(30, "James"));

            XmlSerializer xmlSerializer = new XmlSerializer(typeof(EmployeeList));
            string xmlPath = Path.Combine(outputDir, "Staff.xml");

            // Serialize to XML file
            using (FileStream writeStream = File.Create(xmlPath))
            {
                xmlSerializer.Serialize(writeStream, myStaff);
            }

            Console.WriteLine("Serialized XML output:");
            Console.WriteLine(File.ReadAllText(xmlPath));

            // Deserialize from XML file
            EmployeeList? staffFromXml;
            using (FileStream readStream = File.OpenRead(xmlPath))
            {
                staffFromXml = xmlSerializer.Deserialize(readStream) as EmployeeList;
            }

            Console.WriteLine("Deserialized employees from XML:");
            if (staffFromXml is not null)
            {
                for (int i = 0; i < staffFromXml.Count; i++)
                {
                    Console.WriteLine($"  {staffFromXml[i]}");
                }
            }

            Console.WriteLine();
        }

        private static void DemoDataContractSerializer(string outputDir)
        {
            Console.WriteLine("--- 3. DataContractSerializer (Private Fields + Circular References) ---");

            // [NET 10 NOTE]: DataContractSerializer (System.Runtime.Serialization) is still supported
            // in .NET 10 and is ideal when migrating BinaryFormatter graphs that rely on private fields
            // or circular object references.
            StaffMember director = new StaffMember(100, "Zack", 125_000m, "BADGE-Z100");
            StaffMember lead = new StaffMember(200, "Cameron", 105_000m, "BADGE-C200")
            {
                Manager = director
            };
            StaffMember engineer = new StaffMember(300, "James", 95_000m, "BADGE-J300")
            {
                Manager = director
            };

            // Establish circular references (Director -> DirectReports -> Manager -> Director)
            director.DirectReports.Add(lead);
            director.DirectReports.Add(engineer);

            DataContractSerializer dcSerializer = new DataContractSerializer(typeof(StaffMember));
            string dcPath = Path.Combine(outputDir, "StaffGraph.datacontract.xml");

            XmlWriterSettings writerSettings = new XmlWriterSettings { Indent = true };
            using (XmlWriter writer = XmlWriter.Create(dcPath, writerSettings))
            {
                dcSerializer.WriteObject(writer, director);
            }

            Console.WriteLine("Serialized DataContract XML (notice z:Id / z:Ref preserving circular refs):");
            Console.WriteLine(File.ReadAllText(dcPath));

            StaffMember? deserializedDirector;
            using (FileStream readStream = File.OpenRead(dcPath))
            {
                deserializedDirector = dcSerializer.ReadObject(readStream) as StaffMember;
            }

            Console.WriteLine("Deserialized object graph from DataContractSerializer:");
            if (deserializedDirector is not null)
            {
                Console.WriteLine($"  Director: {deserializedDirector}");
                foreach (StaffMember report in deserializedDirector.DirectReports)
                {
                    bool sameManagerInstance = ReferenceEquals(report.Manager, deserializedDirector);
                    Console.WriteLine($"  Report:   {report} | ReferenceEquals(Manager, Director) = {sameManagerInstance}");
                }
            }

            Console.WriteLine();
        }
    }
}
