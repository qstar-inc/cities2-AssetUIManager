using System;
using System.Collections.Generic;
using System.Linq;
using Colossal.Entities;
using Colossal.Serialization.Entities;
using Game;
using Game.Prefabs;
using StarQ.Shared.Extensions;
using Unity.Collections;
using Unity.Entities;

namespace AssetUIManager.Systems
{
    public partial class UIManagerSystem : GameSystemBase
    {
        public bool NeedUpdate = false;

        public class AssetMenuData
        {
            public Dictionary<string, Entity> Menu { get; set; } = new Dictionary<string, Entity>();
            public Dictionary<string, int> Priority { get; set; } = new Dictionary<string, int>();
        }

        private readonly string[] tabsToIgnore = new[]
        {
            "AmenitiesUICategoryAsset",
            "AmusementParkUICategoryAsset",
            "CityPark2UICategoryAsset",
            "NatureReserveUICategoryAsset",
            "ZooUICategoryAsset",
        };

#nullable disable
        private PrefabSystem prefabSystem;
        private EntityQuery roadQuery;
        private EntityQuery bridgeQuery;
        private EntityQuery hospitalQuery;
        private EntityQuery educationQuery;
        private EntityQuery policeQuery;
        private EntityQuery parkQuery;
        private EntityQuery parkMaintenanceDepotQuery;

#nullable enable
        //public static Dictionary<string, Entity> assetMenuDataDict = new();
        //public static Dictionary<string, Entity> assetCatDataDict = new();
        public static AssetMenuData pedStreetAssetMenuData = new();
        public static AssetMenuData bridgesAssetMenuData = new();
        public static AssetMenuData parkingRoadAssetMenuData = new();
        public static AssetMenuData hospitalsAssetMenuData = new();
        public static AssetMenuData schoolsAssetMenuData = new();
        public static AssetMenuData policeAssetMenuData = new();
        public static AssetMenuData parksAssetMenuData = new();

        protected override void OnCreate()
        {
            base.OnCreate();
            prefabSystem = World.GetOrCreateSystemManaged<PrefabSystem>();
            roadQuery = SystemAPI.QueryBuilder().WithAll<RoadData>().WithNone<BridgeData>().Build();
            bridgeQuery = SystemAPI
                .QueryBuilder()
                .WithAll<BridgeData, RoadData>()
                .WithNone<TrackData>()
                .Build();
            hospitalQuery = SystemAPI.QueryBuilder().WithAll<HospitalData>().Build();
            educationQuery = SystemAPI.QueryBuilder().WithAll<SchoolData>().Build();
            policeQuery = SystemAPI.QueryBuilder().WithAny<PoliceStationData, PrisonData>().Build();
            parkQuery = SystemAPI
                .QueryBuilder()
                .WithAll<ParkData>()
                .WithNone<ServiceUpgradeData>()
                .Build();
            parkMaintenanceDepotQuery = SystemAPI
                .QueryBuilder()
                .WithAll<BuildingData, MaintenanceDepotData, UIObjectData>()
                .WithNone<ServiceUpgradeData>()
                .Build();

            Mod.m_Setting.onSettingsApplied += OnSettingsChanged;
            NeedUpdate = true;
        }

        protected override void OnUpdate() { }

        protected override void OnGamePreload(Purpose purpose, GameMode mode)
        {
            base.OnGamePreload(purpose, mode);
            RefreshUI();
        }

        private void OnSettingsChanged(Game.Settings.Setting setting)
        {
            NeedUpdate = true;
            RefreshUI();
        }

