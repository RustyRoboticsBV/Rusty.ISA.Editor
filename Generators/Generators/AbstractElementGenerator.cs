public sealed class AbstractElementGenerator : Generator
{
    public static string Generate(Schema schema, Abstract @abstract)
    {
        // Generate global attribute properties.
        bool needsGodot = false;
        CodeWriter shareds = new();
        shareds.Indent++;
        foreach (Attribute shared in @abstract.Attributes)
        {
            if (shared.ValueType == ValueType.Color)
                needsGodot = true;

            shareds.Line($"// <summary>");
            shareds.Line($"// {shared.Description}");
            shareds.Line($"// </summary>");
            if (schema.HasGlobalAttribute(shared))
                shareds.Line($"public override {Types.Get(shared.ValueType)} {Names.CamelCase(shared.Name)} {{ get; set; }}");
            else
                shareds.Line($"public abstract {Types.Get(shared.ValueType)} {Names.CamelCase(shared.Name)} {{ get; set; }}");
        }

        // Generate script.
        return $@"{Notice}{(needsGodot ? "\n\nusing Godot;" : "")}

namespace Rusty.ActionGraph.Serialization;

/// <summary>
///  {@abstract.Description}
/// </summary>
internal abstract class {Names.ClassName(@abstract.Name)} : Element
{{
{shareds}
}}";
    }
}