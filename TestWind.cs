using System.Reflection;
using HarmonyLib;
using UnityEngine;

namespace SailDamage
{
    // Test keys F2 / F3 (F7 and F11 are taken by UnityExplorer, Realistic Skies and Terra Incognita): hold the wind for 5 minutes where the averaged pressure of the most loaded sail sits at
    // OverloadStart (borderline) or well above it (storm), with the game's own gusts on top, to watch the averaging,
    // the instant threshold and the bell at work (Кэп, 1.0.6). Another press replaces the running one; Shift turns it off.
    //
    // The game picks a new wind target every few minutes (Wind.SetNewWindTarget) and a gust of 0.67-1.33x that target
    // every few seconds (SetNewGustTarget). A postfix on SetNewWindTarget keeps the direction and sets our magnitude,
    // so gusts keep working; the base wind is left alone and the weather goes on from it once the test ends.
    public class TestWind : MonoBehaviour
    {
        private const float Duration = 300f;
        private const float BorderlineShare = 1f;
        private const float StormShare = 1.3f;

        private static readonly AccessTools.FieldRef<Wind, Vector3> WindTarget =
            AccessTools.FieldRefAccess<Wind, Vector3>("currentWindTarget");
        private static readonly MethodInfo NewWindTarget = AccessTools.Method(typeof(Wind), "SetNewWindTarget");
        private static readonly MethodInfo NewGustTarget = AccessTools.Method(typeof(Wind), "SetNewGustTarget");

        /// <summary>Wind magnitude the test holds, 0 when off.</summary>
        internal static float Magnitude;
        private static string mode;
        private static float until;
        private static float targetPressure;
        private GUIStyle style;

        private void Update()
        {
            if (Magnitude > 0f && Time.unscaledTime >= until)
                Stop("time is up");
            if (!Plugin.TestKeys.Value || !GameState.playing)
                return;
            bool shift = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
            if (Input.GetKeyDown(KeyCode.F2))
            {
                if (shift) Stop("Shift+F2");
                else Begin("borderline", BorderlineShare);
            }
            else if (Input.GetKeyDown(KeyCode.F3))
            {
                if (shift) Stop("Shift+F3");
                else Begin("storm", StormShare);
            }
        }

        private static void Begin(string name, float share)
        {
            if (Wind.instance == null)
                return;
            // Pressure per unit of wind now: the most loaded sail's averaged full-sail pressure over the wind. It depends
            // on course and boat speed, so a new press measures it again.
            float wind = Mathf.Max(1f, Wind.currentWind.magnitude);
            float most = MostLoaded(out _, out _);
            float ratio = most > 1f ? most / wind : 1f;
            targetPressure = Plugin.OverloadStart.Value * share;
            Magnitude = Mathf.Clamp(targetPressure / ratio, 1f, 80f);
            mode = name;
            until = Time.unscaledTime + Duration;
            Refresh();
            string text = $"Test wind: {name}, wind {Magnitude:F1} for {Duration / 60f:F0} min (aim: averaged P {targetPressure:F1}, " +
                          $"pressure per wind {ratio:F2})";
            Plugin.Log.LogInfo($"TESTWIND {text}");
            PressureLogger.Instance?.ShowMessage(text);
        }

        private static void Stop(string why)
        {
            if (Magnitude <= 0f)
                return;
            Magnitude = 0f;
            Refresh();
            Plugin.Log.LogInfo($"TESTWIND off ({why})");
            PressureLogger.Instance?.ShowMessage("Test wind: off, the weather takes over");
        }

        // Pick a new wind and gust target now instead of in a few minutes.
        private static void Refresh()
        {
            if (Wind.instance == null)
                return;
            NewWindTarget?.Invoke(Wind.instance, null);
            NewGustTarget?.Invoke(Wind.instance, null);
        }

        private static float MostLoaded(out float raw, out string sailName)
        {
            raw = 0f;
            sailName = "-";
            float max = 0f;
            DamageModel model = DamageModel.Instance;
            if (model == null || GameState.currentBoat == null)
                return 0f;
            foreach (Sail sail in DamageModel.BoatSails(GameState.currentBoat))
            {
                if (sail == null || sail.shipRigidbody == null)
                    continue;
                float avg = model.AveragePressure(sail);
                if (avg > max)
                {
                    max = avg;
                    raw = DamageModel.FullPressure(sail);
                    sailName = sail.sailName;
                }
            }
            return max;
        }

        // While the test runs: a line at the top left with what the damage model and the bell see.
        private void OnGUI()
        {
            if (Magnitude <= 0f || !GameState.playing)
                return;
            if (style == null)
                style = new GUIStyle(GUI.skin.label) { fontSize = 16, normal = { textColor = Color.white } };
            float avg = MostLoaded(out float raw, out string sailName);
            float start = Plugin.OverloadStart.Value;
            float instant = Plugin.OverloadInstant.Value * start;
            int left = Mathf.CeilToInt(until - Time.unscaledTime);
            string text = $"TEST WIND {mode} {left / 60}:{left % 60:00}   wind {Wind.currentWind.magnitude:F1} (target {Magnitude:F1})\n" +
                          $"{sailName}: full P avg {avg:F1} / raw {raw:F1}   start {start:F0}, instant {instant:F0}" +
                          (instant > 0f && raw > instant ? "  INSTANT" : "") +
                          $"   bell {(BellWarning.Storm ? "STORM" : "quiet")}";
            GUI.Label(new Rect(11, 11, 1200, 50), text, new GUIStyle(style) { normal = { textColor = Color.black } });
            GUI.Label(new Rect(10, 10, 1200, 50), text, style);
        }

        [HarmonyPatch(typeof(Wind), "SetNewWindTarget")]
        private static class WindTargetPatch
        {
            private static void Postfix(Wind __instance)
            {
                if (Magnitude <= 0f)
                    return;
                Vector3 target = WindTarget(__instance);
                Vector3 dir = target.sqrMagnitude > 0.01f ? target.normalized : Vector3.forward;
                WindTarget(__instance) = dir * Magnitude;
            }
        }
    }
}