        public void RefreshUI()
        {
            if (!WorldHelper.IsGame)
            {
                LogHelper.SendLog("Not in game, skipping UI refresh");
                return;
            }

            if (!ContentSystem.EntitiesAssigned)
                ContentSystem.AssignEntities();

            if (!NeedUpdate)
            {
                LogHelper.SendLog("No changes detected, skipping UI refresh", LogLevel.DEVD);
                return;
            }

            LogHelper.SendLog("Refreshing UI elements", LogLevel.DEVD);
            try
            {
                ToggleHospital(Mod.m_Setting.SeparatedHospitals);
                ToggleSchool(Mod.m_Setting.SeparatedSchools);
                TogglePolice(Mod.m_Setting.SeparatedPolice);
                ProcessMovingAssets(
                    Mod.m_Setting.PedestrianInPathway,
                    UIAssets.Pathways,
                    "Pedestrian Section",
                    roadQuery,
                    pedStreetAssetMenuData,
                    "lane",
                    Array.Empty<string>()
                );
                ProcessMovingAssets(
                    Mod.m_Setting.BridgesInRoads,
                    UIAssets.RoadsBridges,
                    "",
                    bridgeQuery,
                    bridgesAssetMenuData,
                    "component",
                    new[] { "Hydroelectric_Power_Plant_01 Dam" }
                );
                ProcessMovingAssets(
                    Mod.m_Setting.ParkingRoadsInRoads,
                    UIAssets.RoadsParkingRoads,
                    "Parking Lane",
                    roadQuery,
                    parkingRoadAssetMenuData,
                    "lane",
                    new[] { "Alley Oneway" }
                );
                ProcessMovingAssets(
                    Mod.m_Setting.SeparatedPocketParks,
                    UIAssets.PocketParks,
                    "",
                    parkQuery,
                    parksAssetMenuData,
                    "component",
                    Array.Empty<string>(),
                    "PocketPark",
                    "startsWith"
                );
                ProcessMovingAssets(
                    Mod.m_Setting.SeparatedCityParks,
                    UIAssets.CityParks,
                    "",
                    parkQuery,
                    parksAssetMenuData,
                    "component",
                    Array.Empty<string>(),
                    "CityPark",
                    "startsWith"
                );
                ProcessMovingAssets(
                    true,
                    UIAssets.ParkInfrastructures,
                    "",
                    parkMaintenanceDepotQuery,
                    parksAssetMenuData,
                    "component",
                    Array.Empty<string>()
                );
                CleanUpServiceUpgrade();
            }
            catch (Exception ex)
            {
                LogHelper.SendLog(ex, LogLevel.Error);
            }
            LogHelper.SendLog("UI Elements Refresh Completed!", LogLevel.DEVD);
            NeedUpdate = false;
        }

