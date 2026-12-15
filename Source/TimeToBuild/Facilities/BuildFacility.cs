using System;
using System.Collections.Generic;
using System.Linq;
using TimeToBuild.Utils;
using static TimeToBuild.Utils.MiscUtils;
using TimeToBuild.Core;
using TimeToBuild.Work;
using TimeToBuild.PartData;

namespace TimeToBuild.Facilities
{
    public class BuildFacility : WorkFacility
    {
        private List<WorkItemVessel.BuildPart> PartsToBuild = new List<WorkItemVessel.BuildPart>();
        private WorkItemVessel VesselToLaunch = null;
        private LaunchScheduler LaunchScheduler => TimeToBuildManager.Instance.LaunchScheduler;

        public BuildFacility(SpaceCenterFacility facility) : base(facility)
        {

        }

        public override void Load(ConfigNode node)
        {
            foreach (var workItemNode in node.GetNodes("WorkItemVessel")) WorkItems.Add(new WorkItemVessel(workItemNode));
        }

        public override ConfigNode Save()
        {
            var node = new ConfigNode();

            foreach (var workItem in WorkItems) if (workItem is WorkItemVessel) node.AddNode("WorkItemVessel", workItem.Save());

            return node;
        }

        public override void OnWorkItemComplete(WorkItem workItem)
        {
            var vessel = (WorkItemVessel)workItem;
            if (vessel is null) return;

            VesselToLaunch = vessel;

            var buildParts = GatherCurrentShipConstructBuildParts();
            UpdatePartDataOnBuildComplete(buildParts);
        }

        private void UpdatePartDataOnBuildStart(List<WorkItemVessel.BuildPart> buildParts)
        {
            if (!TimeToBuildManager.Instance.Profile.UsePartStore) return;

            foreach (var buildPart in buildParts)
            {
                if (buildPart.ReuseFromInventory) TimeToBuildManager.Instance.Scenario.PartStore.RemovePart(buildPart.ID);
            }
        }

        private void UpdatePartDataOnBuildComplete(List<WorkItemVessel.BuildPart> buildParts)
        {
            if (!TimeToBuildManager.Instance.Profile.UsePartTracker) return;

            var usedPartNames = new List<string>();
            foreach (var buildPart in buildParts)
            {
                if (buildPart.ReuseFromInventory)
                    TimeToBuildManager.Instance.Scenario.PartTracker.AddPartDatumInt(buildPart.Part, VariableNumPartReuses, 1);
                else
                    TimeToBuildManager.Instance.Scenario.PartTracker.AddPartDatumInt(buildPart.Part, VariableNumPartBuilds, 1);

                if (usedPartNames.Contains(buildPart.Part.name)) continue;

                if (buildPart.ReuseFromInventory)
                    TimeToBuildManager.Instance.Scenario.PartTracker.AddPartDatumInt(buildPart.Part, VariableNumVesselReuses, 1);
                else
                    TimeToBuildManager.Instance.Scenario.PartTracker.AddPartDatumInt(buildPart.Part, VariableNumVesselBuilds, 1);

                usedPartNames.Add(buildPart.Part.name);
            }
        }

        private void UpdatePartDataOnLaunch(List<WorkItemVessel.BuildPart> buildParts)
        {
            if (!TimeToBuildManager.Instance.Profile.UsePartTracker) return;

            var usedPartNames = new List<string>();
            foreach (var buildPart in buildParts)
            {
                TimeToBuildManager.Instance.Scenario.PartTracker.AddPartDatumInt(buildPart.Part, VariableNumPartFlights, 1);

                if (usedPartNames.Contains(buildPart.Part.name)) continue;

                TimeToBuildManager.Instance.Scenario.PartTracker.AddPartDatumInt(buildPart.Part, VariableNumVesselFlights, 1);

                usedPartNames.Add(buildPart.Part.name);
            }
        }

