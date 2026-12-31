using BepInEx;
using HarmonyLib;

[assembly: System.Reflection.AssemblyDescription("Pumps more gas per stroke as an enchanted balloon grows past 100% fill.")]
[assembly: System.Reflection.AssemblyMetadata("TestedGameVersion", "1.03")]

[BepInPlugin(Id, "Proportional Inflation", "1.0.1")]
public sealed class ProportionalInflation : BaseUnityPlugin
{
    const string Id = "local.balloonpump.proportionalinflation";

    void Awake()
    {
        new Harmony(Id).Patch(
            AccessTools.Method(typeof(BalloonBodyPhysics), nameof(BalloonBodyPhysics.Pump)),
            prefix: new HarmonyMethod(typeof(ProportionalInflation), nameof(ScaleStroke)));
    }

    static void ScaleStroke(BalloonBodyPhysics __instance, ref float strokeFraction,
                            float ___requestedVolume, float ___restVolume)
    {
        if (!__instance.IsEnchanted || strokeFraction <= 0f) return;

        float maximum = __instance.Definition.maximumVolume;
        if (___requestedVolume <= maximum || maximum <= ___restVolume) return;

        // The game's Fill clamps at 1. Use the same empty and full volumes
        // without the clamp: base + proportional extra = base * uncapped fill.
        // Pump still accounts for the balloon's own rate and helium mixture.
        strokeFraction *= (___requestedVolume - ___restVolume) / (maximum - ___restVolume);
    }
}
