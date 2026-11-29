using System;
using System.Collections.Generic;
using Rusty.ActionGraph.Serialization;

namespace Rusty.ActionGraph.CodeGen;

/// <summary>
/// A utility that takes a file codec and converts it into an instruction program.
/// </summary>
internal static class CodeGenerator
{
    /* Public methods. */
    /// <summary>
    /// Convert a file codec into an instruction program.
    /// </summary>
    public static InstructionProgram Generate(FileElement file)
    {
        // Create units for nodes.
        Dictionary<string, Unit> units = new();
        for (int i = 0; i < file.ChildCount; i++)
        {
            Element child = file.GetChild(i);
            if (child is StartPointElement start)
                units.Add(child.ID, new StartUnit(start.ID));
            else if (child is NodeElement node)
                units.Add(child.ID, new NodeUnit(file, node));
        }

        // Connect units according to graph edges.
        for (int i = 0; i < file.ChildCount; i++)
        {
            Element child = file.GetChild(i);
            if (child is EdgeElement edge)
            {
                Unit from = units[edge.From];
                uint fromPort = edge.FromPort;
                Unit to = units[edge.To];
                uint toPort = edge.ToPort;

                if (to is StartUnit)
                    throw FormatError(edge, "Cannot connect edge to element without input ports.");

                if (from is StartUnit start)
                    start.ConnectTo(to);
                else if (from is NodeUnit node)
                    node.ConnectTo(fromPort, to);
            }
        }

        // Find start units.
        List<SCC> sccs = Tarjan.GetSCCs(units.Values);
        List<Unit> starts = new();
        foreach (SCC scc in sccs)
        {
            if (scc.IsStartComponent())
                starts.Add(scc.GetRepresentativeUnit());
        }

        // Determine execution order, insert gotos and insert ends.
        HashSet<Unit> visited = new();
        List<Unit> executionOrder = new();
        HashSet<Unit> jumpTargets = new();
        foreach (Unit unit in starts)
        {
            Linearize(unit, visited, executionOrder, jumpTargets);
        }

        // Generate a label for each jump target.
        Dictionary<Unit, string> labels = new();
        int nextLabel = 0;

        foreach (Unit target in jumpTargets)
        {
            labels[target] = "L_" + nextLabel;
            nextLabel++;
        }

        // Compile to instructions.
        List<Instruction> instructions = new();
        List<Instruction> unitInstructions = new();
        string startName = null;
        foreach (Unit unit in executionOrder)
        {
            // Compile this unit's instructions.
            unitInstructions.Clear();
            switch (unit)
            {
                case EndUnit:
                    unitInstructions.Add(new EndInstruction());
                    break;
                case GotoUnit gto:
                    unitInstructions.Add(new GotoInstruction(labels[gto.To]));
                    break;
                case StartUnit start:
                    startName = start.Name;
                    continue;
                case NodeUnit node:
                    CompileNode(node, file, unitInstructions, labels);
                    break;
            }

            // Add label if necessary.
            if (labels.ContainsKey(unit) && unitInstructions.Count > 0)
                unitInstructions[0].Label = labels[unit];

            // Add start name if necessary.
            if (startName != null)
            {
                unitInstructions[0].Start = startName;
                startName = null;
            }

            // Add unit's instructions to compiled program.
            instructions.AddRange(unitInstructions);
        }

        // Compile metadata & instruction set.
        Metadata metadata = CompileMetadata(file);
        InstructionSet instructionSet = CompileInstructionSet(file);

        // Create program.
        return new(metadata, instructionSet, new(instructions));
    }

    /* Private methods. */
    /// <summary>
    /// Recursively linearize a subgraph: determine the execution order, insert gotos & ends, and find jump targets.
    /// </summary>
    private static void Linearize(Unit unit, HashSet<Unit> visited, List<Unit> executionOrder, HashSet<Unit> jumpTargets)
    {
        // Register unit as visited.
        if (!visited.Add(unit))
            return;

        // Add unit to execution order.
        executionOrder.Add(unit);

        switch (unit)
        {
            case EndUnit:
            case GotoUnit:
                break;

            case StartUnit start:
                // Insert end if necessary.
                if (start.To == null)
                    start.ConnectTo(new EndUnit());

                // Insert goto if necessary.
                else if (visited.Contains(start.To))
                {
                    // Register as jump target.
                    jumpTargets.Add(start.To);

                    // Insert goto.
                    GotoUnit gto = new();
                    gto.ConnectTo(start.To);
                    start.ConnectTo(gto);
                }

                // Continue with output unit.
                Linearize(start.To, visited, executionOrder, jumpTargets);

                break;

            case NodeUnit node:
                for (uint i = 0; i < node.To.Length; i++)
                {
                    // Insert end if necessary.
                    if (node.To[i] == null)
                        node.ConnectTo(i, new EndUnit());

                    // Insert goto if necessary.
                    else if (visited.Contains(node.To[i]))
                    {
                        // Register as jump target.
                        jumpTargets.Add(node.To[i]);

                        // Insert goto.
                        GotoUnit gto = new();
                        gto.ConnectTo(node.To[i]);
                        node.ConnectTo(i, gto);
                    }

                    // Continue with output unit.
                    Linearize(node.To[i], visited, executionOrder, jumpTargets);

                    // Register as jump target if parameter output.
                    if (i > 0 || (i == 0 && node.OutputData.HideDefaultOutput))
                        jumpTargets.Add(node.To[i]);
                }
                break;

            default:
                throw new InvalidOperationException($"Invalid unit: {unit}.");
        }
    }

