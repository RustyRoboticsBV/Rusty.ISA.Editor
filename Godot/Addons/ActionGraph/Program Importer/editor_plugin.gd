################################################################################
## WARNING:                                                                   ##
## This is a generated file. It should not be edited directly.                ##
## See the Generators/ directory to view the source generation module.        ##
################################################################################

@tool
extends EditorPlugin;

var import_plugin;

func _enter_tree():
    import_plugin = preload("import_plugin.gd").new();
    add_import_plugin(import_plugin);

func _exit_tree():
    remove_import_plugin(import_plugin);
    import_plugin = null;

