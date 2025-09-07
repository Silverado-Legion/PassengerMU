using HarmonyLib;
using UnityEngine;
using UnityModManagerNet;

namespace PassengerMUCable;

    public static class Main
    {
        //public static UnityModManager.ModEntry modEntry = null!; - Really don't need this.
        public static Settings settings; // - Don't need to initialize here.

        public static bool Load(UnityModManager.ModEntry modEntry) // - Just use the parameter directly.
        {            
            try
            {
                //Settings settings = UnityModManager.ModSettings.Load<Settings>(modEntry); Conflict! "settings" is already defined!
                settings = UnityModManager.ModSettings.Load<Settings>(modEntry);
                if (settings != null)
                {
                    modEntry.Logger.Log("Loaded existing settings");
                }
                else
                {
                    settings = new Settings();
                    modEntry.Logger.Log("Created new settings (no existing file)");
                }
            }
            catch (Exception ex)
            {
                settings = new Settings();
                modEntry.Logger.Log("Failed to load settings, using defaults: " + ex.Message);
            }
            modEntry.OnGUI = settings.Draw;
            modEntry.OnSaveGUI = settings.Save;
            

            modEntry.Logger.Log("PassengerMUCable loading!");
            var harmony = new Harmony(modEntry.Info.Id);


            harmony.PatchAll();

            modEntry.Logger.Log("PassengerMUCable loaded successfully!");

            return true;
        }
    }


public class Settings : UnityModManager.ModSettings, IDrawable
    {
        [Header("All settings apply the first time a save is loaded, a restart is required if you want to change the settings after already loading in to a world")] // - I couldn't find a DrawHeader attribute, the correct attribute is just Header, based on the tutorial for UMM.
        
        [Draw("Enable 282 tender MU")]
        public bool Enable282TenderMU = true;
        
        [Draw("Main Line BE2")]
        public bool EnableBe2MU = false;
        
        [Draw("Use alternate positioning to reduce clipping")]
        public bool AlternateMultipleUnitCablePosition = false;
        
        [Draw("Add multiple unit cables to all cars")]
        public bool AddMultipleUnitCablesToEverything = false;

        public override void Save(UnityModManager.ModEntry entry)
        {
            Save(this, entry);
            //OnChange(); - You shouldn't be manually calling this, it seems UMM is calling it automatically.
        }

        public void OnChange()
        {
            CarSpawnerPatch.PatchAllMode = AddMultipleUnitCablesToEverything;
            CarSpawnerPatch.AltMUPos = AlternateMultipleUnitCablePosition;
            CarSpawnerPatch.TenderMU = Enable282TenderMU;
            CarSpawnerPatch.Be2MU = EnableBe2MU;
        }
    }
