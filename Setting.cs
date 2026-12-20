using AssetUIManager.Systems;
using Colossal.Json;
using Game.Modding;
using Game.Settings;
using StarQ.Shared.Generators;

namespace AssetUIManager
{
    [GenerateSettingCommonAttribute]
    [SettingsUIGroupOrder(RoadsGroup, ServiceGroup, InfoGroup)]
    public partial class Setting : ModSetting
    {
        public override void SetDefaults()
        {
            BridgesInRoads = true;
            ParkingRoadsInRoads = true;
            SeparatedHospitals = true;
            SeparateControlAndResearch = true;
            SeparatedSchools = true;
            SeparatedPolice = true;
            SeparatedPocketParks = true;
            SeparatedCityParks = true;
            ParkMaintenanceInParkInfra = true;
            //BaseGameAssetPacks = true;
            //PDXModsAssetPacks = true;
            //EnableAssetPacks = true;
        }

        public const string RoadsGroup = "RoadsGroup";
        public const string ServiceGroup = "ServiceGroup";
        public const string AssetPackGroup = "AssetPackGroup";

        [Exclude]
        [SettingsUIHidden]
        public bool IsGame { get; set; } = false;

        [SettingsUISection(GeneralTab, RoadsGroup)]
        public bool BridgesInRoads { get; set; } = true;

        [SettingsUISection(GeneralTab, RoadsGroup)]
        public bool PedestrianInPathway { get; set; } = true;

        [SettingsUISection(GeneralTab, RoadsGroup)]
        public bool ParkingRoadsInRoads { get; set; } = true;

        [SettingsUISection(GeneralTab, ServiceGroup)]
        public bool SeparatedHospitals { get; set; } = false;

        [SettingsUISection(GeneralTab, ServiceGroup)]
        public bool SeparateControlAndResearch { get; set; } = false;

        [SettingsUISection(GeneralTab, ServiceGroup)]
        public bool SeparatedSchools { get; set; } = true;

        [SettingsUISection(GeneralTab, ServiceGroup)]
        public bool SeparatedPolice { get; set; } = false;

        [SettingsUISection(GeneralTab, ServiceGroup)]
        public bool SeparatedPocketParks { get; set; } = true;

        [SettingsUISection(GeneralTab, ServiceGroup)]
        public bool SeparatedCityParks { get; set; } = true;

        [SettingsUIDisableByCondition(
            typeof(ContentSystem),
            nameof(ContentSystem.ParkInfraFound),
            true
        )]
        [SettingsUISection(GeneralTab, ServiceGroup)]
        public bool ParkMaintenanceInParkInfra { get; set; } = true;

        //[SettingsUISection(GeneralTab, AssetPackGroup)]
        //public bool BaseGameAssetPacks { get; set; } = true;

        //[SettingsUISection(GeneralTab, AssetPackGroup)]
        //public bool PDXModsAssetPacks { get; set; } = true;

        //[SettingsUISection(GeneralTab, AssetPackGroup)]
        //public bool EnableAssetPacks { get; set; } = true;
    }
}
