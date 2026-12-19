public sealed class XmlParserGenerator : Generator
{
    public static string Generate(Schema schema)
    {
        string fileSnake = schema.Sealeds[0].Name;
        string fileElement = Names.ClassName(fileSnake);


        CodeWriter instantiateCases = new();
        instantiateCases.Indent = 2;
        for (int i = 0; i < schema.Sealeds.Count; i++)
        {
            Sealed @sealed = schema.Sealeds[i];
            string className = Names.ClassName(@sealed.Name);
            instantiateCases.Line($"\"{@sealed.Name}\" => new {className}(),");
        }

        return @$"{Notice}

using Godot;
using System;
using System.Xml;

namespace Rusty.ActionGraph.Serialization;

/// <summary>
/// A utility for parsing strings of XML as {fileElement} objects.
/// </summary>
internal static class XmlParser
{{
    /* Public methods. */
    /// <summary>
    /// Parse a string of XML as a {fileElement}.
    /// </summary>
    public static {fileElement} Parse(string xml)
    {{
        // Load XML.
        XmlDocument doc = new XmlDocument();
        doc.LoadXml(xml);
        
        // Parse DOM.
        foreach (XmlNode node in doc)
        {{
            if (node is XmlElement element)
            {{
                Element codec = ParseXml(element);
                if (codec is {fileElement} {fileSnake})
                    return {fileSnake};
                else
                    throw new InvalidCastException(""XML files must have a <{fileSnake}> root element."");
            }}
        }}
        throw new FormatException(""Empty XML file!"");
    }}
    
    /* Private methods. */
    private static Element ParseXml(XmlElement xml)
    {{
        Element element = Instantiate(xml.Name);
        
        foreach (XmlNode child in xml.ChildNodes)
        {{
            if (child is XmlElement childElement)
                element.AddChild(ParseXml(childElement));
        }}
        
        foreach (XmlAttribute attribute in xml.Attributes)
        {{
            int attributeIndex = element.IndexOfAttribute(attribute.Name);
            Type attributeType = element.TypeOfAttribute(attributeIndex);
            
            if (attributeType == typeof(bool))
                element.SetAttribute(attributeIndex, bool.Parse(attribute.Value));
            else if (attributeType == typeof(uint))
                element.SetAttribute(attributeIndex, uint.Parse(attribute.Value));
            else if (attributeType == typeof(int))
                element.SetAttribute(attributeIndex, int.Parse(attribute.Value));
            else if (attributeType == typeof(double))
                element.SetAttribute(attributeIndex, double.Parse(attribute.Value));
            else if (attributeType == typeof(string))
                element.SetAttribute(attributeIndex, attribute.Value);
            else if (attributeType == typeof(Color))
                element.SetAttribute(attributeIndex, Color.FromHtml(attribute.Value));
            else
                throw new InvalidOperationException($""Invalid attribute type '{{attributeType.Name}}'."");
        }}
        
        return element;
    }}
    
    private static Element Instantiate(string name) => name switch
    {{
{instantiateCases}
        _ => throw new ArgumentException($""Unknown element '{{name}}'."", nameof(name))
    }};
}}";
    }
}