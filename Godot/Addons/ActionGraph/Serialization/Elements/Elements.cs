////////////////////////////////////////////////////////////////////////////////
// WARNING:                                                                   //
// This is a generated file. It should not be edited directly.                //
// See the Generators/ directory to view the source generation module.        //
////////////////////////////////////////////////////////////////////////////////

using System;

namespace Rusty.ActionGraph.Serialization;

/// <summary>
/// The ActionGraph element types.
/// </summary>
internal static class Elements
{
    /* Public constants. */
    public const int ELEMENT_COUNT = 31;
    
    /* Public methods. */
    /// <summary>
    /// Get the index of an element, using its name.
    /// </summary>
    public static int IndexOfElement(string name) => name switch
    {
        "file" => 0,
        "language_definition" => 1,
        "metadata" => 2,
        "instruction_definition" => 3,
        "parameter_definition" => 4,
        "node_definition" => 5,
        "option_definition" => 6,
        "choice_definition" => 7,
        "tuple_definition" => 8,
        "list_definition" => 9,
        "form_definition" => 10,
        "field_definition" => 11,
        "port_definition" => 12,
        "subgraph_definition" => 13,
        "start_point" => 14,
        "node" => 15,
        "option" => 16,
        "choice" => 17,
        "tuple" => 18,
        "list" => 19,
        "form" => 20,
        "field" => 21,
        "localized_value" => 22,
        "port" => 23,
        "memo" => 24,
        "frame" => 25,
        "subgraph" => 26,
        "input" => 27,
        "output" => 28,
        "edge" => 29,
        "joint" => 30,
        _ => throw new ArgumentException($"Unknown element '{name}'.", nameof(name))
    };
    
    /// <summary>
    /// Instantiate an element of some type, using its index.
    /// </summary>
    public static Element Instantiate(int index) => index switch
    {
        0 => (Element)Activator.CreateInstance(typeof(FileElement)),
        1 => (Element)Activator.CreateInstance(typeof(LanguageDefinitionElement)),
        2 => (Element)Activator.CreateInstance(typeof(MetadataElement)),
        3 => (Element)Activator.CreateInstance(typeof(InstructionDefinitionElement)),
        4 => (Element)Activator.CreateInstance(typeof(ParameterDefinitionElement)),
        5 => (Element)Activator.CreateInstance(typeof(NodeDefinitionElement)),
        6 => (Element)Activator.CreateInstance(typeof(OptionDefinitionElement)),
        7 => (Element)Activator.CreateInstance(typeof(ChoiceDefinitionElement)),
        8 => (Element)Activator.CreateInstance(typeof(TupleDefinitionElement)),
        9 => (Element)Activator.CreateInstance(typeof(ListDefinitionElement)),
        10 => (Element)Activator.CreateInstance(typeof(FormDefinitionElement)),
        11 => (Element)Activator.CreateInstance(typeof(FieldDefinitionElement)),
        12 => (Element)Activator.CreateInstance(typeof(PortDefinitionElement)),
        13 => (Element)Activator.CreateInstance(typeof(SubgraphDefinitionElement)),
        14 => (Element)Activator.CreateInstance(typeof(StartPointElement)),
        15 => (Element)Activator.CreateInstance(typeof(NodeElement)),
        16 => (Element)Activator.CreateInstance(typeof(OptionElement)),
        17 => (Element)Activator.CreateInstance(typeof(ChoiceElement)),
        18 => (Element)Activator.CreateInstance(typeof(TupleElement)),
        19 => (Element)Activator.CreateInstance(typeof(ListElement)),
        20 => (Element)Activator.CreateInstance(typeof(FormElement)),
        21 => (Element)Activator.CreateInstance(typeof(FieldElement)),
        22 => (Element)Activator.CreateInstance(typeof(LocalizedValueElement)),
        23 => (Element)Activator.CreateInstance(typeof(PortElement)),
        24 => (Element)Activator.CreateInstance(typeof(MemoElement)),
        25 => (Element)Activator.CreateInstance(typeof(FrameElement)),
        26 => (Element)Activator.CreateInstance(typeof(SubgraphElement)),
        27 => (Element)Activator.CreateInstance(typeof(InputElement)),
        28 => (Element)Activator.CreateInstance(typeof(OutputElement)),
        29 => (Element)Activator.CreateInstance(typeof(EdgeElement)),
        30 => (Element)Activator.CreateInstance(typeof(JointElement)),
        _ => throw new ArgumentException($"Unknown element '{index}'.", nameof(index))
    };
}