    /// <summary>
    /// Compile metadata.
    /// </summary>
    private static Metadata CompileMetadata(FileElement file)
    {
        Metadata metadata = new();
        if (file == null)
            return metadata;

        for (int i = 0; i < file.ChildCount; i++)
        {
            if (file.GetChild(i) is MetadataElement data)
                metadata.AddValue(data.ID, data.Value);
        }
        return metadata;
    }

    /// <summary>
    /// Compile an instruction set.
    /// </summary>
    private static InstructionSet CompileInstructionSet(FileElement file)
    {
        if (file == null)
            return new();

        // Read instructions.
        List<InstructionDefinition> definitions = new();
        for (int i = 0; i < file.ChildCount; i++)
        {
            if (file.GetChild(i) is InstructionDefinitionElement definition)
                definitions.Add(CompileInstructionDefinition(definition));
        }

        // Create instruction set.
        return new(definitions);
    }

    /// <summary>
    /// Compile an instruction definition.
    /// </summary>
    private static InstructionDefinition CompileInstructionDefinition(InstructionDefinitionElement idef)
    {
        // Read parameters.
        List<string> parameters = new();
        for (int i = 0; i < idef.ChildCount; i++)
        {
            if (idef.GetChild(i) is ParameterDefinitionElement pdef)
                parameters.Add(pdef.ID);
        }

        // Create definition.
        return new(idef.ID, parameters.ToArray(), idef.ExecutionHandler);
    }

    /// <summary>
    /// Compile a unit's instructions.
    /// </summary>
    private static void CompileNode(NodeUnit unit, FileElement file, List<Instruction> instructions,
        Dictionary<Unit, string> labels)
    {
        // Find node definition.
        NodeElement node = unit.Element;
        var ndef = file.Find<NodeDefinitionElement>(node.Definition);
        if (ndef == null)
            throw MissingDefinitionError(node, node.Definition, file);

        // Compile contents.
        for (int i = 0; i < node.ChildCount; i++)
        {
            if (node.GetChild(i) is InspectorElement inspector)
                CompileInspector(unit, ndef, node, inspector, instructions, labels);
        }

        // Ensure a dummy instruction if the node compiled to no instructions.
        if (instructions.Count == 0)
            instructions.Add(new DummyInstruction());
    }

    /// <summary>
    /// Compile an inspector's instructions.
    /// </summary>
    private static void CompileInspector(NodeUnit node, Element parentDefinition, Element parent, InspectorElement current,
        List<Instruction> instructions, Dictionary<Unit, string> labels)
    {
        // Find inspector definition.
        var currentDefinition = parentDefinition.Find<InspectorDefinitionElement>(current.Definition);
        if (currentDefinition == null)
            throw MissingDefinitionError(current, current.Definition, parentDefinition);

        switch (currentDefinition, current)
        {
            case (FormDefinitionElement fdef, FormElement form):
                CompileForm(node, fdef, form, instructions, labels);
                break;
            case (OptionDefinitionElement odef, OptionElement option):
                CompileOption(node, odef, option, instructions, labels);
                break;
            case (ChoiceDefinitionElement cdef, ChoiceElement choice):
                CompileChoice(node, cdef, choice, instructions, labels);
                break;
            case (TupleDefinitionElement tdef, TupleElement tuple):
                CompileTuple(node, tdef, tuple, instructions, labels);
                break;
            case (ListDefinitionElement ldef, ListElement list):
                CompileList(node, ldef, list, instructions, labels);
                break;
            default:
                throw FormatError(current, currentDefinition, "invalid inspector / inspector definition pair.");
        }
    }

    /// <summary>
    /// Compile an option.
    /// </summary>
    private static void CompileOption(NodeUnit node, OptionDefinitionElement definition, OptionElement option,
        List<Instruction> instructions, Dictionary<Unit, string> labels)
    {
        InspectorElement child = option.Find<InspectorElement>();
        if (!option.Enabled && option.ChildCount > 0)
            throw FormatError(option, $"option is disabled and may not have any children (it has {option.ChildCount}).");

        if (option.Enabled)
        {
            if (option.ChildCount == 0)
                throw FormatError(option, "option is enabled but has no child inspector.");
            else if (option.ChildCount > 1)
                throw FormatError(option, $"option is enabled but has too many children ({option.ChildCount}).");
            CompileInspector(node, definition, option, child, instructions, labels);
        }
    }

    /// <summary>
    /// Compile a choice.
    /// </summary>
    private static void CompileChoice(NodeUnit node, ChoiceDefinitionElement definition, ChoiceElement choice,
        List<Instruction> instructions, Dictionary<Unit, string> labels)
    {
        InspectorElement child = choice.Find<InspectorElement>(choice.Selected);
        if (child == null)
            throw FormatError(choice, $"cannot find selected inspector '{choice.Selected}'");
        CompileInspector(node, definition, choice, child, instructions, labels);
    }

