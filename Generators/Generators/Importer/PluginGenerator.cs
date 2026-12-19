public sealed class PluginGenerator : Generator
{
    public static string Generate()
    {
        return @$"{Notice.Replace("//", ";;")}

[plugin]

name=""ActionGraph Program Importer""
description=""Imports an ActionGraph program file (.{ImporterGenerator.xml} or .{ImporterGenerator.bin}) as an InstructionProgram resource.""
author=""Rusty Robotics B.V.""
version=""1.0""
script=""editor_plugin.gd""

";
    }
}