        public void ToggleHospital(bool yes)
        {
            if (yes)
            {
                Entity clinicTab = UIAssets.Clinics.Entity;
                Entity hospitalTab = UIAssets.Hospitals.Entity;
                Entity diseaseTab = UIAssets.DiseaseControls.Entity;
                Entity researchTab = UIAssets.HealthResearchCenters.Entity;
                Entity mergedControlAndResearchTab = UIAssets.HealthResearchCenters.Entity;

                if (
                    clinicTab == Entity.Null
                    || hospitalTab == Entity.Null
                    || diseaseTab == Entity.Null
                    || researchTab == Entity.Null
                    || mergedControlAndResearchTab == Entity.Null
                )
                {
                    LogHelper.CheckNull(clinicTab, "Clinic Tab", "Not found");
                    LogHelper.CheckNull(hospitalTab, "Hospital Tab", "Not found");
                    LogHelper.CheckNull(diseaseTab, "Disease Control Tab", "Not found");
                    LogHelper.CheckNull(researchTab, "Health Research Tab", "Not found");
                    LogHelper.CheckNull(
                        mergedControlAndResearchTab,
                        "Merged Control and Research Tab",
                        "Not found"
                    );
                    return;
                }

                try
                {
                    Entity hospitalCat = UIAssets.Healthcare.Entity;
                    using NativeArray<Entity> entities = hospitalQuery.ToEntityArray(
                        Allocator.Temp
                    );
                    foreach (Entity entity in entities)
                    {
                        string name = prefabSystem.GetPrefabName(entity);

                        if (
                            !EntityManager.TryGetComponent(entity, out PrefabData assetPrefabData)
                            || !prefabSystem.TryGetPrefab(
                                assetPrefabData,
                                out PrefabBase assetPrefabBase
                            )
                            || !prefabSystem.TryGetComponentData(
                                assetPrefabBase,
                                out UIObjectData uiObj
                            )
                            || !(
                                uiObj.m_Group == hospitalCat
                                || uiObj.m_Group == clinicTab
                                || uiObj.m_Group == hospitalTab
                                || uiObj.m_Group == diseaseTab
                                || uiObj.m_Group == researchTab
                            )
                        )
                            continue;

                        if (!hospitalsAssetMenuData.Menu.ContainsKey(name))
                        {
                            hospitalsAssetMenuData.Menu.Add(name, uiObj.m_Group);
                            hospitalsAssetMenuData.Priority.Add(name, uiObj.m_Priority);
                        }

                        Entity selectedTab = uiObj.m_Group;

                        if (
                            prefabSystem.TryGetComponentData(
                                assetPrefabBase,
                                out HospitalData hospitalData
                            )
                        )
                        {
                            if (!hospitalData.m_TreatDiseases && !hospitalData.m_TreatInjuries)
                            {
                                if (
                                    hospitalData.m_HealthRange.x == 0
                                    && hospitalData.m_HealthRange.y == 0
                                )
                                    selectedTab = clinicTab;
                                else if (!Mod.m_Setting.SeparateControlAndResearch)
                                    selectedTab = mergedControlAndResearchTab;
                                else
                                    selectedTab = researchTab;
                            }
                            else if (hospitalData.m_TreatDiseases && !hospitalData.m_TreatInjuries)
                            {
                                if (!Mod.m_Setting.SeparateControlAndResearch)
                                    selectedTab = mergedControlAndResearchTab;
                                else
                                    selectedTab = diseaseTab;
                            }
                            else if (
                                hospitalData.m_TreatmentBonus >= 30
                                && hospitalData.m_HealthRange.x == 0
                                && hospitalData.m_HealthRange.y >= 100
                            )
                                selectedTab = hospitalTab;
                            else
                                selectedTab = clinicTab;
                        }

                        RefreshBuffer(uiObj.m_Group, selectedTab, name, entity);

                        uiObj.m_Group = selectedTab;
                        EntityManager.SetComponentData(entity, uiObj);
                    }
                }
                catch (Exception e)
                {
                    LogHelper.SendLog(e, LogLevel.Error);
                }
            }
            else
            {
                try
                {
                    using NativeArray<Entity> entities = hospitalQuery.ToEntityArray(
                        Allocator.Temp
                    );
                    foreach (Entity entity in entities)
                    {
                        string name = prefabSystem.GetPrefabName(entity);
                        if (
                            !EntityManager.TryGetComponent(entity, out PrefabData assetPrefabData)
                            || !prefabSystem.TryGetPrefab(
                                assetPrefabData,
                                out PrefabBase assetPrefabBase
                            )
                            || !prefabSystem.TryGetComponentData(
                                assetPrefabBase,
                                out UIObjectData uiObj
                            )
                            || !hospitalsAssetMenuData.Menu.ContainsKey(name)
                        )
                            continue;

                        RefreshBuffer(
                            uiObj.m_Group,
                            hospitalsAssetMenuData.Menu[name],
                            name,
                            entity
                        );

                        uiObj.m_Group = hospitalsAssetMenuData.Menu[name];
                        uiObj.m_Priority = hospitalsAssetMenuData.Priority[name];
                        EntityManager.SetComponentData(entity, uiObj);
                    }
                }
                catch (Exception e)
                {
                    LogHelper.SendLog(e, LogLevel.Error);
                }
            }
        }

