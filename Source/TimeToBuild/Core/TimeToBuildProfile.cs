using System;
using System.Collections.Generic;
using TimeToBuild.Work;
using static TimeToBuild.Work.WorkTime;

namespace TimeToBuild.Core
{
    public class TimeToBuildProfile
    {
        public string Name { get; private set; } = "";
        public string Title { get; private set; } = "";
        public string Description { get; private set; } = "";
        public bool UsePartTracker { get; private set; } = true;
        public bool UsePartStore { get; private set; } = true;
        public double MorningTime { get; private set; } = 0;
        public double AlarmWarningBufferTime { get; private set; } = 0;
        public List<string> DryResources { get; private set; } = new List<string>();
        public Dictionary<WorkTimeIdentifier, BuildTime> BuildTimes { get; private set; } = new Dictionary<WorkTimeIdentifier, BuildTime>();
        public Dictionary<WorkTimeIdentifier, ResearchTime> ResearchTimes { get; private set; } = new Dictionary<WorkTimeIdentifier, ResearchTime>();

        public TimeToBuildProfile(ConfigNode node)
        {
            if (node.HasValue("name")) Name = node.GetValue("name");
            if (node.HasValue("title")) Title = node.GetValue("title");
            if (node.HasValue("description")) Description = node.GetValue("description");
            if (node.HasValue("UsePartTracker")) UsePartTracker = bool.Parse(node.GetValue("UsePartTracker"));
            if (node.HasValue("UsePartTracker")) UsePartTracker = bool.Parse(node.GetValue("UsePartTracker"));
            if (node.HasValue("MorningTime")) MorningTime = double.Parse(node.GetValue("MorningTime"));
            if (node.HasValue("AlarmWarningBufferTime")) MorningTime = double.Parse(node.GetValue("AlarmWarningBufferTime"));

            foreach (var dryResourcesNode in node.GetNodes("DryResources"))
            {
                foreach (var resourceName in dryResourcesNode.GetValues("ResourceName"))
                {
                    DryResources.Add(resourceName);
                }
            }

            foreach (var buildTimeNode in node.GetNodes("BuildTime"))
            {
                foreach (var facilityName in buildTimeNode.GetValues("Facility"))
                {
                    foreach (SpaceCenterFacility facility in Enum.GetValues(typeof(SpaceCenterFacility)))
                    {
                        if (facilityName.Replace(" ", "").Equals(facility.ToString(), StringComparison.OrdinalIgnoreCase))
                        {
                            var buildTime = new BuildTime(buildTimeNode, facility);
                            if (buildTime.Identifier.Name != "") BuildTimes[buildTime.Identifier] = buildTime;
                        }
                    }
                }
            }

            foreach (var researchTimeNode in node.GetNodes("ResearchTime"))
            {
                var researchTime = new ResearchTime(researchTimeNode);
                ResearchTimes[researchTime.Identifier] = researchTime;
            }
        }

        public static TimeToBuildProfile GetTimeToBuildProfile(string name)
        {
            var allTimeToBuildProfileNodes = GameDatabase.Instance.GetConfigNodes("TimeToBuildProfile");
            foreach (var timeToBuildProfileNode in allTimeToBuildProfileNodes)
            {
                if (timeToBuildProfileNode.HasValue("name") && timeToBuildProfileNode.GetValue("name") == name)
                {
                    return new TimeToBuildProfile(timeToBuildProfileNode);
                }
            }
            return null;
        }
    }
}