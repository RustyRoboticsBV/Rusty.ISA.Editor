#define RELEASE

using System;
using System.IO;

const string projPath = "../../../";

// Read JSON.
const string schemaPath = projPath + "schema.json";
string json = File.ReadAllText(schemaPath);
Schema schema = new(json);
Console.WriteLine(schema);

// Create directory.
#if RELEASE
const string targetFolder = projPath + "../Godot/Addons/ActionGraph/Serialization/";
#else
const string targetFolder = projPath + "Generated/";
#endif
if (Directory.Exists(targetFolder))
    Directory.Delete(targetFolder, true);
Directory.CreateDirectory(targetFolder);

const string elementsFolder = targetFolder + "Elements/";

// Generate base codec class.
Write(elementsFolder, "Element", BaseElementClassGenerator.Generate(schema));

// Generate base classes.
const string abstractFolder = elementsFolder + "Interfaces/";
foreach (var @abstract in schema.Abstracts)
{
    string code = AbstractElementGenerator.Generate(schema, @abstract);
    string className = 'I' + Names.ClassName(@abstract.Name);
    Write(abstractFolder, className, code);
}

// Generate sealed classes.
const string sealedFolder = elementsFolder + "Sealed/";
foreach (var element in schema.Sealeds)
{
    string code = SealedElementClassGenerator.Generate(schema, element);
    string className = Names.ClassName(element.Name);
    Write(sealedFolder, className, code);
}

// Generate schema class.
Write(targetFolder, "Elements", SchemaGenerator.Generate(schema));

// Generate hasher class.
Write(targetFolder, "Hasher", HasherGenerator.Generate(schema));

// Generate printer class.
Write(elementsFolder, "ElementPrinter", ElementPrinterGenerator.Generate(schema));

// Generate XML parser/serializer.
const string xmlFolder = targetFolder + "XML/";
Write(xmlFolder, "XmlSerializer", XmlSerializerGenerator.Generate(schema));
Write(xmlFolder, "XmlParser", XmlParserGenerator.Generate(schema));

// Generate binary parser/serializer.
const string binaryFolder = targetFolder + "Binary/";
Write(binaryFolder, "BinarySerializer", BinarySerializerGenerator.Generate(schema));
Write(binaryFolder, "BinaryParser", BinaryParserGenerator.Generate(schema));

// Documentation.
const string docsFolder = projPath + "../Docs/";
Write(docsFolder, "Schema", SchemaDocsGenerator.Generate(schema), "md");
Write(docsFolder, "XML Programs", XmlDocsGenerator.Generate(), "md");
Write(docsFolder, "Binary Programs", BinaryDocsGenerator.Generate(), "md");

// ImHex pattern.
const string toolsFolder = projPath + "../Tools/";
Write(toolsFolder, "Binary ActionGraph Program", HexpatGenerator.Generate(schema), "hexpat");

// Write to file method.
static void Write(string folder, string name, string code, string extension = "cs")
{
    if (!Directory.Exists(folder))
        Directory.CreateDirectory(folder);

    var file = File.CreateText(folder + name + "." + extension);
    file.Write(code);
    file.Close();
}