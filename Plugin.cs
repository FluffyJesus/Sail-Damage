using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;

namespace SailDamage
{
    [BepInPlugin(Guid, Name, Version)]
    public class Plugin : BaseUnityPlugin
    {
        public const string Guid = "kap.saildamage";
        public const string Name = "Sail Damage";
        public const string Version = "1.0.6";

        internal static ManualLogSource Log;
        internal static ConfigEntry<float> OverloadStart;
        internal static ConfigEntry<float> OverloadFull;
        internal static ConfigEntry<float> OverloadRate;
        internal static ConfigEntry<float> OverloadRateCap;
        internal static ConfigEntry<float> OverloadSmoothing;
        internal static ConfigEntry<float> OverloadInstant;
        internal static ConfigEntry<float> BellHysteresis;
        internal static ConfigEntry<bool> SleepDamage;
        internal static ConfigEntry<float> SwingSafe;
        internal static ConfigEntry<float> SwingFull;
        internal static ConfigEntry<float> SwingMaxDamage;
        internal static ConfigEntry<float> StaysailSwingDamage;
        internal static ConfigEntry<float> ForeAftSwingDamage;
        internal static ConfigEntry<float> ThrustLoss;
        internal static ConfigEntry<bool> ShowHoles;
        internal static ConfigEntry<bool> TestKeys;
        internal static ConfigEntry<bool> VerboseLog;

        /// <summary>Damage, drawing, mending and saving details: only with Debug / VerboseLog on.</summary>
        internal static void Debug(string text)
        {
            if (VerboseLog != null && VerboseLog.Value) Log.LogInfo(text);
        }
        internal static ConfigEntry<bool> TearOff;
        internal static ConfigEntry<float> JunkMinHealth;
        internal static ConfigEntry<bool> StormBell;
        internal static ConfigEntry<float> BellVolume;
        internal static ConfigEntry<float> BellMinInterval;
        internal static ConfigEntry<float> BellMaxInterval;
        internal static ConfigEntry<bool> OverloadMessages;
        internal static ConfigEntry<float> ShipyardRepairShare;
        internal static ConfigEntry<int> SailclothPrefabIndex;
        internal static ConfigEntry<int> SailclothPrice;
        internal static ConfigEntry<float> SailclothArea;
        internal static ConfigEntry<float> MendRate;

