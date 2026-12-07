# Module 8: Processing XML

## Overview

This module explores direct XML processing in .NET using the `System.Xml`, `System.Xml.Schema`, and `System.Xml.XPath` namespaces. Students learn streaming read/write operations (`XmlReader` / `XmlWriter`), XSD schema validation, in-memory DOM manipulation (`XmlDocument`), and fast read-only XPath querying and cursor navigation (`XPathDocument` / `XPathNavigator`).

## Conceptual Section (No Standalone Project Required)

### Section 8-1: Overview of XML
- **Self-Describing Data:** XML defines both data values and hierarchical structure using human- and machine-readable tags.
- **Document Structure:**
  - Optional XML declaration: `<?xml version="1.0" encoding="UTF-8"?>`
  - Exactly **one root element** enclosing nested child elements.
  - Elements have start/end tags (`<title>...</title>`) or self-closing empty tags (`<book name="..." />`).
  - Attributes live inside start tags with quoted values (`type="fiction"`).
- **Element Naming Rules:**
  - Must begin with a letter or underscore (no digits or whitespace).
  - Case-sensitive: `<Book>` and `<book>` are distinct; end tags must match start tags exactly.

## Instructor Demo Projects

| Folder | Student Guide Section | Key Concepts Demonstrated |
| :--- | :--- | :--- |
| [section-8-2-processing-xml-files](section-8-2-processing-xml-files/) | §8-2 Processing XML Files | Streaming `XmlReader.Create` (`IgnoreWhitespace`, `Depth`, `HasAttributes`, `MoveToAttribute`), `XmlNodeReader` over an `XmlDocument`, writing formatted XML with `XmlWriter.Create` + `XmlWriterSettings`, and XSD schema validation (`XmlSchemaSet`, `ValidationType.Schema`, `ValidationEventHandler`) on valid & invalid documents |
| [section-8-3-processing-xml-documents](section-8-3-processing-xml-documents/) | §8-3 Processing XML Documents | `XmlDocument` (DOM) loading, XPath `SelectNodes`/`SelectSingleNode` updates, saving indented XML, `XPathDocument` + `XPathNavigator` + `XPathNodeIterator` query suite, cross-document XPath lookup (`Authors.xml` + `Books.xml`), and manual cursor traversal (`MoveToRoot`, `MoveToFirstChild`, `MoveToNext`, `MoveToParent`) |

## Demo vs. Lab Alignment

| Lab Exercise | Lab Focus | How These Demos Model the Pattern Without Overlap |
| :--- | :--- | :--- |
| **Mod08 Ex01** (`XMLProducts`) | WinForms XPath queries across `Categories.xml` & `Products.xml` using `XPathDocument` + `XPathNavigator` | §8-3 demonstrates the exact same cross-document `SelectSingleNode` + `Select` pattern using `Authors.xml` and `Books.xml` |
| **Mod08 Ex02** (`XMLWriter`) | Console app writing `Landmarks.xml` via `XmlTextWriter` | §8-2 demonstrates writing `GeneratedStaff.xml` with `XmlWriter.Create` + `XmlWriterSettings` (and notes its equivalence to `XmlTextWriter`) |

## .NET 10 Notes

- **Factory Methods Preferred:** While `XmlTextReader` and `XmlTextWriter` (shown in the Student Guide) still compile and run in .NET 10, Microsoft recommends `XmlReader.Create(path, new XmlReaderSettings { ... })` and `XmlWriter.Create(path, new XmlWriterSettings { Indent = true })` because they apply secure defaults (such as disabling DTD processing by default) and provide full XML 1.0 conformance checking.
- **Self-Contained Demos:** All sample XML and XSD files are stored in each project's `Data/` folder and copied automatically to the build output directory (`CopyToOutputDirectory = PreserveNewest`), so both projects run cleanly anywhere with `dotnet run`.
