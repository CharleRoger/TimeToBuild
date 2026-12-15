using System.Collections.Generic;

namespace TimeToBuild.PartData
{
    public class PartDatum
    {
        public string Name { get; private set; }
        public uint ID { get; private set; }
        private Dictionary<string, int> Parameters = new Dictionary<string, int>();

        public ConfigNode Save()
        {
            var node = new ConfigNode();

            node.AddValue("Name", Name);
            node.AddValue("ID", ID);
            foreach (var parameter in Parameters)
            {
                node.AddValue(parameter.Key, parameter.Value);
            }

            return node;
        }

        public PartDatum(string name, uint id)
        {
            Name = name;
            ID = id;
        }

        public PartDatum(ConfigNode node, List<string> parameterKeys)
        {
            if (node.HasValue("Name")) Name = node.GetValue("Name");
            if (node.HasValue("ID")) ID = uint.Parse(node.GetValue("ID"));
            foreach (var parameterKey in parameterKeys)
            {
                if (parameterKey == "ID") continue;
                if (node.HasValue(parameterKey)) Parameters[parameterKey] = int.Parse(node.GetValue(parameterKey));
            }
        }

        public int GetParameterValue(string parameterKey)
        {
            if (Parameters.ContainsKey(parameterKey)) return Parameters[parameterKey];
            return 0;
        }

        public void SetParameterValue(string parameterKey, int parameterValue)
        {
            Parameters[parameterKey] = parameterValue;
        }
    }

    public abstract class PartDataContainer
    {
        public Dictionary<uint, PartDatum> PartData { get; private set; } = new Dictionary<uint, PartDatum>();

        public abstract string GetPartDatumNodeName();
        public abstract List<string> GetPartDatumParameterKeys();

        public void Load(ConfigNode node)
        {
            foreach (var partDatumNode in node.GetNodes(GetPartDatumNodeName()))
            {
                var partDatum = new PartDatum(partDatumNode, GetPartDatumParameterKeys());
                PartData[partDatum.ID] = partDatum;
            }
        }

        public ConfigNode Save()
        {
            var node = new ConfigNode();

            foreach (var partDatum in PartData) node.AddNode(GetPartDatumNodeName(), partDatum.Value.Save());

            return node;
        }

        public void RegisterPart(Part part)
        {
            var id = GetPartID(part);
            if (!PartData.ContainsKey(id)) AddPart(new PartDatum(part.name, id));
        }

        protected void AddPart(PartDatum partDatum)
        {
            PartData[partDatum.ID] = partDatum;
        }

        protected void RemovePart(uint id)
        {
            PartData.Remove(id);
        }

        protected abstract uint GetPartID(Part part);

        public int GetPartDatumValue(Part part, string parameterKey)
        {
            var id = GetPartID(part);
            if (PartData.ContainsKey(id)) return PartData[id].GetParameterValue(parameterKey);
            return 0;
        }

        public void SetPartDatumValue(Part part, string parameterKey, int parameterValue)
        {
            var id = GetPartID(part);
            if (!PartData.ContainsKey(id)) PartData[id] = new PartDatum(part.name, id);
            PartData[id].SetParameterValue(parameterKey, parameterValue);
        }

        public void AddPartDatumValue(Part part, string parameterKey, int parameterValue)
        {
            SetPartDatumValue(part, parameterKey, GetPartDatumValue(part, parameterKey) + parameterValue);
        }
    }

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
