using System;
using System.IO;

const string projPath = "../../../";

// Read JSON.
const string schemaPath = projPath + "schema.json";
string json = File.ReadAllText(schemaPath);
Schema schema = new(json);
Console.WriteLine(schema);

// Create directories.
const string addonsFolder = projPath + "../Godot/Addons/ActionGraph/";

const string serializationFolder = addonsFolder + "Serialization/";
CreateFolder(serializationFolder);

const string importerFolder = addonsFolder + "Program Importer/";
CreateFolder(importerFolder);



// Elements.
const string elementsFolder = serializationFolder + "Elements/";

// Generate base element class.
Write(elementsFolder, "Element", BaseElementClassGenerator.Generate(schema));

// Generate abstract element classes.
const string abstractFolder = elementsFolder + "Abstract/";
foreach (var @abstract in schema.Abstracts)
{
    string code = AbstractElementGenerator.Generate(schema, @abstract);
    string className = Names.ClassName(@abstract.Name);
    Write(abstractFolder, className, code);
}

// Generate sealed element classes.
const string sealedFolder = elementsFolder + "Sealed/";
foreach (var element in schema.Sealeds)
{
    string code = SealedElementClassGenerator.Generate(schema, element);
    string className = Names.ClassName(element.Name);
    Write(sealedFolder, className, code);
}

// Generate hasher class.
Write(elementsFolder, "Hasher", HasherGenerator.Generate(schema));

// Generate printer class.
Write(elementsFolder, "ElementPrinter", ElementPrinterGenerator.Generate(schema));



// Serializers & parsers.

// Generate XML parser/serializer.
const string xmlFolder = serializationFolder + "XML/";
Write(xmlFolder, "XmlSerializer", XmlSerializerGenerator.Generate(schema));
Write(xmlFolder, "XmlParser", XmlParserGenerator.Generate(schema));

// Generate binary parser/serializer.
const string binaryFolder = serializationFolder + "Binary/";
Write(binaryFolder, "BinarySerializer", BinarySerializerGenerator.Generate(schema));
Write(binaryFolder, "BinaryParser", BinaryParserGenerator.Generate(schema));



// Program import plugin.

// Generate importer classes.
Write(importerFolder, "InstructionProgramImporter", ImporterGenerator.Generate());
Write(importerFolder, "import_plugin", ImportPluginGenerator.Generate(), "gd");
Write(importerFolder, "editor_plugin", EditorPluginGenerator.Generate(), "gd");
Write(importerFolder, "plugin", PluginGenerator.Generate(), "cfg");



// Docs and tools.

// Documentation.
const string docsFolder = projPath + "../Docs/";
Write(docsFolder, "Schema", SchemaDocsGenerator.Generate(schema), "md");
Write(docsFolder, "XML Programs", XmlDocsGenerator.Generate(), "md");
Write(docsFolder, "Binary Programs", BinaryDocsGenerator.Generate(), "md");

// ImHex pattern.
const string toolsFolder = projPath + "../Tools/";
Write(toolsFolder, "Binary ActionGraph Program", HexpatGenerator.Generate(schema), "hexpat");



// Recreate folder method
static void CreateFolder(string path)
{
    if (Directory.Exists(path))
        Directory.Delete(path, true);
    Directory.CreateDirectory(path);
}

// Write to file method.
static void Write(string folder, string name, string code, string extension = "cs")
{
    if (!Directory.Exists(folder))
        Directory.CreateDirectory(folder);

    var file = File.CreateText(folder + name + "." + extension);
    file.Write(code);
    file.Close();
}