        private void Awake()
        {
            Log = Logger;
            OverloadStart = Config.Bind("Damage", "OverloadStart", 25f,
                "Sail pressure (appliedWindForce) above which overload damage starts. Normal wind gives 14-22, storm 25-53. " +
                "Compared with the pressure averaged over OverloadSmoothing, so short gusts do not count.");
            OverloadSmoothing = Config.Bind("Damage", "OverloadSmoothing", 15f,
                "Seconds over which sail pressure is averaged for overload damage and the storm bell. The game's gusts change " +
                "the wind by up to a third every few seconds; averaging lets them pass, a lasting rise of the wind still counts. " +
                "0 = raw pressure, as before 1.0.6.");
            OverloadInstant = Config.Bind("Damage", "OverloadInstant", 1.4f,
                "Full-sail pressure above which overload counts at once, without averaging, as a multiple of OverloadStart " +
                "(1.4 x 25 = 35): a squall this strong tears sails even in a gust. The game's gusts reach at most 1.33x the " +
                "wind, so below 1.35 plain gusts start tearing again. 0 = always averaged.");
            OverloadFull = Config.Bind("Damage", "OverloadFull", 45f,
                "Pressure at which overload damage reaches OverloadRate.");
            OverloadRate = Config.Bind("Damage", "OverloadRate", 0.01f,
                "Damage per second (1 = torn) at OverloadFull pressure, linear from OverloadStart.");
            OverloadRateCap = Config.Bind("Damage", "OverloadRateCap", 0.03f,
                "Most damage per second overload does, however strong the wind (0 = no limit). Vanilla storms stay below " +
                "it (pressure 53 gives 0.014); it matters with storm mods such as Realistic Storms. 0.03 tears a set sail " +
                "in about half a minute.");
            SleepDamage = Config.Bind("Damage", "SleepDamage", false,
                "Overload tears set sails while you sleep on board. Off: no damage while asleep, and the storm bell " +
                "(Warning / StormBell) wakes you when the wind gets too strong for the set sails. Sail swing hits never " +
                "count while asleep (the game's sleep physics is too coarse for them).");
            SwingSafe = Config.Bind("Damage", "SwingSafe", 120f,
                "Hinge speed in deg/s below which a sail stopping at its limit does no damage. Hauled sheets gave 66.");
            SwingFull = Config.Bind("Damage", "SwingFull", 400f,
                "Hinge speed in deg/s at which a hit does SwingMaxDamage. Fully eased sheets gave ~250 in wind 15, gybe in wind 28 gave 317.");
            SwingMaxDamage = Config.Bind("Damage", "SwingMaxDamage", 0.25f,
                "Damage of one hit at SwingFull speed (grows with the square of speed above SwingSafe).");
            StaysailSwingDamage = Config.Bind("Damage", "StaysailSwingDamage", 1f,
                new ConfigDescription(
                    "Multiplier on swing hit damage for staysails and jibs only (a botched tack can slam them across). " +
                    "1 = as set by SwingMaxDamage, 0 = staysails never take swing hits, 2 = twice the damage.",
                    new AcceptableValueRange<float>(0f, 3f)));
            ForeAftSwingDamage = Config.Bind("Damage", "ForeAftSwingDamage", 1f,
                new ConfigDescription(
                    "Multiplier on swing hit damage for the other fore-and-aft sails (gaff, lateen, junk and the like; " +
                    "square sails never swing hard enough). 1 = as set by SwingMaxDamage, 0 = no swing hits for them.",
                    new AcceptableValueRange<float>(0f, 3f)));
            JunkMinHealth = Config.Bind("Damage", "JunkMinHealth", 0.25f,
                "Junk and fin sails (battened) never drop below this health (0.25 = at most 75% damage) and never tear away.");
            ThrustLoss = Config.Bind("Damage", "ThrustLoss", 1f,
                "Share of thrust lost per unit of damage: force = 1 - damage * ThrustLoss (1 = a torn sail gives nothing).");
            ShowHoles = Config.Bind("Visual", "ShowHoles", true,
                "Draw tears in damaged sails (cutout material with a hole mask).");
            TearOff = Config.Bind("Visual", "TearOff", true,
                "At 100% damage the sail tears away below: the lower half is gone and the rag on the upper yard flaps loose.");
            ShipyardRepairShare = Config.Bind("Repair", "ShipyardRepairShare", 0.7f,
                "Shipyard price of mending a fully torn sail, as a share of a new sail of the same kind (scales with damage).");
            SailclothPrefabIndex = Config.Bind("Repair", "SailclothPrefabIndex", 20531,
                "Item slot of the sailcloth in PrefabsDirectory. Must not clash with other mods' items (HatchTarp uses 20517, " +
                "HangingHammock 900). Changing it breaks sailcloth already in saves.");
            SailclothPrice = Config.Bind("Repair", "SailclothPrice", 300, "Price of a bolt of sailcloth.");
            SailclothArea = Config.Bind("Repair", "SailclothArea", 100f,
                "Square metres of holes (sail area x damage) one full bolt of sailcloth mends.");
            MendRate = Config.Bind("Repair", "MendRate", 2f, "Square metres of holes mended per second of sewing.");
            TestKeys = Config.Bind("Debug", "TestKeys", false,
                "Keys for testing. F9: +10% damage to every set sail of your boat. Shift+F9: reset damage and patches of " +
                "your boat's sails. F6: a bolt of sailcloth into your hands. F8: log sail pressure (toggle). " +
                "F10: log how every sail is drawn. F2 / F3: test wind for 5 minutes, borderline (averaged pressure of the " +
                "most loaded sail at OverloadStart) / storm (1.3x OverloadStart), game gusts on top, with a readout at the " +
                "top left; another press replaces it, Shift+F2 / Shift+F3 ends it.");
            VerboseLog = Config.Bind("Debug", "VerboseLog", false,
                "Write details of damage, holes, mending, shipyard and saving to BepInEx/LogOutput.log (for bug reports). Warnings, errors and the test keys' own output are always written.");
            StormBell = Config.Bind("Warning", "StormBell", true,
                "Ring a ship's bell while the wind could tear a set sail (full-sail pressure above OverloadStart). " +
                "Sound: ship-bell.ogg, .wav or .mp3 next to the DLL.");
            BellVolume = Config.Bind("Warning", "BellVolume", 0.8f, "Bell volume, 0..1.");
            BellMinInterval = Config.Bind("Warning", "BellMinInterval", 30f, "Shortest pause between rings, seconds.");
            BellMaxInterval = Config.Bind("Warning", "BellMaxInterval", 60f, "Longest pause between rings, seconds.");
            BellHysteresis = Config.Bind("Warning", "BellHysteresis", 3f,
                "The bell starts when the averaged pressure rises above OverloadStart and stops only when it falls this much " +
                "below it, so it does not flick on and off at the line.");
            OverloadMessages = Config.Bind("Warning", "OverloadMessages", false,
                "Show an on-screen line for every percent of overload damage (the bell replaces it).");

            gameObject.AddComponent<PressureLogger>();
            gameObject.AddComponent<DamageModel>();
            gameObject.AddComponent<SailVisuals>();
            gameObject.AddComponent<BellWarning>();
            gameObject.AddComponent<TestWind>();
            gameObject.AddComponent<SailMending>();
            gameObject.AddComponent<SailclothShops>();
            gameObject.AddComponent<VirtualCrewCompat>();
            new Harmony(Guid).PatchAll();
            Log.LogInfo($"{Name} {Version} loaded");
        }
    }
}
