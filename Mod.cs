using System;
using System.Collections.Generic;
using AssetUIManager.Systems;
using Colossal.IO.AssetDatabase;
using Game;
using Game.Modding;
using StarQ.Shared.Extensions;
using StarQ.Shared.Generators;

namespace AssetUIManager
{
    [GenerateModInfo]
    public partial class Mod : IMod
    {
        public void OnLoad(UpdateSystem updateSystem)
        {
            StarQHelper.Init(Id, Name, log, GetReplacements, AddLocale);

            m_Setting = new Setting(this);
            m_Setting.RegisterInOptionsUI();
            AssetDatabase.global.LoadSettings(Id, m_Setting, new Setting(this));

            WorldHelper.GetSystem<ContentSystem>();
            WorldHelper.GetSystem<UIManagerSystem>();
        }

        public void OnDispose()
        {
            LocaleHelper.Dispose();
            m_Setting?.UnregisterInOptionsUI();
            m_Setting = null;
        }

        public static Dictionary<string, string> GetReplacements()
        {
            return new Dictionary<string, string>()
            {
                { "Pathway", LocaleHelper.GetSubserviceName("Pathways") },
                {
                    "ParkInfrastructure",
                    LocaleHelper.GetSubserviceName("ParkInfrastructureUICategoryAsset")
                },
            };
        }

        private static void AddLocale()
        {
            string roads = LocaleHelper.GetServiceName("Roads");
            string parksAndRecs = LocaleHelper.GetServiceName("Parks & Recreation");

            Dictionary<string, List<string>> SeparatedTabsInMenu = new()
            {
                {
                    "BridgesInRoads",
                    new List<string>()
                    {
                        LocaleHelper.GetSubserviceName(UIAssets.RoadsBridges.Name),
                        roads,
                    }
                },
                {
                    "ParkingRoadsInRoads",
                    new List<string>()
                    {
                        LocaleHelper.GetSubserviceName(UIAssets.RoadsParkingRoads.Name),
                        roads,
                    }
                },
                {
                    "SeparatedPocketParks",
                    new List<string>()
                    {
                        LocaleHelper.GetSubserviceName(UIAssets.PocketParks.Name),
                        parksAndRecs,
                    }
                },
                {
                    "SeparatedCityParks",
                    new List<string>()
                    {
                        LocaleHelper.GetSubserviceName(UIAssets.CityParks.Name),
                        parksAndRecs,
                    }
                },
            };

            string SeparatedTabsInMenu_Label = LocaleHelper.Translate(
                $"{Id}.SeparatedTabsInMenu_Label"
            );
            string SeparatedTabsInMenu_Desc = LocaleHelper.Translate(
                $"{Id}.SeparatedTabsInMenu_Desc"
            );

            Dictionary<string, List<string>> SeparatedTabs = new()
            {
                {
                    "SeparatedHospitals",
                    new List<string>() { LocaleHelper.GetSubserviceName("Healthcare") }
                },
                {
                    "SeparatedSchools",
                    new List<string>() { LocaleHelper.GetSubserviceName("Education") }
                },
                {
                    "SeparatedPolice",
                    new List<string>() { LocaleHelper.GetSubserviceName("Police") }
                },
            };

            string SeparatedTabs_Label = LocaleHelper.Translate($"{Id}.SeparatedTabs_Label");
            string SeparatedTabs_Desc = LocaleHelper.Translate($"{Id}.SeparatedTabs_Desc");

            LoopDict(SeparatedTabsInMenu, SeparatedTabsInMenu_Label, SeparatedTabsInMenu_Desc);
            LoopDict(SeparatedTabs, SeparatedTabs_Label, SeparatedTabs_Desc);
        }

        private static void LoopDict(
            Dictionary<string, List<string>> dict,
            string label,
            string desc
        )
        {
            foreach (var item in dict)
            {
                var itemValue = item.Value;
                try
                {
                    string v1 = itemValue.Count > 0 ? itemValue[0] ?? "{1}" : "{1}";
                    string v2 = itemValue.Count > 1 ? itemValue[1] ?? "{2}" : "{2}";
                    string v3 = itemValue.Count > 2 ? itemValue[2] ?? "{3}" : "{3}";

                    LocaleHelper.AddLocalization(
                        LocaleHelper.GetOptionsLabelLocaleId(item.Key),
                        label.Replace("{1}", v1).Replace("{2}", v2).Replace("{3}", v3)
                    );
                    LocaleHelper.AddLocalization(
                        LocaleHelper.GetOptionsDescLocaleId(item.Key),
                        desc.Replace("{1}", v1).Replace("{2}", v2).Replace("{3}", v3)
                    );
                }
                catch (Exception ex)
                {
                    LogHelper.SendLog(ex, LogLevel.Error);
                }
            }
        }
    }
}