        public void ToggleSchool(bool yes)
        {
            if (yes)
            {
                Entity edu1Tab = UIAssets.Schools.Entity;
                Entity edu2Tab = UIAssets.Highschools.Entity;
                Entity edu3Tab = UIAssets.Colleges.Entity;
                Entity edu4Tab = UIAssets.Universities.Entity;

                if (
                    edu1Tab == Entity.Null
                    || edu2Tab == Entity.Null
                    || edu3Tab == Entity.Null
                    || edu4Tab == Entity.Null
                )
                {
                    LogHelper.CheckNull(edu1Tab, "Education Tab 1", "Not found");
                    LogHelper.CheckNull(edu2Tab, "Education Tab 2", "Not found");
                    LogHelper.CheckNull(edu3Tab, "Education Tab 3", "Not found");
                    LogHelper.CheckNull(edu4Tab, "Education Tab 4", "Not found");
                    return;
                }

                try
                {
                    Entity educationCat = UIAssets.Education.Entity;
                    using NativeArray<Entity> entities = educationQuery.ToEntityArray(
                        Allocator.Temp
                    );
                    foreach (Entity entity in entities)
                    {
                        string name = prefabSystem.GetPrefabName(entity);

                        if (
                            !EntityManager.TryGetComponent(entity, out PrefabData assetPrefabData)
                            || !prefabSystem.TryGetPrefab(
                                assetPrefabData,
                                out PrefabBase assetPrefabBase
                            )
                            || !prefabSystem.TryGetComponentData(
                                assetPrefabBase,
                                out UIObjectData uiObj
                            )
                            || !(
                                uiObj.m_Group == educationCat
                                || uiObj.m_Group == edu1Tab
                                || uiObj.m_Group == edu2Tab
                                || uiObj.m_Group == edu3Tab
                                || uiObj.m_Group == edu4Tab
                            )
                            || !prefabSystem.TryGetComponentData(
                                assetPrefabBase,
                                out SchoolData schoolData
                            )
                        )
                            continue;

                        if (!schoolsAssetMenuData.Menu.ContainsKey(name))
                        {
                            schoolsAssetMenuData.Menu.Add(name, uiObj.m_Group);
                            schoolsAssetMenuData.Priority.Add(name, uiObj.m_Priority);
                        }

                        Entity selectedTab = uiObj.m_Group;

                        if (schoolData.m_EducationLevel == 1)
                            selectedTab = edu1Tab;
                        else if (schoolData.m_EducationLevel == 2)
                            selectedTab = edu2Tab;
                        else if (schoolData.m_EducationLevel == 3)
                            selectedTab = edu3Tab;
                        else if (schoolData.m_EducationLevel == 4)
                            selectedTab = edu4Tab;

                        RefreshBuffer(uiObj.m_Group, selectedTab, name, entity);

                        uiObj.m_Group = selectedTab;
                        EntityManager.SetComponentData(entity, uiObj);
                    }
                }
                catch (Exception e)
                {
                    LogHelper.SendLog(e, LogLevel.Error);
                }
            }
            else
            {
                try
                {
                    using NativeArray<Entity> entities = educationQuery.ToEntityArray(
                        Allocator.Temp
                    );
                    foreach (Entity entity in entities)
                    {
                        string name = prefabSystem.GetPrefabName(entity);

                        if (
                            !EntityManager.TryGetComponent(entity, out PrefabData assetPrefabData)
                            || !prefabSystem.TryGetPrefab(
                                assetPrefabData,
                                out PrefabBase assetPrefabBase
                            )
                            || !prefabSystem.TryGetComponentData(
                                assetPrefabBase,
                                out UIObjectData uiObj
                            )
                            || !schoolsAssetMenuData.Menu.ContainsKey(name)
                        )
                            continue;

                        RefreshBuffer(uiObj.m_Group, schoolsAssetMenuData.Menu[name], name, entity);

                        uiObj.m_Group = schoolsAssetMenuData.Menu[name];
                        uiObj.m_Priority = schoolsAssetMenuData.Priority[name];
                        EntityManager.SetComponentData(entity, uiObj);
                    }
                }
                catch (Exception e)
                {
                    LogHelper.SendLog(e, LogLevel.Error);
                }
            }
        }

