using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using TimeToBuild.Core;
using TimeToBuild.Work;

namespace TimeToBuild.Utils
{
    public static class MiscUtils
    {
        public static readonly string VariableDryMass = "DryMass";
        public static readonly string VariableWetMass = "WetMass";
        public static readonly string VariableDryCost = "DryCost";
        public static readonly string VariableWetCost = "WetCost";
        public static readonly string VariableResearchCost = "Cost";
        public static readonly string VariableNumPartBuilds = "NumPartBuilds";
        public static readonly string VariableNumPartReuses = "NumPartReuses";
        public static readonly string VariableNumPartFlights = "NumPartFlights";
        public static readonly string VariableNumVesselBuilds = "NumVesselBuilds";
        public static readonly string VariableNumVesselReuses = "NumVesselReuses";
        public static readonly string VariableNumVesselFlights = "NumVesselFlights";
        public static readonly string VariableNumParts = "NumParts";
        public static readonly string VariableFacilityLevel = "FacilityLevel";

        public static double CurrentTime => HighLogic.LoadedSceneHasPlanetarium && !(Planetarium.fetch is null) ? Planetarium.GetUniversalTime() : HighLogic.CurrentGame.flightState.universalTime;

        public static float GetFacilityLevel(SpaceCenterFacility facility)
        {
            return HighLogic.CurrentGame.Mode != Game.Modes.CAREER ? 1 : ScenarioUpgradeableFacilities.GetFacilityLevel(facility);
        }

        public static Dictionary<string, double> GetFacilityVariables()
        {
            var variables = new Dictionary<string, double>();

            variables["AdministrationLevel"] = GetFacilityLevel(SpaceCenterFacility.Administration);
            variables["AstronautComplexLevel"] = GetFacilityLevel(SpaceCenterFacility.AstronautComplex);
            variables["LaunchpadLevel"] = GetFacilityLevel(SpaceCenterFacility.LaunchPad);
            variables["MissionControlLevel"] = GetFacilityLevel(SpaceCenterFacility.MissionControl);
            variables["ResearchAndDevelopmentLevel"] = GetFacilityLevel(SpaceCenterFacility.ResearchAndDevelopment);
            variables["RunwayLevel"] = GetFacilityLevel(SpaceCenterFacility.Runway);
            variables["TrackingStationLevel"] = GetFacilityLevel(SpaceCenterFacility.TrackingStation);
            variables["SpaceplaneHangarLevel"] = GetFacilityLevel(SpaceCenterFacility.SpaceplaneHangar);
            variables["VehicleAssemblyBuildingLevel"] = GetFacilityLevel(SpaceCenterFacility.VehicleAssemblyBuilding);

            return variables;
        }

        public static Dictionary<string, double> GetPartVariables(WorkItemVessel.BuildPart buildPart)
        {
            var variables = new Dictionary<string, double>();

            variables[VariableDryMass] = buildPart.DryMass;
            variables[VariableWetMass] = buildPart.WetMass;
            variables[VariableDryCost] = buildPart.DryCost;
            variables[VariableWetCost] = buildPart.WetCost;
            variables[VariableNumPartBuilds] = buildPart.NumPartBuilds;
            variables[VariableNumPartReuses] = buildPart.NumPartReuses;
            variables[VariableNumPartFlights] = buildPart.NumPartFlights;
            variables[VariableNumVesselBuilds] = buildPart.NumVesselBuilds;
            variables[VariableNumVesselReuses] = buildPart.NumVesselReuses;
            variables[VariableNumVesselFlights] = buildPart.NumVesselFlights;

            return variables;
        }

        public static T GetMember<T>(object obj, string memberName)
        {
            var memberInfo = obj.GetType().GetMember(memberName, BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.FlattenHierarchy).FirstOrDefault();
            if (!(memberInfo is null))
            {
                var member = memberInfo is FieldInfo ? ((FieldInfo)memberInfo).GetValue(obj) : ((PropertyInfo)memberInfo).GetValue(obj, null);
                if (member is T) return (T)member;
            }

            return default;
        }

        public static DialogGUIButton GetBuildDialogButton(string optionText, Callback callback = null, double date = -1)
        {
            if (date > 0) optionText += "\n" + TimeToBuildManager.Instance.Calendar.GetDateString(date);
            return new DialogGUIButton(optionText, callback, 300, 40, true);
        }

        public static void SpawnMultiOptionDialog(string title, string message, params DialogGUIBase[] optionButtons)
        {
            var optionClose = GetBuildDialogButton(LocalizerCache.Close);

            var allOptionButtons = optionButtons.ToList();
            allOptionButtons.Add(optionClose);

            var dialog = new MultiOptionDialog("TimeToBuildDialog", message, title, HighLogic.UISkin, allOptionButtons.ToArray());

            PopupDialog.SpawnPopupDialog(dialog, false, HighLogic.UISkin);
        }
    }
}