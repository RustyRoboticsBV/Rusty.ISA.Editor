////////////////////////////////////////////////////////////////////////////////
// WARNING:                                                                   //
// This is a generated file. It should not be edited directly.                //
// See the Generators/ directory to view the source generation module.        //
////////////////////////////////////////////////////////////////////////////////

using Godot;
using System;
using System.Xml;

namespace Rusty.ActionGraph.Serialization;

/// <summary>
/// A utility for parsing strings of XML as FileElement objects.
/// </summary>
internal static class XmlParser
{
    /* Public methods. */
    /// <summary>
    /// Parse a string of XML as a FileElement.
    /// </summary>
    public static FileElement Parse(string xml)
    {
        // Load XML.
        XmlDocument doc = new XmlDocument();
        doc.LoadXml(xml);
        
        // Parse DOM.
        foreach (XmlNode node in doc)
        {
            if (node is XmlElement element)
            {
                Element codec = ParseXml(element);
                if (codec is FileElement file)
                    return file;
                else
                    throw new InvalidCastException("XML files must have a <file> root element.");
            }
        }
        throw new FormatException("Empty XML file!");
    }
    
    /* Private methods. */
    private static Element ParseXml(XmlElement xml)
    {
        Element element = Instantiate(xml.Name);
        
        foreach (XmlNode child in xml.ChildNodes)
        {
            if (child is XmlElement childElement)
                element.AddChild(ParseXml(childElement));
        }
        
        foreach (XmlAttribute attribute in xml.Attributes)
        {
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
                throw new InvalidOperationException($"Invalid attribute type '{attributeType.Name}'.");
        }
        
        return element;
    }
    
    private static Element Instantiate(string name) => name switch
    {
        "file" => new FileElement(),
        "language_definition" => new LanguageDefinitionElement(),
        "metadata" => new MetadataElement(),
        "instruction_definition" => new InstructionDefinitionElement(),
        "parameter_definition" => new ParameterDefinitionElement(),
        "node_definition" => new NodeDefinitionElement(),
        "option_definition" => new OptionDefinitionElement(),
        "choice_definition" => new ChoiceDefinitionElement(),
        "tuple_definition" => new TupleDefinitionElement(),
        "list_definition" => new ListDefinitionElement(),
        "form_definition" => new FormDefinitionElement(),
        "field_definition" => new FieldDefinitionElement(),
        "port_definition" => new PortDefinitionElement(),
        "subgraph_definition" => new SubgraphDefinitionElement(),
        "start_point" => new StartPointElement(),
        "node" => new NodeElement(),
        "option" => new OptionElement(),
        "choice" => new ChoiceElement(),
        "tuple" => new TupleElement(),
        "list" => new ListElement(),
        "form" => new FormElement(),
        "field" => new FieldElement(),
        "localized_value" => new LocalizedValueElement(),
        "port" => new PortElement(),
        "memo" => new MemoElement(),
        "frame" => new FrameElement(),
        "subgraph" => new SubgraphElement(),
        "input" => new InputElement(),
        "output" => new OutputElement(),
        "edge" => new EdgeElement(),
        "joint" => new JointElement(),
        _ => throw new ArgumentException($"Unknown element '{name}'.", nameof(name))
    };
}