        public override List<WorkChunk> ComputeWorkChunks()
        {
            var workChunks = new List<WorkChunk>();

            if (UsingFacilities.Count == 0) return workChunks;

            var shipVariables = new Dictionary<string, double>
            {
                { VariableDryMass, 0 },
                { VariableWetMass, 0 },
                { VariableDryCost, 0 },
                { VariableWetCost, 0 },
                { VariableNumParts, PartsToBuild.Count }
            };

            var partVariables = new Dictionary<WorkItemVessel.BuildPart, Dictionary<string, double>>();
            foreach (var buildPart in PartsToBuild)
            {
                var variables = GetPartVariables(buildPart);
                partVariables[buildPart] = variables;

                shipVariables[VariableDryMass] += variables[VariableDryMass];
                shipVariables[VariableWetMass] += variables[VariableWetMass];
                shipVariables[VariableDryCost] += variables[VariableDryCost];
                shipVariables[VariableWetCost] += variables[VariableWetCost];
            }

            var timeUnitVariables = TimeToBuildManager.Instance.Calendar.GetTimeUnitVariables();

            foreach (var buildTime in TimeToBuildManager.Instance.Profile.BuildTimes.Values)
            {
                if (!UsingFacilities.Contains(buildTime.Identifier.Facility)) continue;

                var workChunk = new WorkChunk(buildTime.Identifier);
                workChunk.Work = 0;
                workChunk.Overhead = 0;

                var facilityVariables = GetFacilityVariables();
                facilityVariables[VariableFacilityLevel] = GetFacilityLevel(buildTime.Identifier.Facility);

                if (buildTime.PerNewPart)
                {
                    foreach (var buildPart in PartsToBuild)
                    {
                        if (!buildPart.ReuseFromInventory)
                        {
                            workChunk.Work += FormulaParser.ParseAndComputeFormula(buildTime.TimeFormula.Work, timeUnitVariables, facilityVariables, partVariables[buildPart]);
                            workChunk.Overhead += FormulaParser.ParseAndComputeFormula(buildTime.TimeFormula.Overhead, timeUnitVariables, facilityVariables, partVariables[buildPart]);
                        }
                    }
                }
                if (buildTime.PerReusedPart)
                {
                    foreach (var buildPart in PartsToBuild)
                    {
                        if (buildPart.ReuseFromInventory)
                        {
                            workChunk.Work += FormulaParser.ParseAndComputeFormula(buildTime.TimeFormula.Work, timeUnitVariables, facilityVariables, partVariables[buildPart]);
                            workChunk.Overhead += FormulaParser.ParseAndComputeFormula(buildTime.TimeFormula.Overhead, timeUnitVariables, facilityVariables, partVariables[buildPart]);
                        }
                    }
                }
                if (buildTime.WholeVessel)
                {
                    workChunk.Work += FormulaParser.ParseAndComputeFormula(buildTime.TimeFormula.Work, timeUnitVariables, facilityVariables, shipVariables);
                    workChunk.Overhead += FormulaParser.ParseAndComputeFormula(buildTime.TimeFormula.Overhead, timeUnitVariables, facilityVariables, shipVariables);
                }

                if (workChunk.Work > 0 || workChunk.Overhead > 0) workChunks.Add(workChunk);
            }

            return workChunks;
        }

