using System.Collections.Generic;
using static TimeToBuild.Utils.MiscUtils;

namespace TimeToBuild.PartData
{
    public class PartStore : PartDataContainer
    {
        protected override PartDatum.Definition GetPartDatumDefinition()
        {
            var keySet = new PartDatum.Definition();
            keySet.NodeName = "StoredPart";
            keySet.IntKeys = new List<string> { };
            keySet.DoubleKeys = new List<string> { VariableDryMass, VariableDryCost };
            keySet.StringKeys = new List<string> { };
            return keySet;
        }

        public override uint GetPartID(Part part)
        {
            return (uint)part.GetInstanceID();
        }

        public override PartDatum.ParameterStruct GetPartDatumParameters(Part part)
        {
            var parameters = new PartDatum.ParameterStruct();
            parameters.Ints = new Dictionary<string, int> { };
            parameters.Doubles = new Dictionary<string, double>
            {
                { VariableDryMass, part.mass },
                { VariableDryCost, part.partInfo.cost },
            };
            parameters.Strings = new Dictionary<string, string> { };
            return parameters;
        }

        public void AddAllPartsFromProtoVessel(ProtoVessel protoVessel)
        {
            foreach (var protoPart in protoVessel.protoPartSnapshots) AddPart(protoPart.CreatePart());
        }
    }
}