        public void TogglePolice(bool yes)
        {
            if (yes)
            {
                Entity localPD = UIAssets.LocalPolices.Entity;
                Entity hqTab = UIAssets.PoliceHQs.Entity;
                Entity intelTab = UIAssets.Intelligences.Entity;
                Entity prisonTab = UIAssets.Prisons.Entity;

                if (
                    localPD == Entity.Null
                    || hqTab == Entity.Null
                    || intelTab == Entity.Null
                    || prisonTab == Entity.Null
                )
                {
                    LogHelper.CheckNull(localPD, "Local PD Tab", "Not found");
                    LogHelper.CheckNull(hqTab, "Police HQ Tab", "Not found");
                    LogHelper.CheckNull(intelTab, "Intelligence Tab", "Not found");
                    LogHelper.CheckNull(prisonTab, "Prison Tab", "Not found");
                    return;
                }
                try
                {
                    Entity policeCat = UIAssets.Police.Entity;
                    using NativeArray<Entity> entities = policeQuery.ToEntityArray(Allocator.Temp);
                    foreach (Entity entity in entities)
                    {
                        string name = prefabSystem.GetPrefabName(entity);

                        if (
                            !EntityManager.TryGetComponent(entity, out PrefabData assetPrefabData)
                            || !prefabSystem.TryGetPrefab(
                                assetPrefabData,
                                out PrefabBase assetPrefabBase
                            )
                            || !prefabSystem.TryGetComponentData(
                                assetPrefabBase,
                                out UIObjectData uiObj
                            )
                            || !(
                                uiObj.m_Group == policeCat
                                || uiObj.m_Group == localPD
                                || uiObj.m_Group == hqTab
                                || uiObj.m_Group == intelTab
                                || uiObj.m_Group == prisonTab
                            )
                        )
                            continue;

                        if (!policeAssetMenuData.Menu.ContainsKey(name))
                        {
                            policeAssetMenuData.Menu.Add(name, uiObj.m_Group);
                            policeAssetMenuData.Priority.Add(name, uiObj.m_Priority);
                        }

                        Entity selectedTab = uiObj.m_Group;
                        if (
                            prefabSystem.TryGetComponentData(
                                assetPrefabBase,
                                out PrisonData prisonData
                            )
                        )
                            selectedTab = prisonTab;
                        else if (
                            prefabSystem.TryGetComponentData(
                                assetPrefabBase,
                                out PoliceStationData policeStationData
                            )
                        )
                        {
                            if (
                                policeStationData.m_PurposeMask.HasFlag(PolicePurpose.Patrol)
                                && policeStationData.m_PurposeMask.HasFlag(PolicePurpose.Emergency)
                                && policeStationData.m_JailCapacity >= 100
                            )
                                selectedTab = hqTab;
                            else if (
                                policeStationData.m_PurposeMask.HasFlag(PolicePurpose.Intelligence)
                            )
                                selectedTab = intelTab;
                            else
                                selectedTab = localPD;
                        }
                        ;

                        RefreshBuffer(uiObj.m_Group, selectedTab, name, entity);

                        uiObj.m_Group = selectedTab;
                        EntityManager.SetComponentData(entity, uiObj);
                    }
                }
                catch (Exception e)
                {
                    LogHelper.SendLog(e, LogLevel.Error);
                }
            }
            else
            {
                try
                {
                    using NativeArray<Entity> entities = policeQuery.ToEntityArray(Allocator.Temp);
                    foreach (Entity entity in entities)
                    {
                        string name = prefabSystem.GetPrefabName(entity);
                        if (
                            !EntityManager.TryGetComponent(entity, out PrefabData assetPrefabData)
                            || !prefabSystem.TryGetPrefab(
                                assetPrefabData,
                                out PrefabBase assetPrefabBase
                            )
                            || !prefabSystem.TryGetComponentData(
                                assetPrefabBase,
                                out UIObjectData uiObj
                            )
                            || !policeAssetMenuData.Menu.ContainsKey(name)
                        )
                            continue;

                        RefreshBuffer(uiObj.m_Group, policeAssetMenuData.Menu[name], name, entity);

                        uiObj.m_Group = policeAssetMenuData.Menu[name];
                        uiObj.m_Priority = policeAssetMenuData.Priority[name];
                        EntityManager.SetComponentData(entity, uiObj);
                    }
                }
                catch (Exception e)
                {
                    LogHelper.SendLog(e, LogLevel.Error);
                }
            }
        }