        private List<WorkItemVessel.BuildPart> GatherCurrentShipConstructBuildParts()
        {
            var buildParts = new List<WorkItemVessel.BuildPart>();

            var shipConstruct = HighLogic.LoadedSceneIsEditor ? EditorLogic.fetch.ship : VesselToLaunch?.ShipConstruct;

            var partDictionary = new Dictionary<string, List<Part>>();
            foreach (var part in shipConstruct?.Parts)
            {
                if (!partDictionary.ContainsKey(part.name)) partDictionary[part.name] = new List<Part>();
                partDictionary[part.name].Add(part);
            }

            foreach (var partName in partDictionary.Keys)
            {
                var storedParts = new List<PartDatum>();
                if (TimeToBuildManager.Instance.Profile.UsePartStore) storedParts = TimeToBuildManager.Instance.Scenario.PartStore.FindPartsByName(partName);

                for (int i = 0; i < partDictionary[partName].Count(); i++)
                {
                    var buildPart = new WorkItemVessel.BuildPart();

                    buildPart.Part = partDictionary[partName][i];

                    buildPart.NumPartBuilds = TimeToBuildManager.Instance.Profile.UsePartTracker ? TimeToBuildManager.Instance.Scenario.PartTracker.GetPartDatumInt(buildPart.Part, VariableNumPartBuilds) : 0;
                    buildPart.NumPartReuses = TimeToBuildManager.Instance.Profile.UsePartTracker ? TimeToBuildManager.Instance.Scenario.PartTracker.GetPartDatumInt(buildPart.Part, VariableNumPartReuses) : 0;
                    buildPart.NumPartFlights = TimeToBuildManager.Instance.Profile.UsePartTracker ? TimeToBuildManager.Instance.Scenario.PartTracker.GetPartDatumInt(buildPart.Part, VariableNumPartFlights) : 0;
                    buildPart.NumVesselBuilds = TimeToBuildManager.Instance.Profile.UsePartTracker ? TimeToBuildManager.Instance.Scenario.PartTracker.GetPartDatumInt(buildPart.Part, VariableNumVesselBuilds) : 0;
                    buildPart.NumVesselReuses = TimeToBuildManager.Instance.Profile.UsePartTracker ? TimeToBuildManager.Instance.Scenario.PartTracker.GetPartDatumInt(buildPart.Part, VariableNumVesselReuses) : 0;
                    buildPart.NumVesselFlights = TimeToBuildManager.Instance.Profile.UsePartTracker ? TimeToBuildManager.Instance.Scenario.PartTracker.GetPartDatumInt(buildPart.Part, VariableNumVesselFlights) : 0;

                    buildPart.DryMass = buildPart.Part.mass;
                    buildPart.WetMass = buildPart.Part.mass;
                    buildPart.DryCost = buildPart.Part.partInfo.cost;
                    buildPart.WetCost = buildPart.Part.partInfo.cost;

                    foreach (var resource in buildPart.Part.Resources)
                    {
                        var resourceDefinition = PartResourceLibrary.Instance.GetDefinition(resource.resourceName);
                        var resourceMass = resource.amount * resourceDefinition.density;
                        var resourceCost = resource.amount * resourceDefinition.unitCost;

                        if (TimeToBuildManager.Instance.Profile.DryResources.Contains(resource.resourceName))
                        {
                            buildPart.DryMass += resourceMass;
                            buildPart.DryCost += resourceCost;
                        }

                        buildPart.WetMass += resourceMass;
                        buildPart.WetCost += resourceCost;
                    }

                    buildPart.ReuseFromInventory = i < storedParts.Count();
                    if (buildPart.ReuseFromInventory)
                    {
                        var partDatum = storedParts[i];
                        buildPart.ID = partDatum.ID;

                        // If the reused part has a greater mass or cost, add an extra build part to account for the difference.
                        var extraBuildPart = new WorkItemVessel.BuildPart();
                        extraBuildPart.ReuseFromInventory = false;
                        extraBuildPart.NumPartBuilds = buildPart.NumPartBuilds;
                        extraBuildPart.NumPartFlights = buildPart.NumPartFlights;
                        extraBuildPart.NumVesselBuilds = buildPart.NumVesselBuilds;
                        extraBuildPart.NumVesselFlights = buildPart.NumVesselFlights;

                        var extraDryMass = partDatum.GetDouble(VariableDryMass) - buildPart.DryMass;
                        var extraDryCost = partDatum.GetDouble(VariableDryCost) - buildPart.DryCost;

                        if (extraDryMass > 0 || extraDryCost > 0)
                        {
                            extraBuildPart.DryMass = extraDryMass > 0 ? extraDryMass : 0;
                            extraBuildPart.DryCost = extraDryCost > 0 ? extraDryCost : 0;
                            buildParts.Add(extraBuildPart);
                        }
                    }
                    else
                    {
                        buildPart.ID = TimeToBuildManager.Instance.Scenario.PartTracker.GetPartID(partDictionary[partName][i]);
                    }

                    buildParts.Add(buildPart);
                }
            }

            return buildParts;
        }

