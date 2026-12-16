using System.Collections.Generic;
using static TimeToBuild.Utils.MiscUtils;

namespace TimeToBuild.PartData
{
    public class PartTracker : PartDataContainer
    {
        protected override PartDatum.Definition GetPartDatumDefinition()
        {
            var keySet = new PartDatum.Definition();
            keySet.NodeName = "TrackedPart";
            keySet.IntKeys = new List<string> { VariableNumPartBuilds, VariableNumPartReuses, VariableNumPartFlights, VariableNumVesselBuilds, VariableNumVesselReuses, VariableNumVesselFlights };
            keySet.DoubleKeys = new List<string> { };
            keySet.StringKeys = new List<string> { };
            return keySet;
        }

        public override uint GetPartID(Part part)
        {
            return (uint)part.name.GetHashCode();
        }

        public override PartDatum.ParameterStruct GetPartDatumParameters(Part part)
        {
            var parameters = new PartDatum.ParameterStruct();
            parameters.Ints = new Dictionary<string, int>
            {
                { VariableNumPartBuilds, 0 },
                { VariableNumPartReuses, 0 },
                { VariableNumPartFlights, 0 },
                { VariableNumVesselBuilds, 0 },
                { VariableNumVesselReuses, 0 },
                { VariableNumVesselFlights, 0 }
            };
            parameters.Doubles = new Dictionary<string, double> { };
            parameters.Strings = new Dictionary<string, string> { };
            return parameters;
        }
    }
}