        public void ProcessMovingAssets(
            bool enabled,
            UIAsset content,
            FixedString64Bytes sectionName,
            EntityQuery entityQuery,
            AssetMenuData assetMenuData,
            string processType,
            string[] excludeList,
            string? includePattern = null,
            string? includeType = null
        )
        {
            if (content.Entity == Entity.Null)
            {
                LogHelper.SendLog(
                    $"Could not find the UI Entity for {content.Name}",
                    LogLevel.DEVD
                );
                return;
            }

            if (enabled)
            {
                try
                {
                    using NativeArray<Entity> entities = entityQuery.ToEntityArray(Allocator.Temp);
                    foreach (Entity entity in entities)
                    {
                        if (
                            entityQuery == parkMaintenanceDepotQuery
                            && EntityManager.TryGetComponent(entity, out MaintenanceDepotData mdd)
                            && mdd.m_MaintenanceType != Game.Simulation.MaintenanceType.Park
                        )
                            continue;

                        string name = prefabSystem.GetPrefabName(entity);
                        if (excludeList.Contains(name))
                            continue;
                        if (
                            !EntityManager.TryGetComponent(entity, out PrefabData assetPrefabData)
                            || !prefabSystem.TryGetPrefab(
                                assetPrefabData,
                                out PrefabBase assetPrefabBase
                            )
                            || !prefabSystem.TryGetComponentData(
                                assetPrefabBase,
                                out UIObjectData assetUIObject
                            )
                        )
                            continue;

                        bool isValid = false;

                        if (
                            content.Name == UIAssets.PiersAndQuays.Name
                            || content.Name == UIAssets.RoadsBridges.Name
                        )
                        {
                            assetPrefabBase.TryGet(out Bridge bridgeData);
                            if (
                                bridgeData.m_BuildStyle == BridgeBuildStyle.Quay
                                && content.Name == UIAssets.PiersAndQuays.Name
                            )
                                isValid = true;
                            else if (
                                bridgeData.m_BuildStyle != BridgeBuildStyle.Quay
                                && content.Name == UIAssets.RoadsBridges.Name
                            )
                                isValid = true;
                            else
                                continue;
                        }

                        if (processType == "lane")
                        {
                            DynamicBuffer<NetGeometrySection> x =
                                EntityManager.GetBuffer<NetGeometrySection>(entity);
                            foreach (NetGeometrySection item in x)
                            {
                                try
                                {
                                    string laneName = prefabSystem.GetPrefabName(item.m_Section);
                                    if (laneName.Contains(sectionName.ToString()))
                                    {
                                        isValid = true;
                                        break;
                                    }
                                }
                                catch (Exception e)
                                {
                                    LogHelper.SendLog(e, LogLevel.Error);
                                }
                            }
                        }
                        else if (processType == "component")
                        {
                            try
                            {
                                if (includePattern == null || includeType == null)
                                {
                                    isValid = true;
                                }
                                else if (includePattern != null && includeType != null)
                                {
                                    string prefabName = prefabSystem.GetPrefabName(entity);
                                    if (
                                        includeType == "startsWith"
                                        && prefabName.StartsWith(includePattern)
                                    )
                                        isValid = true;
                                    else if (
                                        includeType == "endsWith"
                                        && prefabName.EndsWith(includePattern)
                                    )
                                        isValid = true;
                                    else if (
                                        includeType == "contains"
                                        && prefabName.Contains(includePattern)
                                    )
                                        isValid = true;

                                    if (
                                        includePattern == "PocketPark"
                                        && prefabSystem.TryGetComponentData(
                                            assetPrefabBase,
                                            out BuildingData buildingData
                                        )
                                        && (
                                            buildingData.m_LotSize.x == 1
                                            || buildingData.m_LotSize.y == 1
                                        )
                                    )
                                        isValid = true;
                                }
                            }
                            catch (Exception e)
                            {
                                LogHelper.SendLog(e, LogLevel.Error);
                            }
                        }

                        if (isValid)
                        {
                            try
                            {
                                Entity currentTab = assetUIObject.m_Group;
                                int currentPriority = assetUIObject.m_Priority;
                                if (!assetMenuData.Menu.ContainsKey(name))
                                {
                                    assetMenuData.Menu.Add(name, currentTab);
                                    assetMenuData.Priority.Add(name, currentPriority);
                                }

                                if (
                                    !EntityManager.TryGetComponent(
                                        currentTab,
                                        out UIObjectData currentTabUIObject
                                    )
                                )
                                    continue;

                                string currentTabName = prefabSystem.GetPrefabName(currentTab);
                                if (tabsToIgnore.Contains(currentTabName))
                                {
                                    LogHelper.SendLog(
                                        $"Skipping items from {currentTabName}",
                                        LogLevel.DEVD
                                    );
                                    continue;
                                }

                                RefreshBuffer(currentTab, content.Entity, name, entity);
                                int newPriority =
                                    (currentTabUIObject.m_Priority * 1000) + currentPriority;
                                assetUIObject.m_Priority = newPriority;
                                assetUIObject.m_Group = content.Entity;
                                EntityManager.SetComponentData(entity, assetUIObject);
                            }
                            catch (Exception e)
                            {
                                LogHelper.SendLog(e, LogLevel.Error);
                            }
                        }
                    }
                }
                catch (Exception e)
                {
                    LogHelper.SendLog(e, LogLevel.Error);
                }
            }
            else
            {
                try
                {
                    using NativeArray<Entity> entities = entityQuery.ToEntityArray(Allocator.Temp);
                    foreach (Entity entity in entities)
                    {
                        string name = prefabSystem.GetPrefabName(entity);
                        if (excludeList.Contains(name))
                            continue;
                        if (
                            !EntityManager.TryGetComponent(entity, out PrefabData assetPrefabData)
                            || !prefabSystem.TryGetPrefab(
                                assetPrefabData,
                                out PrefabBase assetPrefabBase
                            )
                            || !prefabSystem.TryGetComponentData(
                                assetPrefabBase,
                                out UIObjectData assetUIObject
                            )
                            || !assetMenuData.Menu.ContainsKey(name)
                            || assetUIObject.m_Group != content.Entity
                        )
                            continue;

                        bool isValid = false;

                        if (processType == "lane")
                        {
                            DynamicBuffer<NetGeometrySection> x =
                                EntityManager.GetBuffer<NetGeometrySection>(entity);

                            foreach (NetGeometrySection item in x)
                            {
                                string laneName = prefabSystem.GetPrefabName(item.m_Section);
                                if (laneName.Contains(sectionName.ToString()))
                                {
                                    isValid = true;
                                    break;
                                }
                            }
                        }
                        else if (processType == "component")
                            isValid = true;

                        if (isValid)
                        {
                            RefreshBuffer(content.Entity, assetMenuData.Menu[name], name, entity);

                            assetUIObject.m_Group = assetMenuData.Menu[name];
                            assetUIObject.m_Priority = assetMenuData.Priority[name];
                            EntityManager.SetComponentData(entity, assetUIObject);
                        }
                    }
                }
                catch (Exception e)
                {
                    LogHelper.SendLog(e, LogLevel.Error);
                }
            }
        }

