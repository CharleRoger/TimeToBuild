using System.Collections.Generic;

namespace TimeToBuild.PartData
{
    public class PartTracker : PartDataContainer
    {
        public override string GetPartDatumNodeName()
        {
            return "TrackedPart";
        }

        public override List<string> GetPartDatumParameterKeys()
        {
            return new List<string> { "NumBuilds", "NumFlights" };
        }

        protected override uint GetPartID(Part part)
        {
            return (uint)part.name.GetHashCode();
        }
    }
}