        public override List<WorkChunk.WorkChunkDatum> GetWorkChunkData()
        {
            var workChunkData = new List<WorkChunk.WorkChunkDatum>();

            PartsToBuild = GatherCurrentShipConstructBuildParts();
            var numNewParts = PartsToBuild.Count(buildPart => !buildPart.ReuseFromInventory);
            var numReusedParts = PartsToBuild.Count(buildPart => buildPart.ReuseFromInventory);

            var workChunks = ComputeWorkChunks();

            var workRates = TimeToBuildManager.Instance.GetWorkRates();

            foreach (var workChunk in workChunks)
            {
                if (!TimeToBuildManager.Instance.Profile.BuildTimes.ContainsKey(workChunk.Identifier)) continue;

                var buildTimeConfig = TimeToBuildManager.Instance.Profile.BuildTimes[workChunk.Identifier];

                if (workChunk.Work > 0 || workChunk.Overhead > 0)
                {
                    var workChunkDatum = new WorkChunk.WorkChunkDatum();
                    workChunkDatum.Title = buildTimeConfig.Title;

                    var rate = workRates[workChunk.Identifier];
                    workChunkDatum.Duration = Convert.ToInt32(Math.Ceiling(workChunk.Work / rate + workChunk.Overhead));
                    if (workChunkDatum.Duration < 0) workChunkDatum.Duration = 0;
                    workChunkDatum.Duration = TimeToBuildManager.Instance.Calendar.RoundDuration(workChunkDatum.Duration);

                    if (buildTimeConfig.PerNewPart) workChunkDatum.NewPartCount = numNewParts;

                    if (buildTimeConfig.PerReusedPart) workChunkDatum.ReusedPartCount = numReusedParts;

                    workChunkData.Add(workChunkDatum);
                }
            }

            return workChunkData;
        }

        protected override void SetTotalWorkDuration(double workDuration)
        {
            base.SetTotalWorkDuration(workDuration);

            LaunchScheduler.LaunchTimeEarliest = CompletionTime;
        }

        public override void SpawnWorkItemCompleteDialog(WorkItem workItem)
        {
            var vessel = (WorkItemVessel)workItem;
            if (vessel is null) return;

            LaunchScheduler.LaunchTimeEarliest = CurrentTime;

            var optionLaunchNow = GetBuildDialogButton(LocalizerCache.LaunchNow, LaunchVesselNow, CurrentTime);
            var optionWarpToNextMorning = GetBuildDialogButton(LocalizerCache.WarpToNextMorning, LaunchVesselNextMorning, LaunchScheduler.LaunchTimeNextMorning);
            
            SpawnMultiOptionDialog(LocalizerCache.BuildComplete, vessel.ShipConstruct.shipName + " " + LocalizerCache.ReadyToLaunch, optionLaunchNow, optionWarpToNextMorning);
        }

        private void LaunchVessel()
        {
            if (LaunchScheduler is null || !LaunchScheduler.LaunchScheduled || VesselToLaunch is null) return;

            var tempFile = KSPUtil.ApplicationRootPath + "saves/" + HighLogic.SaveFolder + "/Ships/temp.craft";
            VesselToLaunch.ShipConstruct.SaveShip().Save(tempFile);

            var buildParts = GatherCurrentShipConstructBuildParts();
            UpdatePartDataOnLaunch(buildParts);

            FlightDriver.StartWithNewLaunch(tempFile, VesselToLaunch.ShipConstruct.missionFlag, VesselToLaunch.LaunchSiteName, new VesselCrewManifest());

            VesselToLaunch = null;
        }