        public void RefreshBuffer(
            Entity oldCat,
            Entity newCat,
            FixedString64Bytes moverName,
            Entity moverEntity
        )
        {
            if (!EntityManager.Exists(oldCat) || !EntityManager.Exists(newCat))
                return;

            if (!EntityManager.HasBuffer<UIGroupElement>(oldCat))
                return;

            DynamicBuffer<UIGroupElement> oldBuffer = EntityManager.GetBuffer<UIGroupElement>(
                oldCat
            );

            for (int i = oldBuffer.Length - 1; i >= 0; i--)
            {
                Entity prefab = oldBuffer[i].m_Prefab;
                if (!EntityManager.Exists(prefab))
                    continue;
                if (prefabSystem.GetPrefabName(prefab) == moverName)
                {
                    oldBuffer.RemoveAt(i);
                    break;
                }
            }

            DynamicBuffer<UIGroupElement> newBuffer = EntityManager.GetBuffer<UIGroupElement>(
                newCat
            );

            bool alreadyExists = false;
            for (int i = 0; i < newBuffer.Length; i++)
            {
                if (newBuffer[i].m_Prefab == moverEntity)
                {
                    alreadyExists = true;
                    break;
                }
            }

            if (!alreadyExists)
            {
                newBuffer.Add(new UIGroupElement(moverEntity));

                if (EntityManager.HasBuffer<UnlockRequirement>(newCat))
                    EntityManager
                        .GetBuffer<UnlockRequirement>(newCat)
                        .Add(new UnlockRequirement(moverEntity, UnlockFlags.RequireAny));
            }
        }

