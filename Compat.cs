using System;
using System.Reflection;
using System.IO;
using HarmonyLib;

// Loaded only by the local Capture One launcher. No application files are patched on disk.
public class StartupHook
{
    const string Shell = "P1.C1.FileSystem.ShellWrappers.";
    const string Computer = "::{20D04FE0-3AEA-1069-A2D8-08002B30309D}";

    public static void Initialize()
    {
        if (Assembly.GetEntryAssembly()?.GetName().Name != "CaptureOne") return;
        Assembly.LoadFrom(@"C:\0Harmony.dll");
        Install();
    }

    static void Install()
    {
        var fs = Assembly.Load("P1.C1.FileSystem");
        var monitor = Assembly.Load("P1.C1.Framework").GetType("P1.C1.Framework.Windows.MonitorHelper");
        var harmony = new Harmony("local.wine.captureone22");
        harmony.Patch(AccessTools.Method(fs.GetType(Shell + "ShellDirectory"), "GetItemByName"),
            postfix: new HarmonyMethod(typeof(StartupHook), nameof(ResolveComputer)));
        var notifications = Assembly.GetEntryAssembly().GetType("P1.C1.ToastNotificationFactory");
        harmony.Patch(AccessTools.Method(notifications, "CreateAndShowToastNotification"),
            prefix: new HarmonyMethod(typeof(StartupHook), nameof(SkipWindowsToast)));
        harmony.Patch(AccessTools.Method(monitor, "GetDefaultColorProfile"),
            postfix: new HarmonyMethod(typeof(StartupHook), nameof(DefaultProfile)));
    }

    // Wine lacks the WinRT toast service. Returning failure causes a modal dialog
    // every 250 ms after export. Treat the toast as consumed, leaving Activities intact.
    static bool SkipWindowsToast(ref bool __result)
    {
        __result = true;
        return false;
    }

    // Wine can return a null relative lookup for the virtual This PC folder.
    static void ResolveComputer(ref object __result, string name, ref bool isFolder)
    {
        if (__result != null || !string.Equals(name, Computer, StringComparison.OrdinalIgnoreCase)) return;
        var fs = Assembly.Load("P1.C1.FileSystem");
        var item = fs.GetType(Shell + "ShellItemUnknown");
        var parse = fs.GetType(Shell + "NativeMethods.Shell32Dll").GetMethod("SHParseDisplayName", new[] { typeof(string) });
        var pidl = parse.Invoke(null, new object[] { Computer });
        if (pidl == null) return;
        __result = Activator.CreateInstance(item, new object[] { pidl });
        isFolder = true;
        if (!string.IsNullOrEmpty((string)item.GetProperty("ParsingName").GetValue(__result))) return;
        var shellItem = item.BaseType;
        AccessTools.Field(shellItem, "m_parsingName").SetValue(__result, Computer);
        AccessTools.Field(shellItem, "m_displayName").SetValue(__result, "This PC");
        var field = AccessTools.Field(shellItem, "m_parsingPath");
        field.SetValue(__result, Activator.CreateInstance(field.FieldType, new object[] { Computer }));
    }

    // Preserve an existing profile. Use Capture One's bundled sRGB only as fallback.
    static void DefaultProfile(ref string __result)
    {
        if (!File.Exists(__result))
            __result = Path.Combine(AppContext.BaseDirectory, @"Color Profiles\Common\sRGB Color Space Profile.icm");
    }
}