        private void LaunchVesselNow()
        {
            LaunchScheduler.ScheduleLaunch(CurrentTime, VesselToLaunch.ShipConstruct.shipName);

            LaunchVessel();
        }

        private void LaunchVesselNextMorning()
        {
            LaunchScheduler.ScheduleLaunch(LaunchScheduler.LaunchTimeNextMorning, VesselToLaunch.ShipConstruct.shipName);

            LaunchVessel();
        }

        private bool TryStartBuild(List<WorkChunk> workChunks, bool actuallyAddIt)
        {
            if (!HighLogic.LoadedSceneIsEditor) return false;

            var vessel = new WorkItemVessel(CurrentTime, workChunks, EditorLogic.fetch.launchSiteName, EditorLogic.fetch.ship);
            var success = TryAddWorkItem(vessel, actuallyAddIt);

            if (!success) SpawnMultiOptionDialog(LocalizerCache.CannotStartBuild, LocalizerCache.BuildFacilityBusy);

            return success;
        }

        public override void OnStartWork()
        {
            PartsToBuild = GatherCurrentShipConstructBuildParts();
            var workChunks = ComputeWorkChunks();

            if (TryStartBuild(workChunks, true))
            {
                UpdatePartDataOnBuildStart(PartsToBuild);

                var alarm = new AlarmTypeRaw();
                alarm.ut = LaunchScheduler.LaunchTimeEarliest;
                alarm.title = EditorLogic.fetch.ship.shipName + " " + LocalizerCache.BuildCompleteTitle;
                alarm.description = EditorLogic.fetch.ship.shipName + " " + LocalizerCache.BuildCompleteDescription;

                AlarmClockScenario.Instance.alarms.Add((uint)new System.Random().Next(), alarm);
            }
        }

        private void EditorLaunchVessel()
        {
            if (!HighLogic.LoadedSceneIsEditor) return;
            if (Facility != SpaceCenterFacility.VehicleAssemblyBuilding && Facility != SpaceCenterFacility.SpaceplaneHangar) return;

            UpdatePartDataOnBuildStart(PartsToBuild);
            UpdatePartDataOnBuildComplete(PartsToBuild);
            UpdatePartDataOnLaunch(PartsToBuild);

            EditorLogic.fetch.launchVessel();
        }

        public void OnEditorLaunchEarliest()
        {
            if (!HighLogic.LoadedSceneIsEditor) return;

            PartsToBuild = GatherCurrentShipConstructBuildParts();
            var workChunks = ComputeWorkChunks();

            if (TryStartBuild(workChunks, false))
            {
                LaunchScheduler.ScheduleLaunch(LaunchScheduler.LaunchTimeEarliest, EditorLogic.fetch.ship.shipName);
                EditorLaunchVessel();
            }
        }

        public void OnEditorLaunchNextMorning()
        {
            if (!HighLogic.LoadedSceneIsEditor) return;
            
            PartsToBuild = GatherCurrentShipConstructBuildParts();
            var workChunks = ComputeWorkChunks();

            if (TryStartBuild(workChunks, false))
            {
                LaunchScheduler.ScheduleLaunch(LaunchScheduler.LaunchTimeNextMorning, EditorLogic.fetch.ship.shipName);
                EditorLaunchVessel();
            }
        }

        public override DialogGUIButton[] GetStartWorkItemDialogButtons()
        {
            return new DialogGUIButton[3]
            {
                GetBuildDialogButton(LocalizerCache.StartBuild, OnStartWork),
                GetBuildDialogButton(LocalizerCache.WarpToEarliestLaunch, OnEditorLaunchEarliest, LaunchScheduler.LaunchTimeEarliest),
                GetBuildDialogButton(LocalizerCache.WarpToNextMorning, OnEditorLaunchNextMorning, LaunchScheduler.LaunchTimeNextMorning)
            };
        }
    }
}