    /// <summary>
    /// Compile a tuple.
    /// </summary>
    private static void CompileTuple(NodeUnit node, TupleDefinitionElement definition, TupleElement tuple,
        List<Instruction> instructions, Dictionary<Unit, string> labels)
    {
        if (definition.ChildCount != tuple.ChildCount)
            throw ChildCountError(tuple, definition);

        for (int i = 0; i < tuple.ChildCount; i++)
        {
            if (tuple.GetChild(i) is InspectorElement child)
                CompileInspector(node, definition, tuple, child, instructions, labels);
        }
    }

    /// <summary>
    /// Compile a list.
    /// </summary>
    private static void CompileList(NodeUnit node, ListDefinitionElement definition, ListElement list,
        List<Instruction> instructions, Dictionary<Unit, string> labels)
    {
        for (int i = 0; i < list.ChildCount; i++)
        {
            if (list.GetChild(i) is InspectorElement child)
                CompileInspector(node, definition, list, child, instructions, labels);
        }
    }

    /// <summary>
    /// Compile a form.
    /// </summary>
    private static void CompileForm(NodeUnit node, FormDefinitionElement definition, FormElement form,
        List<Instruction> instructions, Dictionary<Unit, string> labels)
    {
        if (definition.ChildCount != form.ChildCount)
            throw ChildCountError(form, definition);

        // Compile arguments.
        List<InstructionArgument> arguments = new();
        for (int i = 0; i < form.ChildCount; i++)
        {
            CompileArgument(node, definition, form, form.GetChild(i) as ArgumentElement, arguments, labels);
        }

        // Create instruction.
        GenericInstruction instruction = new(definition.Instruction, arguments.ToArray());
        instructions.Add(instruction);
    }

    /// <summary>
    /// Compile a form argument.
    /// </summary>
    private static void CompileArgument(NodeUnit node, Element parentDefinition, Element parent, ArgumentElement current,
        List<InstructionArgument> arguments, Dictionary<Unit, string> labels)
    {
        // Find inspector definition.
        var currentDefinition = parentDefinition.Find<ArgumentDefinitionElement>(current.Definition);
        if (currentDefinition == null)
            throw MissingDefinitionError(current, current.Definition, parentDefinition);

        // Compile argument.
        // TODO: arguments are written positionally, rather than resolving index using the instruction definition + parameter id.
        switch (currentDefinition, current)
        {
            case (FieldDefinitionElement fdef, FieldElement field):
                CompileField(fdef, field, arguments);
                break;
            case (PortDefinitionElement pdef, PortElement port):
                CompilePort(node, pdef, port, arguments, labels);
                break;
            default:
                throw FormatError(current, currentDefinition, "invalid argument / argument definition pair.");
        }
    }

    /// <summary>
    /// Compile a field.
    /// </summary>
    private static void CompileField(FieldDefinitionElement definition, FieldElement field, List<InstructionArgument> arguments)
    {
        // Get unlocalized value.
        string unlocalized = field.Value;

        // Find localized values.
        Dictionary<string, string> localized = new();
        for (int j = 0; j < field.ChildCount; j++)
        {
            if (field.GetChild(j) is LocalizedValueElement loc)
                localized.Add(loc.Language, loc.Value);
        }

        // Add argument.
        InstructionArgument argument = new(unlocalized, localized);
        arguments.Add(argument);
    }

    /// <summary>
    /// Compile a port.
    /// </summary>
    private static void CompilePort(NodeUnit node, PortDefinitionElement definition, PortElement port, List<InstructionArgument> arguments,
        Dictionary<Unit, string> labels)
    {
        // Find parameter target unit.
        uint index = node.OutputData.HideDefaultOutput ? port.Index : (port.Index + 1);
        Unit to = node.To[index];

        // Get argument value.
        string value = labels[to];

        // Add argument.
        InstructionArgument argument = new(value);
        arguments.Add(argument);
    }


    // Error handling.

    /// <summary>
    /// Throw a format error.
    /// </summary>
    private static FormatException FormatError(Element at, string message)
        => new FormatException($"At {at.ElementName} '{at.ID}': {message}");

    /// <summary>
    /// Throw a format error.
    /// </summary>
    private static FormatException FormatError(Element at, Element definition, string message)
        => new FormatException($"At {at.ElementName} '{at.ID}', {definition.ElementName} '{definition.ID}': {message}");

    /// <summary>
    /// Throw a missing definition error.
    /// </summary>
    private static FormatException MissingDefinitionError(Element at, string definition, Element @in)
        => FormatError(at, $"cannot find definition '{definition}' in '{@in.ID}'.");

    /// <summary>
    /// Throw a child count error.
    /// </summary>
    private static FormatException ChildCountError(Element at, Element definition)
        => FormatError(at, definition, $"wrong number of children (requires {definition.ChildCount}, "
            + $"but it has {at.ChildCount}).");
}