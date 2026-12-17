using System.Reflection;
using System.Reflection.Emit;
using BepInEx;
using BepInEx.Logging;
using BepInEx.NET.Common;
using BepInExResoniteShim;
using Elements.Core;
using FrooxEngine;
using HarmonyLib;

namespace ParentalIssues;

[ResonitePlugin(PluginMetadata.GUID, PluginMetadata.NAME, PluginMetadata.VERSION, PluginMetadata.AUTHORS, PluginMetadata.REPOSITORY_URL)]
[BepInDependency(BepInExResoniteShim.PluginMetadata.GUID, BepInDependency.DependencyFlags.HardDependency)]
public class Plugin : BasePlugin
{
#nullable disable
    internal static new ManualLogSource Log;
#nullable enable

    public override void Load()
    {
        Log = base.Log;
        HarmonyInstance.PatchAll();
    }
    
    [HarmonyPatch]
    class ParentalIssuesPatch
    {
        static IEnumerable<MethodBase> TargetMethods()
        {
            var func = AccessTools.Method(typeof(SceneInspector), "OnInsertParentPressed");
            yield return func; 
            func = AccessTools.Method(typeof(SceneInspector), "OnAddChildPressed");
            yield return func;
            func = AccessTools.Method(typeof(SlotPositioning), nameof(SlotPositioning.CreatePivotAtCenter),
                new Type[] {
                    typeof(Slot),
                    typeof(BoundingBox).MakeByRefType(),
                    typeof(bool)
                });
            yield return func;
            func = AccessTools.Method(typeof(ProtoFlux.Runtimes.Execution.Nodes.FrooxEngine.Slots.CreateSlot), "Do");
            yield return func;
        }
        public static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> codes)
        {
            foreach (var code in codes)
            {
                if(code.operand is string s && s.StartsWith(" - "))
                {
                    yield return new CodeInstruction(OpCodes.Call, typeof(Plugin).GetMethod(nameof(ProcessString)));
                    code.operand = s.Remove(0, 2);
                }
                yield return code;
            }
        }
    }
    public static string ProcessString(string str)
    {
        if (str.ToLower().EndsWith("s"))
        {
            return str + "'";
        }
        return str + "'s";
    }
}
