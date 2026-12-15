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
}
