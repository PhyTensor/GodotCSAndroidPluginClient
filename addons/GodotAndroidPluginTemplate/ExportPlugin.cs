#if TOOLS
using Godot;
using System;

[Tool]
public partial class ExportPlugin : EditorPlugin
{
    public AndroidExportPlugin plugin;

    public override void _EnterTree()
    {
        // Initialization of the plugin goes here.
        plugin = new AndroidExportPlugin();
        AddExportPlugin(plugin: plugin);
    }

    public override void _ExitTree()
    {
        // Clean-up of the plugin goes here.
        RemoveExportPlugin(plugin: plugin);
        plugin = null;
    }
}

[Tool]
public partial class AndroidExportPlugin : EditorExportPlugin
{
    string _pluginName = "GodotAndroidPluginTemplate";

    public override bool _SupportsPlatform(EditorExportPlatform platform) =>
        platform is EditorExportPlatformAndroid;

    public override string[] _GetAndroidLibraries(EditorExportPlatform platform, bool debug) =>
        debug ? new string[] { "GodotAndroidPluginTemplate/bin/app-debug.aar" } : new string[] { "GodotAndroidPluginTemplate/bin/app-debug.aar" };

    public override string[] _GetAndroidDependencies(EditorExportPlatform platform, bool debug) =>
        debug ? new string[] { } : new string[] { };

    public override string _GetName() =>
        _pluginName;
}
#endif
