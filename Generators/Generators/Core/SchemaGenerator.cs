public sealed class SchemaGenerator : Generator
{
    public static string Generate(Schema schema)
    {
        CodeWriter indexOfCases = new();
        indexOfCases.Indent = 2;
        for (int i = 0; i < schema.Sealeds.Count; i++)
        {
            Sealed @sealed = schema.Sealeds[i];
            string name = Names.ClassName(@sealed.Name);
            indexOfCases.Line($"\"{@sealed.Name}\" => {i},");
        }

        CodeWriter typeOfCases = new();
        typeOfCases.Indent = 2;
        for (int i = 0; i < schema.Sealeds.Count; i++)
        {
            Sealed @sealed = schema.Sealeds[i];
            string name = Names.ClassName(@sealed.Name);
            typeOfCases.Line($"{i} => (Element)Activator.CreateInstance(typeof({name})),");
        }

        return @$"{Notice}

using System;

namespace Rusty.ActionGraph.Serialization;

/// <summary>
/// The ActionGraph element types.
/// </summary>
internal static class Elements
{{
    /* Public constants. */
    public const int ELEMENT_COUNT = {schema.Sealeds.Count};
    
    /* Public methods. */
    /// <summary>
    /// Get the index of an element, using its name.
    /// </summary>
    public static int IndexOfElement(string name) => name switch
    {{
{indexOfCases}
        _ => throw new ArgumentException($""Unknown element '{{name}}'."", nameof(name))
    }};
    
    /// <summary>
    /// Instantiate an element of some type, using its index.
    /// </summary>
    public static Element Instantiate(int index) => index switch
    {{
{typeOfCases}
        _ => throw new ArgumentException($""Unknown element '{{index}}'."", nameof(index))
    }};
}}";
    }
}