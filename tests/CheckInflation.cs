// Only loaded by tests/run.sh in a temporary copy of the game.
using System;
using System.Collections;
using System.IO;
using BepInEx;
using HarmonyLib;
using UnityEngine;

[BepInPlugin("local.balloonpump.checkinflation", "Check Inflation", "1.0.0")]
public sealed class CheckInflation : BaseUnityPlugin
{
    BalloonSimulator sim;

    IEnumerator Start()
    {
        Application.runInBackground = true;
        var loading = AccessTools.PropertyGetter(typeof(BalloonSimulator), "IsLoading");
        while (!(sim = FindAnyObjectByType<BalloonSimulator>()) || (bool)loading.Invoke(sim, null))
            yield return null;

        try {
            var types = (BalloonDefinition[])AccessTools.Field(typeof(BalloonSimulator), "balloonTypes").GetValue(sim);
            // Scaling a stroke scales its gas linearly once the native pump
            // reaches its maximum rate. Confirm this for every loaded type.
            foreach (var type in types)
                if (type.volumeGrowthPerStroke * type.maximumVolume + type.minimumPumpVolume < type.maximumPumpVolumePerStroke)
                    throw new Exception("Pump still accelerating at 100%: " + type.name);

            var body = (BalloonBodyPhysics)AccessTools.Field(typeof(BalloonSimulator), "balloonPhysics").GetValue(sim);
            CheckPump(body);
            var select = AccessTools.Method(typeof(BalloonSimulator), "SelectBalloonType");
            foreach (string name in new[] {"Necked Heart", "Pip"}) {
                int index = Array.FindIndex(types, d => d.name == name);
                if (index < 0) continue;
                select.Invoke(sim, new object[] {index});
                select.Invoke(sim, new object[] {index});
                if (body.Definition != types[index]) throw new Exception("Failed to select " + name);
                CheckPump(body);
            }
            File.WriteAllText("result.txt", $"PASS: checked rates for {types.Length} definitions and tested pump delivery.\n");
            Application.Quit(0);
        } catch (Exception e) {
            File.WriteAllText("result.txt", "FAIL: " + e + "\n");
            Application.Quit(1);
        }
    }

    static void Near(float actual, float expected, string label)
    {
        if (!Mathf.Approximately(actual, expected))
            throw new Exception($"{label}: expected {expected:R}, got {actual:R}");
    }

    void CheckPump(BalloonBodyPhysics body)
    {
        var gas = AccessTools.Field(typeof(BalloonBodyPhysics), "requestedVolume");
        var helium = AccessTools.Field(typeof(BalloonBodyPhysics), "heliumVolume");
        var inject = AccessTools.Method(typeof(BalloonSimulator), "InjectAir");
        float empty = (float)AccessTools.Field(typeof(BalloonBodyPhysics), "restVolume").GetValue(body);
        float full = body.Definition.maximumVolume;
        float rate = body.Definition.maximumPumpVolumePerStroke;

        gas.SetValue(body, full);
        body.Pump(1f, false);
        Near((float)gas.GetValue(body), full, "Ordinary balloon cap");
        body.Enchant();
        foreach (float fill in new[] {.99f, 1f, 1.01f, 1.5f, 2f, 5f, 10f}) {
            float start = empty + (full - empty) * fill;
            gas.SetValue(body, start);
            helium.SetValue(body, 0f);
            inject.Invoke(sim, new object[] {1f, false});
            float after = start + rate * Mathf.Max(1f, fill);
            Near((float)gas.GetValue(body), after, $"Air at {fill:P0}");
            Near((float)helium.GetValue(body), 0f, "Air added helium");

            // The next, fractional stroke must use the new level immediately.
            inject.Invoke(sim, new object[] {.25f, true});
            float next = after + .25f * rate * Mathf.Max(1f, (after - empty) / (full - empty));
            Near((float)gas.GetValue(body), next, $"Fractional stroke after {fill:P0}");
            Near((float)helium.GetValue(body), next - after, "Helium accounting");
        }
        body.Deflate(4f);
        float reduced = (float)gas.GetValue(body);
        if (reduced >= full) throw new Exception("Expected to deflate below 100%");
        body.Pump(1f, false);
        Near((float)gas.GetValue(body), reduced + rate, "Rate after deflation");
        body.ResetBalloon();
        if (body.IsEnchanted || body.Fill >= 1f) throw new Exception("Reset kept the overfill");
        Logger.LogInfo($"{body.Definition.name}: checked 99–1000%, air, helium, deflation and reset.");
    }
}
