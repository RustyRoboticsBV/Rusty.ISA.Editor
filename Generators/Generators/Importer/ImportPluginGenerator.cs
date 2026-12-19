public sealed class ImportPluginGenerator : Generator
{
    public static string Generate()
    {
        return @$"{Notice.Replace("//", "##")}

@tool
extends EditorImportPlugin;

func _can_import_threaded() -> bool:
	return true;

func _get_format_version() -> int:
	return 0;

func _get_import_options(_path, _preset_index):
	return [];

func _get_import_order():
	return 0;

func _get_importer_name():
	return ""rusty_robotics_bv.action_graph.program_importer"";

func _get_option_visibility(_path, _option_name, _options):
	return true;

func _get_preset_count():
	return 0;

func _get_preset_name(_preset_index):
	return """";
	
func _get_priority() -> float:
	return 1.0;

func _get_recognized_extensions():
	return [""{ImporterGenerator.xml}"", ""{ImporterGenerator.bin}""];

func _get_save_extension():
	return ""res"";

func _get_visible_name():
	return ""ActionGraph Program Importer"";

func _get_resource_type():
	return ""Resource"";

func _import(source_file, save_path, _options, _r_platform_variants, _r_gen_files):
	var resource : Resource = InstructionProgramImporter.Import(source_file);
	var error = ResourceSaver.save(resource, ""%s.res"" % save_path);
	return error;
";
    }
}
