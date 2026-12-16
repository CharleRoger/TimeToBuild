using System.Collections.Generic;

namespace TimeToBuild.PartData
{
    public abstract class PartDataContainer
    {
        public PartDatum.Definition KeySet { get; private set; }
        public Dictionary<uint, PartDatum> PartData { get; private set; } = new Dictionary<uint, PartDatum>();

        protected abstract PartDatum.Definition GetPartDatumDefinition();

        public PartDataContainer()
        {
            KeySet = GetPartDatumDefinition();
        }

        public void Load(ConfigNode node)
        {
            foreach (var partDatumNode in node.GetNodes(KeySet.NodeName))
            {
                var partDatum = new PartDatum(partDatumNode, KeySet);
                PartData[partDatum.ID] = partDatum;
            }
        }

        public ConfigNode Save()
        {
            var node = new ConfigNode();

            foreach (var partDatum in PartData) node.AddNode(KeySet.NodeName, partDatum.Value.Save());

            return node;
        }

        public abstract PartDatum.ParameterStruct GetPartDatumParameters(Part part);

        public abstract uint GetPartID(Part part);

        public void AddPart(Part part)
        {
            var id = GetPartID(part);
            var partDatum = new PartDatum(part.name, id, GetPartDatumParameters(part));
            PartData[id] = partDatum;
        }

        private uint AddPartIfNotAlreadyAdded(Part part)
        {
            var id = GetPartID(part);
            if (!PartData.ContainsKey(id)) AddPart(part);
            return id;
        }

        public void RemovePart(uint id)
        {
            PartData.Remove(id);
        }

        public int GetPartDatumInt(Part part, string key)
        {
            var id = GetPartID(part);
            if (PartData.ContainsKey(id)) return PartData[id].GetInt(key);
            return 0;
        }

        public void SetPartDatumInt(Part part, string key, int value)
        {
            var id = AddPartIfNotAlreadyAdded(part);
            PartData[id].SetInt(key, value);
        }

        public void AddPartDatumInt(Part part, string key, int value)
        {
            SetPartDatumInt(part, key, GetPartDatumInt(part, key) + value);
        }

        public double GetPartDatumDouble(Part part, string key)
        {
            var id = GetPartID(part);
            if (PartData.ContainsKey(id)) return PartData[id].GetDouble(key);
            return 0;
        }

        public void SetPartDatumDouble(Part part, string key, double value)
        {
            var id = AddPartIfNotAlreadyAdded(part);
            PartData[id].SetDouble(key, value);
        }

        public string GetPartDatumString(Part part, string key)
        {
            var id = GetPartID(part);
            if (PartData.ContainsKey(id)) return PartData[id].GetString(key);
            return "";
        }

        public void SetPartDatumString(Part part, string key, string value)
        {
            var id = AddPartIfNotAlreadyAdded(part);
            PartData[id].SetString(key, value);
        }

        public List<PartDatum> FindPartsByName(string name)
        {
            var parts = new List<PartDatum>();
            foreach (var partDatum in PartData.Values)
            {
                if (partDatum.Name == name) parts.Add(partDatum);
            }
            return parts;
        }
    }
}