        private void RefreshBuffer(Entity oldCat, string moverName)
        {
            if (!EntityManager.Exists(oldCat))
                return;

            if (!EntityManager.HasBuffer<UIGroupElement>(oldCat))
                return;

            DynamicBuffer<UIGroupElement> buffer = EntityManager.GetBuffer<UIGroupElement>(oldCat);

            for (int i = buffer.Length - 1; i >= 0; i--)
            {
                Entity prefab = buffer[i].m_Prefab;
                if (!EntityManager.Exists(prefab))
                    continue;
                if (prefabSystem.GetPrefabName(prefab) == moverName)
                {
                    buffer.RemoveAt(i);
                    break;
                }
            }
        }

        private void CleanUpServiceUpgrade()
        {
            EntityQuery serviceUpgQuery = SystemAPI
                .QueryBuilder()
                .WithAll<ServiceUpgradeData, UIObjectData>()
                .Build();
            using NativeArray<Entity> upgEntities = serviceUpgQuery.ToEntityArray(Allocator.Temp);

            Dictionary<Entity, List<string>> groupsToClean = new();
            foreach (Entity entity in upgEntities)
            {
                if (
                    EntityManager.TryGetComponent(entity, out UIObjectData uio)
                    && uio.m_Group != Entity.Null
                )
                {
                    try
                    {
                        string moverName = prefabSystem.GetPrefabName(entity);
                        if (!groupsToClean.ContainsKey(uio.m_Group))
                            groupsToClean[uio.m_Group] = new List<string>();
                        groupsToClean[uio.m_Group].Add(moverName);
                        uio.m_Group = Entity.Null;
                        EntityManager.SetComponentData(entity, uio);
                    }
                    catch (Exception e)
                    {
                        LogHelper.SendLog(e, LogLevel.Error);
                    }
                }
            }

            foreach (KeyValuePair<Entity, List<string>> entityGroup in groupsToClean)
            {
                foreach (string item in entityGroup.Value)
                    RefreshBuffer(entityGroup.Key, item);
            }
        }
    }
}
